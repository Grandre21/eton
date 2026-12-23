using Eton.Models;
using Eton.Services;
using Supabase.Postgrest.Exceptions;

namespace Eton.Shared;

public enum Procedura { Meno, Parte }

/// <summary>Le bozze delle due procedure di uno spazio.</summary>
public sealed class BozzeProcedura
{
    public BozzaMeno Meno { get; set; } = new();
    public BozzaParte Parte { get; set; } = new();
    // Quella che ha già visto «Va bene così?»: da lì in poi ogni Avanti ci torna.
    internal BozzaParte? Riepilogata { get; set; }
    // Ciò che «Sposta soldi» ha portato e che non è ancora nella bozza.
    internal (string? Importo, Guid? Da, bool DaFuori)? Riporto { get; set; }

    internal void Riporta()
    {
        if (Riporto is not { } riporto) return;
        if (!string.IsNullOrWhiteSpace(riporto.Importo)) Parte.Importo = riporto.Importo;
        if (riporto.DaFuori) (Parte.Da, Parte.DaFuori) = (null, true);
        else if (riporto.Da is { } carta) (Parte.Da, Parte.DaFuori) = (carta, false);
        Riporto = null;
    }
}

/// <summary>Ciò che resta di una procedura salvata: la frase dell'avviso, quella detta a voce e «Annulla».</summary>
public sealed record EsitoProcedura(Func<decimal?, string> Conferma, string Detto, Func<Task<bool>> Annulla);

/// <summary>Una procedura guidata in corso: a che passo è, che cosa dice e che cosa fa andando avanti e indietro.</summary>
public sealed class GuidaProcedura(Procedura quale, BozzeProcedura bozze, IArchivioProcedure archivio, Guid spazioId, Guid autore)
{
    private readonly ScrittoreProcedure scrittore = new(archivio);

    public Procedura Quale => quale;
    public BozzaMeno Meno => bozze.Meno;
    public BozzaParte Parte => bozze.Parte;
    public DatiProcedure? Dati { get; private set; }
    public Mancanza? Errore { get; private set; }

    public int Numero => (quale == Procedura.Meno ? (int)Meno.Passo : (int)Parte.Passo) + 1;
    public int Totale => quale == Procedura.Meno ? 3 : 4;

    internal Guid SpazioId => spazioId;
    internal string NomeParte => Dati?.Carte.Carte.FirstOrDefault(c => c.Id == Parte.Salvadanaio)?.Name ?? Parte.Nome;

    public string Titolo => (quale, Numero) switch
    {
        (Procedura.Meno, 1) => "In cosa vuoi spendere meno?",
        (Procedura.Meno, 2) => "Quanto al mese, al massimo?",
        (Procedura.Parte, 1) => "Per che cosa metti da parte?",
        (Procedura.Parte, 2) => "Quanto ti serve, ed entro quando?",
        (Procedura.Parte, 3) => "Quanto metti da parte adesso?",
        _ => "Va bene così?"
    };

    public string? Frase => (quale, Numero) switch
    {
        (Procedura.Meno, 1) => "Tocca una cosa sola. Se non c'è, la scrivi tu.",
        (Procedura.Meno, 2) => "Decidi tu la cifra: si cambia quando vuoi.",
        (Procedura.Parte, 1) => "Un nome basta: poi lo ritrovi in «Carte».",
        (Procedura.Parte, 2) => "Se non lo sai, vai avanti: lo scrivi più in là.",
        (Procedura.Parte, 3) => "Anche niente, se per ora vuoi solo tenere il conto.",
        _ => null
    };

    public string? Disegno => Numero > 1 ? null : quale == Procedura.Meno ? "limite" : "parte";

    /// <summary>Il pulsante del passo; null se non ce n'è.</summary>
    public string? TestoAvanti
    {
        get
        {
            // Senza un conto il passo ha il suo pulsante, e non c'è niente da mandare avanti.
            if (SenzaConto) return null;
            if (Numero < Totale) return "Avanti";
            if (quale == Procedura.Meno) return "Crea il limite";
            if (Denaro.Prova(Parte.Importo, out _)) return "Mettili da parte";
            if (Parte is { Salvadanaio: not null, Creato: false }) return "Salva";
            return $"Crea «{AvvisoSegna.Corto(NomeParte)}»";
        }
    }

    /// <summary>La frase d'errore sotto il passo; null per «serve», che CampiObiettivo mostra già accanto al campo.</summary>
    public string? FraseErrore => Errore is { Campo: "serve" } ? null : Errore?.Frase;

