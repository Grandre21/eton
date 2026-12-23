using Eton.Models;
using Eton.Shared;

namespace Eton.Services;

public enum PassoMeno { Categoria, Quanto, Fine }
public enum PassoParte { Nome, Serve, Quanto, Fine }

/// <summary>La bozza di «spendere meno». Vive in memoria, una per spazio.</summary>
public sealed class BozzaMeno
{
    public PassoMeno Passo { get; set; }
    // Una categoria, oppure Procedure.Altro.
    public string Scelta { get; set; } = "";
    public string Libera { get; set; } = "";
    public string Importo { get; set; } = "";
    // Una scrittura è già partita: la risposta può essersi persa.
    public bool Tentata { get; set; }
    // L'id del limite nasce prima della scrittura e resta.
    public Guid? Limite { get; set; }
    // Il limite è scritto.
    public bool Finita { get; set; }
    public string Categoria => (Scelta == Procedure.Altro ? Libera : Scelta).Trim();
}

/// <summary>La bozza di «mettere da parte».</summary>
public sealed class BozzaParte
{
    public PassoParte Passo { get; set; }
    // Un nome proposto, oppure Procedure.Altro; vuoto se Salvadanaio c'è.
    public string Scelto { get; set; } = "";
    public string Libero { get; set; } = "";
    // Uno che c'era già, o quello di questa bozza.
    public Guid? Salvadanaio { get; set; }
    // Salvadanaio è di questa bozza: l'id nasce prima della scrittura, che può non essere avvenuta.
    public bool Creato { get; set; }
    public string Serve { get; set; } = "";
    public DateTime? Entro { get; set; }
    // «Adesso»; vuoto = niente.
    public string Importo { get; set; } = "";
    public bool OgniMese { get; set; }
    // 1-28.
    public int Giorno { get; set; } = 1;
    // La carta di partenza; null = la principale, poi la prima, poi nessuna.
    public Guid? Da { get; set; }
    // I soldi non vengono da una carta di Eton (contanti, stipendio): Da non conta.
    public bool DaFuori { get; set; }
    public bool Tentata { get; set; }
    // Gli id nascono prima della scrittura e restano.
    public Guid? Trasferimento { get; set; }
    public Guid? Passaggio { get; set; }
    public bool Finita { get; set; }
    // L'obiettivo che aveva il salvadanaio che c'era, se la bozza l'ha cambiato: serve ad «Annulla».
    public (decimal? Cifra, DateTime? Entro)? ObiettivoPrima { get; set; }
    public string Nome => (Scelto == Procedure.Altro ? Libero : Scelto).Trim();
}

/// <summary>Ciò che le procedure leggono dello spazio; <see cref="RigheMese"/> sono i movimenti del mese in corso.</summary>
public sealed record DatiProcedure(DatiCarte Carte, IReadOnlyList<CategoryBudget> Limiti, IReadOnlyList<string> Personali,
    IReadOnlyList<Expense> RigheMese);

/// <summary>Le regole delle due procedure guidate, senza rete né orologio.</summary>
public static class Procedure
{
    public const string Altro = "*";
    public static readonly IReadOnlyList<string> NomiParte = ["Vacanze", "Imprevisti", "Un regalo"];
    public const string ServeUnConto = "Prima dimmi quanti soldi hai: un salvadanaio sta dentro un conto.";

    public static string LimiteGiaPresente(string categoria) => $"Per «{categoria}» c'è già un limite: lo trovi in Home.";

    /// <summary>Il nome come lo scrive Eton se la categoria di spesa c'è già (senza badare alle maiuscole), altrimenti quello scritto.</summary>
    public static string CategoriaVera(string scritta, IReadOnlyList<string> personali)
        => CategorieSpesa.Di(TipoMovimento.Spesa, personali)
            .FirstOrDefault(c => c.Equals(scritta.Trim(), StringComparison.OrdinalIgnoreCase)) ?? scritta.Trim();

    /// <summary>Che cosa manca al passo della bozza; null se si può andare avanti. A Fine ricontrolla tutti i passi.</summary>
    public static Mancanza? Manca(BozzaMeno b, DatiProcedure dati)
    {
        if (b.Passo is PassoMeno.Categoria or PassoMeno.Fine)
        {
            if (b.Scelta.Length == 0) return new("Tocca una categoria.", "categoria");
            if (b.Categoria.Length == 0) return new("Scrivi un nome, per esempio Medicine.", "libera");

            var vera = CategoriaVera(b.Categoria, dati.Personali);
            if (dati.Limiti.Any(l => l.EndsOn is null && l.Id != b.Limite && l.Category == vera))
                return new(LimiteGiaPresente(vera), b.Scelta == Altro ? "libera" : "categoria");
            if (!CategorieSpesa.Di(TipoMovimento.Spesa, dati.Personali).Contains(vera)
                && CategorieSpesa.ErroreNome(vera, dati.Personali) is { } errore)
                return new(errore, "libera");
        }

        if (b.Passo is PassoMeno.Quanto or PassoMeno.Fine)
        {
            var esito = Denaro.Verifica(b.Importo, out _);
            if (esito == EsitoImporto.Vuoto) return new("Scrivi la cifra, per esempio 60,00.", "importo");
            if (Testi.MessaggioImporto(esito) is { } frase) return new(frase, "importo");
        }

        return null;
    }

