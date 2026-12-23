using Eton.Models;
using Eton.Services;
using Microsoft.AspNetCore.Components;

namespace Eton.Shared;

/// <summary>
/// Il ponte fra chi apre il pannello (layout, testata di Home e Spese, schede di carte e fondi)
/// e il pannello stesso, che vive una volta sola in MainLayout e passa alle pagine come CascadingValue.
/// </summary>
public sealed class SegnaSpesa
{
    public bool Aperto { get; private set; }

    /// <summary>La preselezione arrivando da un budget; null altrimenti.</summary>
    public string? Categoria { get; private set; }

    /// <summary>Il fondo da preselezionare in «Pagata con», arrivando da una scheda di fondo; null altrimenti.</summary>
    public Guid? Fondo { get; private set; }

    /// <summary>La carta da preselezionare in «Pagata con», arrivando dalla scheda di una carta; null altrimenti.</summary>
    public Guid? Carta { get; private set; }

    /// <summary>Dove torna il fuoco alla chiusura; null se chi apre non ha un elemento da ritrovare.</summary>
    public ElementReference? Invocante { get; private set; }

    /// <summary>Ascoltato da MainLayout (per l'inerte e il tasto) e dal pannello.</summary>
    public event Action? Cambiato;

    /// <summary>Ascoltato dalle pagine che mostrano spese, saldi o fondi, che alla notizia rileggono ciò che mostrano.</summary>
    public event Action<EsitoSegna>? Segnata;

    /// <summary>Dopo una spesa segnata il fuoco aspetta che la pagina abbia finito di rileggere: chi lo rende allora, null se non
    /// c'è niente in sospeso.</summary>
    private Action? fuocoInSospeso;

    /// <summary>La pagina ha finito di rileggere dopo una spesa e i suoi pulsanti sono di nuovo accesi: il pannello rende il fuoco.</summary>
    public event Action? FuocoDaRendere;

    /// <summary>Ascoltato dall'avviso in basso, per chi salva fuori dal pannello.</summary>
    public event Action<AvvisoSegna.Avviso>? DaMostrare;

    public void Mostra(AvvisoSegna.Avviso avviso) => DaMostrare?.Invoke(avviso);

    public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null, Guid? carta = null)
    {
        if (Aperto) return;
        ScordaFuoco();
        Invocante = invocante;
        Categoria = categoria;
        Fondo = fondo;
        Carta = carta;
        Aperto = true;
        Cambiato?.Invoke();
    }

    public void Chiudi()
    {
        if (!Aperto) return;
        Aperto = false;
        Cambiato?.Invoke();
    }

    public void Annuncia(EsitoSegna esito, Action? rendiFuoco = null)
    {
        // Se nessuna pagina rilegge, chi annuncia con il suo fuoco l'ha già reso.
        fuocoInSospeso = rendiFuoco is null ? () => FuocoDaRendere?.Invoke() : Segnata is null ? null : rendiFuoco;
        Segnata?.Invoke(esito);
    }

    /// <summary>Si lascia la pagina: sulla nuova il fuoco lo mette FocusOnNavigate.</summary>
    public void ScordaFuoco() => fuocoInSospeso = null;

    /// <summary>La pagina ha finito di rileggere: se è appena stata segnata una spesa chiede di rendere il fuoco, una volta sola.</summary>
    public void PaginaPronta()
    {
        var rendi = fuocoInSospeso;
        ScordaFuoco();
        rendi?.Invoke();
    }
}

/// <summary>Codifica in un testo la scelta di «Pagata con» (fondo, carta o nessuna), perché un select lega solo stringhe.</summary>
public static class PagataCon
{
    public const string Nessuna = "";

    /// <summary>Il testo di «nessuna carta e nessun fondo»: lo stesso nel pannello, nella spesa, nella scheda e nelle ricorrenti.</summary>
    public const string TestoNessuna = "Contanti o altro";

    /// <summary>Come <see cref="TestoNessuna"/>, per un'entrata: non arriva «in contanti o altro», solo non su una carta.</summary>
    public const string TestoNessunaEntrata = "Nessuna carta";