    /// <summary>Il selettore CSS del campo che ha l'errore.</summary>
    public string? Selettore => Errore?.Campo switch
    {
        null => null,
        "serve" => "[data-campo=serve] [aria-invalid=true]",
        var campo => $"[data-campo={campo}]"
    };

    public string TestoSalta => Numero < Totale ? "Salta" : quale == Procedura.Meno ? "Non creare il limite" : "Non mettere da parte";

    public bool SenzaConto => quale == Procedura.Parte && Dati is not null
        && !Dati.Carte.Carte.Any(c => c.Id == Parte.Salvadanaio)
        && CalcoliCarte.Madri(CalcoliCarte.Elenco(spazioId, Dati.Carte), null).Count == 0;

    /// <summary>Il selettore CSS del campo scritto a mano del primo passo, quando è quello in uso; se no null.</summary>
    public string? CampoDaRiprendere => Dati is null || SenzaConto || Numero != 1 ? null : quale switch
    {
        Procedura.Meno when Meno.Scelta == Procedure.Altro => "[data-campo=libera]",
        Procedura.Parte when Parte.Scelto == Procedure.Altro => "[data-campo=libero]",
        _ => null
    };

    /// <summary>Legge i dati e, se «Sposta soldi» ha portato una cifra, la mette nella bozza togliendo prima la metà già scritta.</summary>
    public async Task ApriAsync()
    {
        await LeggiAsync();
        if (quale == Procedura.Parte && bozze.Riporto is not null) await VaiAAsync(Numero);
    }

    private async Task LeggiAsync() => Dati = await archivio.LeggiAsync(spazioId);

    /// <summary>Al passo dopo o, da «Va bene così?», salva. Torna l'esito solo se ha salvato.</summary>
    public async Task<EsitoProcedura?> AvantiAsync(DateTime oggi)
    {
        if (Dati is not { } dati) return null;
        Errore = null;

        // La cifra nuova aspetta ancora: quella vecchia non si salva, e la nuova si vede prima di confermarla.
        if (quale == Procedura.Parte && bozze.Riporto is not null)
        {
            await VaiAAsync(Numero);
            return null;
        }

        if (Numero < Totale)
        {
            Errore = quale == Procedura.Meno ? Procedure.Manca(Meno, dati) : Procedure.Manca(Parte, spazioId, autore, dati);
            if (Errore is not null) return null;

            if (quale == Procedura.Meno)
            {
                // Con la cifra già scritta si è tornati solo a cambiare la categoria.
                Meno.Passo = Meno.Passo == PassoMeno.Categoria && Denaro.Prova(Meno.Importo, out _) ? PassoMeno.Fine : Meno.Passo + 1;
            }
            else
            {
                Parte.Passo = bozze.Riepilogata == Parte ? PassoParte.Fine : Parte.Passo + 1;
                if (Parte.Passo == PassoParte.Fine) bozze.Riepilogata = Parte;
            }

            return null;
        }

        Mancanza? manca;
        try
        {
            manca = quale == Procedura.Meno
                ? await scrittore.SalvaAsync(spazioId, autore, Meno, oggi)
                : await scrittore.SalvaAsync(spazioId, autore, Parte, oggi);
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[Procedure] Salvataggio non riuscito: {ex.Message}");
            Errore = new(quale == Procedura.Meno && ex is PostgrestException rifiuto
                    && CalcoliBudget.RifiutoPerSovrapposizione(rifiuto.StatusCode, rifiuto.Content)
                ? Procedure.LimiteGiaPresente(Procedure.CategoriaVera(Meno.Categoria, dati.Personali))
                : "Non è stato possibile salvare: riprova fra un momento. Quello che hai scritto è ancora qui.");
            return null;
        }

        if (manca is not null)
        {
            await RileggiAsync();
            if (quale == Procedura.Meno) Meno.Passo = manca.Campo == "importo" ? PassoMeno.Quanto : PassoMeno.Categoria;
            else Parte.Passo = manca.Campo switch { "importo" or "da" => PassoParte.Quanto, "serve" => PassoParte.Serve, _ => PassoParte.Nome };
            Errore = manca;
            return null;
        }

        return quale == Procedura.Meno ? ConcludiMeno(dati) : ConcludiParte();
    }

