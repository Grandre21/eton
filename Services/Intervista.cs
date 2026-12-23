using System.Text.Json.Serialization;
using Eton.Models;

namespace Eton.Services;

public enum PassoIntervista { Ciao, Soldi, Mese, Aiuto, Fine }

/// <summary>La scheda del conto, legata ai campi.</summary>
public sealed class ContoScritto
{
    public const string AltroNome = "*";

    // Null finché non è salvato.
    public Guid? Carta { get; set; }
    // Uno di Intervista.NomiConto, oppure AltroNome.
    public string Scelto { get; set; } = "";
    public string Libero { get; set; } = "";
    public string Importo { get; set; } = "";

    [JsonIgnore] public string Nome => (Scelto == AltroNome ? Libero : Scelto).Trim();
    [JsonIgnore] public bool Iniziato => Scelto.Length > 0 || Importo.Length > 0;
}

public sealed class VoceMensile
{
    public string Nome { get; set; } = "";
    public string Icona { get; set; } = "altro";
    public string Categoria { get; set; } = "Altro";
    public string Tipo { get; set; } = TipoMovimento.Spesa;
    public bool Libera { get; set; }
    public string Importo { get; set; } = "";
    // 0 = non scelto.
    public int Giorno { get; set; }
    public bool? GiaUscita { get; set; }
    // Null finché non è salvata.
    public Guid? Regola { get; set; }
    // La regola l'ha creata o ripresa l'intervista: non lo è quella solo riconosciuta dal nome.
    public bool Creata { get; set; }
    // La regola ha già un movimento fino a oggi, o è cominciata prima di questo mese: non si chiede «già uscito?», non si toglie da qui.
    public bool DaPrima { get; set; }

    [JsonIgnore] public bool Entrata => Tipo == TipoMovimento.Entrata;
    [JsonIgnore] public bool Iniziata => Importo.Length > 0 || Giorno != 0 || (Libera && Nome.Length > 0);
}

public sealed class StatoIntervista
{
    public PassoIntervista Passo { get; set; }
    public bool Iniziata { get; set; }
    public bool Finita { get; set; }
    public bool InvitoChiuso { get; set; }
    /// <summary>Quando è stata chiusa la proposta di controllare il saldo.</summary>
    public DateTime? SaldoChiusoIl { get; set; }
    public ContoScritto Conto { get; set; } = new();
    // Solo uscite.
    public List<VoceMensile> Voci { get; set; } = [];
    public VoceMensile Stipendio { get; set; } = new() { Nome = "Stipendio", Icona = "spese", Categoria = "Stipendio", Tipo = TipoMovimento.Entrata };
}

/// <summary>Cosa manca a una voce; <see cref="Niente"/> = completa.</summary>
public enum MancaVoce { Niente, NonIniziata, Nome, Importo, Giorno, Risposta }

/// <summary>Cosa manca, detto a chi scrive, e il campo da correggere: «nome», «libero», «importo», «giorno» o «risposta».</summary>
public sealed record Mancanza(string Frase, string? Campo = null);

/// <summary>Quale invito mostra la Home senza cifra.</summary>
public enum InvitoHome { Partiamo, Riprendiamo, SoloSaldo }

/// <summary>Ciò che l'intervista legge dello spazio; i movimenti vanno dal primo del mese a oggi+40 giorni.</summary>
public sealed record DatiIntervista(DatiCarte Carte, IReadOnlyList<Expense> Movimenti);

/// <summary>Le regole dell'intervista, senza rete né orologio.</summary>
public static class Intervista
{
    public static readonly IReadOnlyList<string> NomiConto = ["Conto in banca", "Carta prepagata", "Satispay"];

    public static StatoIntervista Nuova() => new()
    {
        Voci =
        [
            new() { Nome = "Affitto o mutuo", Icona = "casa", Categoria = "Casa" },
            new() { Nome = "Luce e gas", Icona = "bolletta", Categoria = "Casa" },
            new() { Nome = "Telefono", Icona = "telefono", Categoria = "Casa" },
            new() { Nome = "Abbonamenti", Icona = "ripeti", Categoria = "Svago" }
        ]
    };