    public static string TestoDiNessuna(bool entrata) => entrata ? TestoNessunaEntrata : TestoNessuna;

    /// <summary>La domanda a cui risponde la scelta della carta.</summary>
    public static string Titolo(bool entrata) => entrata ? "Arriva su" : "Pagata con";

    private const string PrefissoFondo = "fondo:";
    private const string PrefissoCarta = "carta:";

    public static string Valore(Guid? fondo, Guid? carta)
    {
        if (fondo is not null && carta is not null)
            throw new ArgumentException("Una spesa si paga o da un fondo o con una carta, non con tutti e due.", nameof(carta));
        if (fondo is { } f) return PrefissoFondo + f;
        if (carta is { } c) return PrefissoCarta + c;
        return Nessuna;
    }

    /// <summary>Una carta collegata a un fondo si sceglie come il fondo.</summary>
    public static string Valore(VoceCarta voce)
        => voce.Fondo is { } f ? Valore(f.Id, null) : Valore(null, voce.Carta!.Id);

    public static (Guid? Fondo, Guid? Carta) Leggi(string? valore)
    {
        if (valore is not null)
        {
            if (valore.StartsWith(PrefissoFondo, StringComparison.Ordinal) && Guid.TryParse(valore.AsSpan(PrefissoFondo.Length), out var fondo))
                return (fondo, null);
            if (valore.StartsWith(PrefissoCarta, StringComparison.Ordinal) && Guid.TryParse(valore.AsSpan(PrefissoCarta.Length), out var carta))
                return (null, carta);
        }
        return (null, null);
    }

    /// <summary>Il valore del select «Pagata con». Il primo gradino che c'è e sta fra le <paramref name="voci"/> vince: la scelta a mano
    /// («Nessuna» compresa), la carta o il fondo di chi ha aperto il pannello, la carta del budget, l'ultima carta usata, la carta principale;
    /// se nessuno, «Nessuna». L'ultima usata e la principale si propongono solo se sono carte usabili: una collegata a un fondo toglierebbe
    /// la spesa dal mese senza dirlo.</summary>
    public static string Corrente(string? aMano, string? daChiApre, IReadOnlyList<VoceCarta> voci, Card? dalBudget, Guid? ultimaUsata = null)
    {
        if (aMano == Nessuna) return Nessuna;
        return TraLeVoci(aMano, voci)
            ?? TraLeVoci(daChiApre, voci)
            ?? TraLeVoci(Valore(null, dalBudget?.Id), voci)
            ?? SeUsabile(Voce(Valore(null, ultimaUsata), voci))
            ?? SeUsabile(CalcoliCarte.Principale(voci))
            ?? Nessuna;
    }

    private static string? SeUsabile(VoceCarta? voce)
        => voce?.Carta is { } carta && CalcoliRicorrenti.CartaUsabile(carta) ? Valore(voce) : null;

    // Il valore di questa scelta come lo scrive il select, se la voce c'è; una carta collegata a un fondo si sceglie come il suo fondo.
    private static string? TraLeVoci(string? scelta, IReadOnlyList<VoceCarta> voci)
        => Voce(scelta, voci) is { } voce ? Valore(voce) : null;

    /// <summary>La voce che questa scelta indica, se sta fra le <paramref name="voci"/>; null altrimenti.</summary>
    internal static VoceCarta? Voce(string? scelta, IReadOnlyList<VoceCarta> voci)
    {
        var (fondo, carta) = Leggi(scelta);
        return voci.FirstOrDefault(v => fondo is { } f ? v.Fondo?.Id == f : carta is { } c && v.Carta?.Id == c);
    }

    /// <summary>Il testo dell'opzione di «Pagata con».</summary>
    public static string Etichetta(VoceCarta v) => v.Fondo is { IsFund: true } ? v.Nome + " (fondo)"
        : v.Fondo is not null ? v.Nome + " (non più un fondo)"
        : v.Carta is { EliminataIl: not null } ? v.Nome + " (eliminata)"
        : v.Carta is { Archived: true } ? v.Nome + " (nascosta)"
        : v.Nome;