    private EsitoProcedura ConcludiMeno(DatiProcedure dati)
    {
        var limite = Meno;
        var categoria = Procedure.CategoriaVera(limite.Categoria, dati.Personali);
        Denaro.Prova(limite.Importo, out var massimo);
        var alMese = TestiSegna.Euro(massimo);
        bozze.Meno = new();
        return new(
            _ => $"Al massimo {AvvisoSegna.InGrassetto(alMese)} al mese per {AvvisoSegna.InGrassetto(categoria)}. Lo vedi in Home e in Spese.",
            $"Fatto: al massimo {alMese} al mese per {categoria}. Vuoi altro?",
            async () =>
            {
                if (!await scrittore.AnnullaAsync(spazioId, limite)) return false;
                if (bozze.Meno is { Scelta: "", Libera: "", Importo: "" }) bozze.Meno = limite;
                return true;
            });
    }

    private EsitoProcedura ConcludiParte()
    {
        var parte = Parte;
        var nome = CalcoliCarte.NomeDaSalvare(NomeParte);
        var conCifra = Denaro.Prova(parte.Importo, out var messi);
        var cifra = TestiSegna.Euro(messi);
        var inNome = AvvisoSegna.InGrassetto(nome);
        bozze.Parte = new();
        return new(
            resta => !conCifra
                ? $"{inNome} è pronto: lo trovi in «Carte»."
                : $"Messi {AvvisoSegna.InGrassetto(cifra)} in {inNome}: in banca li sposti tu." + TestiSegna.Resta(resta, AvvisoSegna.InGrassetto),
            conCifra ? $"Fatto: {nome}, con {cifra} da parte. Vuoi altro?" : $"Fatto: {nome}. Vuoi altro?",
            async () =>
            {
                if (!await scrittore.AnnullaAsync(spazioId, parte)) return false;
                if (bozze.Parte is { Scelto: "", Libero: "", Salvadanaio: null, Serve: "", Entro: null, Importo: "", OgniMese: false })
                    bozze.Parte = parte;
                return true;
            });
    }

    public void Scritto() => Errore = null;

    public void ScegliCategoria(string categoria)
    {
        Meno.Scelta = categoria;
        if (categoria != Procedure.Altro) Meno.Libera = "";
        Errore = null;
    }

    public void ScegliNome(string nome)
    {
        if (Parte.Salvadanaio is not null)
        {
            // Quanto serve ed entro quando erano del salvadanaio lasciato.
            if (!Parte.Creato) (Parte.Serve, Parte.Entro) = ("", null);
            (Parte.Salvadanaio, Parte.Creato, Parte.ObiettivoPrima) = (null, false, null);
        }

        Parte.Scelto = nome;
        Errore = null;
    }

    public void ScegliSalvadanaio(Card carta)
    {
        Errore = null;
        // Ritoccato lo stesso, restano le modifiche fatte dopo.
        if (Parte.Salvadanaio == carta.Id) return;
        (Parte.Salvadanaio, Parte.Creato, Parte.Scelto, Parte.ObiettivoPrima) = (carta.Id, false, "", null);
        Parte.Serve = carta.Obiettivo is { } obiettivo ? Denaro.TestoDigitabile(obiettivo) : "";
        Parte.Entro = carta.ObiettivoEntro;
    }

    /// <summary>Falso se non si è tornati: senza <see cref="Errore"/> si era al primo passo, con Errore non è riuscito
    /// l'annullamento.</summary>
    public async Task<bool> IndietroAsync()
    {
        if (Numero == 1)
        {
            Errore = null;
            return false;
        }

        var passo = Numero - 1;
        await VaiAAsync(passo);
        return Numero == passo;
    }

    /// <summary>Al passo indicato, da 1; prima toglie ciò che un salvataggio a metà ha scritto.</summary>
    public async Task VaiAAsync(int passo)
    {
        Errore = null;
        if (quale == Procedura.Meno ? Meno is { Tentata: true, Finita: false } : Parte is { Tentata: true, Finita: false })
        {
            var tolto = quale == Procedura.Meno
                ? await scrittore.AnnullaAsync(spazioId, Meno)
                : await scrittore.AnnullaAsync(spazioId, Parte);
            if (!tolto)
            {
                Errore = new("Una parte era già stata scritta e non riesco a toglierla: riprova fra un momento.");
                return;
            }

            await RileggiAsync();
        }

        if (quale == Procedura.Parte) bozze.Riporta();
        if (quale == Procedura.Meno) Meno.Passo = (PassoMeno)(passo - 1);
        else Parte.Passo = (PassoParte)(passo - 1);
    }

    // Dopo un rifiuto o un annullamento i dati di prima possono essere vecchi; se la lettura non riesce restano quelli.
    private async Task RileggiAsync()
    {
        try
        {
            await LeggiAsync();
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[Procedure] Lettura non riuscita: {ex.Message}");
        }
    }
}