    /// <summary>L'icona della voce di ogni mese con questo nome, senza badare alle maiuscole; null se non è una di quelle.</summary>
    public static string? IconaDellaVoce(string descrizione)
        => Nuova().Voci.FirstOrDefault(v => v.Nome.Equals(descrizione, StringComparison.OrdinalIgnoreCase))?.Icona;

    /// <summary>Il titolo di un passo; il saluto col nome lo aggiunge il componente.</summary>
    public static string Titolo(PassoIntervista passo) => passo switch
    {
        PassoIntervista.Soldi => "Dove tieni i soldi che usi di più?",
        PassoIntervista.Mese => "Cosa esce ogni mese, di sicuro?",
        PassoIntervista.Aiuto => "Vuoi che ti aiuti anche con…?",
        PassoIntervista.Fine => "Ecco da dove parti",
        _ => "Ciao!"
    };

    public static bool ChiedeSeUscita(VoceMensile v, DateTime oggi)
        => !v.DaPrima && v.Giorno > 0 && PrimaVolta.DataDelMese(v.Giorno, oggi) <= oggi.Date;

    public static MancaVoce Manca(VoceMensile v, DateTime oggi)
        => !v.Iniziata ? MancaVoce.NonIniziata
            : v.Nome.Trim().Length == 0 ? MancaVoce.Nome
            : !Denaro.Prova(v.Importo, out _) ? MancaVoce.Importo
            : v.Giorno == 0 ? MancaVoce.Giorno
            : ChiedeSeUscita(v, oggi) && v.GiaUscita is null ? MancaVoce.Risposta
            : MancaVoce.Niente;

    /// <summary>La frase per ciò che manca al conto, o null se è completo.</summary>
    public static Mancanza? ErroreConto(ContoScritto c, Guid? autore, IReadOnlyList<Card> carte)
        => c.Scelto.Length == 0 ? new("Tocca dove li tieni.", "nome")
            : c.Nome.Length == 0 ? new("Scrivi come si chiama, per esempio Postepay.", "libero")
            : CalcoliCarte.CartaColNome(c.Nome, autore, c.Carta, carte) is not null
                ? new($"«{c.Nome}» c'è già: scegli un altro nome.", c.Scelto == ContoScritto.AltroNome ? "libero" : "nome")
            : !CalcoliCarte.ProvaSaldo(c.Importo, out _) ? new("Scrivi quanto c'è, per esempio 850,00. Va bene anche 0.", "importo")
            : null;

    // La risposta di una creazione può essersi persa: la carta uguale a ciò che è scritto è quella.
    internal static Card? Ritrovata(ContoScritto c, Guid autore, IReadOnlyList<Card> vive)
        => CalcoliCarte.ProvaSaldo(c.Importo, out var saldo) && CalcoliCarte.CartaColNome(c.Nome, autore, null, vive) is { } carta
            && carta.OpeningBalance == saldo ? carta : null;

    /// <summary>Come <see cref="PrimaVolta.Di"/>, ma sapendo da che giorno vale il saldo della carta: ciò che è già fuori dal saldo
    /// riparte il mese prossimo, e ciò che non è uscito non si scrive mai con una data fino a oggi.</summary>
    public static PrimaVolta? Quando(VoceMensile v, DateTime oggi, DateTime? saldoDal)
    {
        if (v.Giorno == 0) return null;
        var data = PrimaVolta.DataDelMese(v.Giorno, oggi);
        var adesso = oggi.Date;
        if (data > adesso) return new(data, null, true);
        if (v.GiaUscita is not { } uscita) return null;
        if (uscita)
            return data > saldoDal?.Date
                ? new(data, data, false)
                : new(PrimaVolta.DataDelMese(v.Giorno, oggi.AddMonths(1)), null, true);

        return new(data, PrimaVolta.DataDaUscire(oggi), false);
    }

    public static DatiRegola? Regola(VoceMensile v, DateTime oggi, Guid? carta, DateTime? saldoDal)
        => Manca(v, oggi) == MancaVoce.Niente && Quando(v, oggi, saldoDal) is { } quando && Denaro.Prova(v.Importo, out var importo)
            ? new DatiRegola(importo, v.Nome.Trim(), v.Categoria, 1, v.Giorno, quando.Inizio, Kind: v.Tipo, Carta: carta)
            : null;