    /// <summary>Le voci che si possono scegliere in «Pagata con»: tutte le carte non archiviate e tutti i fondi,
    /// anche quelli la cui carta collegata è archiviata. Il saldo non conta: servono nome e ordine.</summary>
    public static List<VoceCarta> Opzioni(Guid spazioId, IReadOnlyList<Card> carte, IReadOnlyList<RecurringExpense> regole)
        => CalcoliCarte.Elenco(spazioId, new DatiCarte(carte, regole, [], []), conArchiviate: true)
            .Where(v => !v.Archiviata || v.Fondo is not null).ToList();

    /// <summary>Fra le <paramref name="voci"/>, quelle che questa forma può usare: una volta sola tutte; una ricorrente e un piano a rate
    /// solo quelle con una carta usabile (un fondo non li può pagare: il database non vuole fondo e piano insieme).
    /// Un'entrata, in ogni forma, arriva solo su una carta usabile.</summary>
    public static IReadOnlyList<VoceCarta> Sceglibili(IReadOnlyList<VoceCarta> voci, FormaSpesa forma, bool entrata = false)
        => !entrata && forma == FormaSpesa.UnaVolta ? voci : voci.Where(v => v.Carta is { } c && CalcoliRicorrenti.CartaUsabile(c)).ToList();

    /// <summary>La frase sotto il campo, che dice cosa cambia scegliendo questa voce. Con la <paramref name="data"/> della spesa
    /// dice anche se cade prima del saldo iniziale della carta, dove il saldo non si tocca. Un'entrata il saldo lo alza.</summary>
    public static string Spiega(VoceCarta v, DateTime? data = null, bool entrata = false)
    {
        if (v.Fondo is not null)
            return $"Scala quello che resta di «{v.Nome}» e non si somma di nuovo al mese né ai limiti: quei soldi sono già usciti con la ricarica.";
        if (v.Carta is { EliminataIl: not null })
            return $"Conta nel mese come sempre. «{v.Nome}» è stata eliminata, e il suo saldo non si vede più.";
        if (data is { } d && v.Carta is { } carta && CalcoliCarte.PrimaDelSaldoIniziale(carta, d))
            return $"Conta nel mese come sempre, ma non tocca il saldo di «{v.Nome}»: la data viene prima del {Testi.DataSola(carta.OpeningBalanceOn)}, il giorno da cui la carta tiene il conto.";
        return $"Conta nel mese come sempre, e {(entrata ? "alza" : "scala")} il saldo di «{v.Nome}».";
    }

    /// <summary>Come <see cref="Spiega"/>, per un piano a rate: dice quali rate scalano il saldo, a partire dalla data della prima.</summary>
    public static string SpiegaRate(VoceCarta v, DateTime primaRata) => SpiegaRipetuta(v, primaRata, "rata", "Le rate");

    /// <summary>Come <see cref="Spiega"/>, per una ricorrente: dice quali volte scalano il saldo (un'entrata lo alza), a partire dalla
    /// data della prima.</summary>
    public static string SpiegaRicorrente(VoceCarta v, DateTime prima, bool entrata = false) => SpiegaRipetuta(v, prima, "volta", "Quelle", entrata);

    // Le due frasi di ciò che si ripete: cambiano solo la parola di ogni uscita, il modo di richiamare quelle di prima e il verbo.
    private static string SpiegaRipetuta(VoceCarta v, DateTime prima, string una, string quelle, bool entrata = false)
    {
        var verbo = entrata ? "alza" : "scala";
        return v.Fondo is null && v.Carta is { } carta && CalcoliCarte.PrimaDelSaldoIniziale(carta, prima)
            ? $"Ogni {una} conta nel suo mese. {quelle} con la data prima del {Testi.DataSola(carta.OpeningBalanceOn)}, il giorno da cui la carta tiene il conto, non toccano il saldo di «{v.Nome}»; le altre lo {verbo}no."
            : $"Ogni {una} conta nel suo mese e {verbo} il saldo di «{v.Nome}».";
    }