    public static Mancanza? Manca(BozzaParte b, Guid spazioId, Guid? autore, DatiProcedure dati)
    {
        if (b.Passo is PassoParte.Nome or PassoParte.Fine)
        {
            if (b.Salvadanaio is { } scelto && !b.Creato)
            {
                if (Salvadanai(spazioId, dati.Carte).All(c => c.Id != scelto))
                    return new("Quel salvadanaio non c'è più: scegline un altro.", "nome");
            }
            // Da creare: anche quello della bozza, se la creazione non è avvenuta.
            else if (dati.Carte.Carte.All(c => c.Id != b.Salvadanaio))
            {
                if (CalcoliCarte.Madri(CalcoliCarte.Elenco(spazioId, dati.Carte), null).Count == 0)
                    return new(ServeUnConto, "nome");
                if (b.Scelto.Length == 0) return new("Tocca un nome.", "nome");
                if (b.Nome.Length == 0) return new("Scrivi un nome, per esempio Bici nuova.", "libero");
                if (!CalcoliCarte.NomeValido(b.Nome)) return new("Il nome può avere al massimo 40 caratteri.", "libero");
                if (CalcoliCarte.CartaColNome(b.Nome, autore, null, dati.Carte.Carte) is { } altra)
                    return new(altra.Kind == TipoCarta.Risparmio
                            ? $"«{b.Nome}» c'è già: sceglilo qui sopra, oppure scrivi un altro nome."
                            : $"«{b.Nome}» c'è già: scegli un altro nome.",
                        b.Scelto == Altro ? "libero" : "nome");
            }
        }

        if ((b.Passo is PassoParte.Serve or PassoParte.Fine) && CalcoliObiettivo.ErroreImporto(b.Serve, b.Entro) is { } serve)
            return new(serve, "serve");

        if (b.Passo is PassoParte.Quanto or PassoParte.Fine)
        {
            var esito = Denaro.Verifica(b.Importo, out _);
            // Lo zero vale come il campo vuoto.
            var niente = esito == EsitoImporto.Vuoto || (esito == EsitoImporto.NonPositivo && CalcoliCarte.ProvaValore(b.Importo, out _));
            if (niente && b.OgniMese) return new("Per ripeterlo ogni mese serve una cifra, per esempio 50,00.", "importo");
            if (!niente && Testi.MessaggioImporto(esito) is { } frase) return new(frase, "importo");
            if (b.OgniMese && b.DaFuori) return new("Per ripeterlo ogni mese scegli da quale carta prenderli.", "da");
        }

        return null;
    }

    /// <summary>I salvadanai che si possono scegliere: in uso e dello spazio.</summary>
    public static IReadOnlyList<Card> Salvadanai(Guid spazioId, DatiCarte dati)
        => CalcoliCarte.ConSezioni(CalcoliCarte.Elenco(spazioId, dati))
            .Where(v => v.Carta is { Kind: TipoCarta.Risparmio }).Select(v => v.Carta!).ToList();

    /// <summary>La carta da cui si prendono: null se vengono da fuori; altrimenti b.Da se è ancora sceglibile, poi la
    /// principale, poi la prima; null se non ce n'è.</summary>
    public static Card? Partenza(BozzaParte b, Guid spazioId, DatiCarte dati)
    {
        if (b.DaFuori) return null;
        // La principale è già la prima dell'elenco.
        var carte = CalcoliRicorrenti.CarteSceglibili(spazioId, dati.Carte);
        return carte.FirstOrDefault(c => c.Id == b.Da) ?? carte.FirstOrDefault();
    }

    /// <summary>La cifra della Home oggi e dopo il salvataggio, col ricalcolo vero su una copia dei dati. Le due null se la
    /// Home non ha una cifra.</summary>
    public static (decimal? Prima, decimal? Dopo) Effetto(BozzaParte b, Guid spazioId, DatiProcedure dati, DateTime oggi)
    {
        if (CalcoliSpendibile.Calcola(spazioId, dati.Carte, oggi, dati.RigheMese)?.Cifra is not { } prima) return (null, null);
        // Un trasferimento già scritto è già dentro «prima».
        if (!Denaro.Prova(b.Importo, out var adesso) || Trasferito(b, dati.Carte)) return (prima, prima);

        // La ripetizione non entra nella copia: la prima cade il mese dopo, fuori dalla cifra di questo.
        var copia = dati.Carte with
        {
            Trasferimenti =
            [
                .. dati.Carte.Trasferimenti,
                new CardTransfer
                {
                    Id = Guid.NewGuid(), SpaceId = spazioId, FromCardId = Partenza(b, spazioId, dati.Carte)?.Id,
                    ToCardId = b.Salvadanaio ?? Guid.NewGuid(), Amount = adesso, TransferredOn = oggi.Date
                }
            ]
        };
        return (prima, CalcoliSpendibile.Calcola(spazioId, copia, oggi, dati.RigheMese)?.Cifra);
    }