    /// <summary>Riporta voci e conto ai dati veri; ciò che è scritto a metà resta com'è. Le regole in <paramref name="create"/>,
    /// scritte in questa apertura, restano da correggere: non sono «di prima» e tengono la risposta data.</summary>
    public static void Riallinea(StatoIntervista s, Guid spazioId, Guid autore, DatiIntervista dati, DateTime oggi,
        IReadOnlySet<Guid>? create = null)
    {
        var vive = dati.Carte.Regole.Where(r => r.SpaceId == spazioId && CalcoliRicorrenti.Prossima(r, oggi) is not null).ToList();
        var pronte = Nuova();

        foreach (var v in s.Voci.Append(s.Stipendio).Where(v => v.Regola is { } id && vive.All(r => r.Id != id)).ToList())
        {
            if (v.Libera)
            {
                s.Voci.Remove(v);
                continue;
            }

            v.Nome = pronte.Voci.Append(pronte.Stipendio).FirstOrDefault(p => p.Icona == v.Icona)?.Nome ?? v.Nome;
            (v.Importo, v.Giorno, v.GiaUscita, v.Regola, v.Creata, v.DaPrima) = ("", 0, null, null, false, false);
        }

        var legate = s.Voci.Append(s.Stipendio).Select(v => v.Regola).ToHashSet();
        var fineMese = PrimaVolta.DataDelMese(31, oggi);
        foreach (var v in s.Voci.Append(s.Stipendio))
        {
            if (v.Regola is null && !v.Libera && !v.Iniziata)
            {
                var nome = SchemaCampi.ChiaveConfronto(v.Nome);
                // Solo una regola propria e semplice, come quelle che scrive l'intervista.
                v.Regola = vive.FirstOrDefault(r => r.Kind == v.Tipo && r.PaidBy == autore && r.EveryMonths == 1 && r.Installments is null && !r.IsFund
                    && !legate.Contains(r.Id) && SchemaCampi.ChiaveConfronto(r.Description) == nome)?.Id;
                legate.Add(v.Regola);
            }

            if (vive.FirstOrDefault(r => r.Id == v.Regola) is not { } regola) continue;
            v.Nome = regola.Description;
            v.Importo = Denaro.TestoDigitabile(regola.Amount);
            v.Giorno = regola.DayOfMonth;
            var creata = create?.Contains(regola.Id) == true;
            v.DaPrima = !creata && Partita(regola, dati.Movimenti, oggi);
            v.GiaUscita = ChiedeSeUscita(v, oggi) ? (creata ? v.GiaUscita : null) ?? regola.StartsOn.Date > fineMese : null;
        }

        var carte = CalcoliRicorrenti.CarteSceglibili(spazioId, dati.Carte.Carte);
        s.Conto.Carta ??= Ritrovata(s.Conto, autore, carte)?.Id;
        if (s.Conto.Carta is not { } contoId) return;
        if (carte.FirstOrDefault(c => c.Id == contoId) is not { } carta)
        {
            s.Conto = new();
            return;
        }

        (s.Conto.Scelto, s.Conto.Libero) = NomiConto.Contains(carta.Name) ? (carta.Name, "") : (ContoScritto.AltroNome, carta.Name);
        s.Conto.Importo = Denaro.TestoDigitabile(CalcoliCarte.SaldoAFineDi(carta.Id, dati.Carte, oggi));
    }

    // Una regola partita ha già lasciato traccia: non si toglie e non le si sposta l'inizio.
    internal static bool Partita(RecurringExpense r, IReadOnlyList<Expense> movimenti, DateTime oggi)
        => r.StartsOn.Date < new DateTime(oggi.Year, oggi.Month, 1)
            || movimenti.Any(m => m.RecurringId == r.Id && m.SpentOn.Date <= oggi.Date);

    public static bool SpazioVuoto(DatiIntervista dati, bool haCategorieUsate)
        => !haCategorieUsate && dati.Carte.Carte.Count == 0 && dati.Carte.Regole.Count == 0 && dati.Movimenti.Count == 0;

    // Aver passato dei passi senza scrivere non conta: non c'è niente «al suo posto».
    public static bool HaScritto(StatoIntervista s)
        => s.Conto.Iniziato || s.Conto.Carta is not null || s.Voci.Append(s.Stipendio).Any(v => v.Iniziata || v.Regola is not null);
}