    /// <summary>Passando a ricorrente o a rate un fondo non si può più usare: dice quale era scelto (<paramref name="prima"/>) e cosa c'è
    /// al suo posto (<paramref name="ora"/>, null per «Contanti o altro»). Null se prima non c'era un fondo.</summary>
    public static string? FondoLasciato(VoceCarta? prima, VoceCarta? ora, FormaSpesa forma = FormaSpesa.ARate)
    {
        if (prima?.Fondo is null) return null;
        var chi = forma == FormaSpesa.Ricorrente ? "Una spesa di ogni mese" : "A rate";
        var alPosto = ora is null ? $"ora è scelto «{TestoNessuna}»" : $"ora è scelta «{ora.Nome}»";
        return $"{chi} si paga solo con una carta, non con un fondo: al posto di «{prima.Nome}» {alPosto}.";
    }

    /// <summary>L'avviso (non un divieto) di una spesa da un fondo che supera quello che resta, o <c>null</c>.</summary>
    public static string? SuperaFondo(VoceCarta v, decimal importo)
    {
        if (v.Fondo is null || importo <= v.Saldo) return null;
        return v.Saldo > 0
            ? $"Supera quello che resta di «{v.Nome}»: restano {Denaro.Testo(v.Saldo)} €. Puoi segnarla lo stesso."
            : $"Di «{v.Nome}» non resta niente. Puoi segnarla lo stesso.";
    }
}

/// <summary>Come si segna ciò che si è inserito: una volta sola, come ricorrente, o a rate.</summary>
public enum FormaSpesa { UnaVolta, Ricorrente, ARate }

/// <summary>
/// Cosa è nato dal salvataggio, o che è stato annullato. Il testo è quello dell'avviso della pagina.
/// </summary>
public sealed record EsitoSegna(Guid SpazioId, Expense? Creata, string Tipo, string Titolo, string Dettaglio)
{
    /// <summary>È stato tolto ciò che si era appena segnato, o è stato scritto altro (<see cref="DaRileggere"/>): le pagine
    /// rileggono e non mostrano un avviso loro.</summary>
    public bool Annullamento { get; init; }

    /// <summary>È nata una regola fra le ricorrenti (piano o ricorrente), non una spesa: Creata è null.</summary>
    public bool Regola => Creata is null && !Annullamento;

    public static EsitoSegna Annullata(Guid spazioId, string tipo)
        => new(spazioId, null, tipo, "Annullato", "Tutto come prima") { Annullamento = true };

    /// <summary>Scritto o tolto qualcosa che non è una spesa: un limite, un salvadanaio.</summary>
    public static EsitoSegna DaRileggere(Guid spazioId)
        => new(spazioId, null, TipoMovimento.Spesa, "", "") { Annullamento = true };

    public static EsitoSegna Singola(Guid spazioId, Expense creata, string? pagataCon = null)
        => new(spazioId, creata, creata.Kind, "Segnata", $"{creata.Description} · {Denaro.Testo(creata.Amount)} €{Con(pagataCon, " ")}");

    public static EsitoSegna Piano(Guid spazioId, decimal totale, int rate, string? pagataCon = null)
        => new(spazioId, null, TipoMovimento.Spesa, "Piano a rate creato", CalcoliRicorrenti.TestoRate(totale, rate) + Con(pagataCon, ", "));

    public static EsitoSegna Ricorrente(Guid spazioId, string tipo, DatiRegola dati, string? pagataCon = null)
        => new(spazioId, null, tipo, "Segnata ogni mese",
            $"{dati.Descrizione.Trim()}, {CalcoliRicorrenti.Cadenza(dati.OgniMesi, dati.Giorno, dati.Inizio)}{Con(pagataCon, ", ")}");

    private static string Con(string? pagataCon, string separatore) => pagataCon is null ? "" : $"{separatore}con {pagataCon}";
}