    /// <summary>Le frasi di «Va bene così?», già in ordine.</summary>
    public static IReadOnlyList<string> Riepilogo(BozzaMeno b, Guid spazioId, DatiProcedure dati, DateTime oggi)
    {
        var categoria = CategoriaVera(b.Categoria, dati.Personali);
        Denaro.Prova(b.Importo, out var limite);

        string nelMese;
        var inizio = CalcoliBudget.InizioDiUnNuovo(dati.Limiti, categoria, oggi);
        if (inizio > CalcoliBudget.PrimoDelMese(oggi))
            nelMese = $"Comincia a {CalcoliSpese.NomeMese(inizio.Month)}.";
        else
        {
            var resto = limite - Speso(categoria, dati, oggi);
            nelMese = resto >= 0
                ? $"Questo mese ne restano {Denaro.Testo(resto)}."
                : $"Questo mese sei già oltre di {TestiSegna.Euro(-resto)}: puoi partire lo stesso, e a {CalcoliSpese.NomeMese(oggi.AddMonths(1).Month)} si ricomincia.";
        }

        return
        [
            $"{categoria}: al massimo {TestiSegna.Euro(limite)} al mese.",
            nelMese,
            CalcoliSpendibile.Calcola(spazioId, dati.Carte, oggi, dati.RigheMese)?.Cifra is { } cifra
                ? $"La cifra della Home non cambia: resta {ConSegnoMeno(cifra)}. Un limite ti dice a che punto sei, non blocca niente."
                : "Un limite ti dice a che punto sei, non blocca niente."
        ];
    }

    public static IReadOnlyList<string> Riepilogo(BozzaParte b, Guid spazioId, DatiProcedure dati, DateTime oggi)
    {
        var salvadanaio = dati.Carte.Carte.FirstOrDefault(c => c.Id == b.Salvadanaio);
        var conImporto = Denaro.Prova(b.Importo, out var adesso);
        var nome = salvadanaio?.Name ?? b.Nome;
        var saldo = (Trasferito(b, dati.Carte) ? 0 : adesso)
            + (salvadanaio is null ? 0 : CalcoliCarte.SaldoAFineDi(salvadanaio.Id, dati.Carte, oggi));
        // Con «quanto serve» vuoto resta l'obiettivo che il salvadanaio ha già.
        var serve = CalcoliObiettivo.Leggi(b.Serve) ?? salvadanaio?.Obiettivo;

        var (prima, dopo) = Effetto(b, spazioId, dati, oggi);
        var frasi = new List<string>
        {
            serve is { } obiettivo
                ? $"{nome}: da parte ci sono {ConSegnoMeno(saldo)} dei {ConSegnoMeno(obiettivo)} che servono{(saldo >= obiettivo ? ", ci sei già" : "")}."
                : $"{nome}: da parte ci sono {ConSegnoMeno(saldo)}.",
            FraseHome(prima, dopo)
        };
        if (conImporto)
            frasi.Add("In banca questi soldi li sposti tu: Eton li segna soltanto."
                + (b.OgniMese ? $" Ogni mese, {TestiSegna.Il(b.Giorno)}, li segna da solo." : ""));
        return frasi;
    }

    /// <summary>Speso in questa categoria nel mese di oggi.</summary>
    public static decimal Speso(string categoria, DatiProcedure dati, DateTime oggi)
        => CalcoliSpese.PerMese(dati.RigheMese, oggi.Year, oggi.Month).Categorie
            .FirstOrDefault(c => c.Categoria == categoria)?.Totale ?? 0;

    /// <summary>La proposta «il saldo è fermo»: da 30 giorni in poi e, se è stata chiusa, dopo altri 30 giorni.</summary>
    public static bool ProponiSaldo(int? giorni, DateTime? chiusaIl, DateTime oggi)
        => CalcoliCarte.ServePromemoria(giorni)
            && (chiusaIl is not { } chiusa || (oggi.Date - chiusa.Date).Days >= CalcoliCarte.GiorniPromemoria);

    private static bool Trasferito(BozzaParte b, DatiCarte dati) => dati.Trasferimenti.Any(t => t.Id == b.Trasferimento);

    private static string FraseHome(decimal? prima, decimal? dopo)
    {
        if (prima is not { } p || dopo is not { } d)
            return "La Home non ha ancora una cifra: quando scrivi quanto hai, questi restano a parte.";
        if (p == d) return $"La cifra della Home non cambia: resta {ConSegnoMeno(p)}.";
        return $"La cifra della Home passa da {ConSegnoMeno(p)} a {ConSegnoMeno(d)}{(d < 0 ? ": così non ci starebbe tutto quello che deve ancora uscire" : "")}.";
    }

    // La cifra con l'euro e il segno «−» del resto dell'app.
    private static string ConSegnoMeno(decimal importo)
        => importo < 0 ? "\u2212" + TestiSegna.Euro(-importo) : TestiSegna.Euro(importo);
}
