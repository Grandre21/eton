using Eton.Models;

namespace Eton.Services;

/// <summary>Ciò che le procedure guidate leggono e scrivono; il vero è <see cref="ArchivioProcedure"/>.</summary>
public interface IArchivioProcedure
{
    Task<DatiProcedure> LeggiAsync(Guid spazioId);
    Task CreaCategoriaAsync(Guid spazioId, Guid autore, string nome);
    Task CreaLimiteAsync(Guid spazioId, Guid autore, string categoria, decimal importo, DateTime inizio, Guid id);
    Task<bool> TogliLimiteAsync(Guid limiteId);
    Task CreaSalvadanaioAsync(Guid spazioId, Guid autore, string nome, DateTime oggi, Guid madre, Guid id);
    Task<bool> SalvaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro);
    Task TrasferisciAsync(Guid spazioId, Guid autore, Guid? da, Guid a, decimal importo, DateTime data, Guid id);
    Task<bool> AnnullaTrasferimentoAsync(Guid id);
    Task CreaPassaggioAsync(Guid spazioId, Guid autore, Guid da, Guid a, DatiPassaggio dati, Guid id);
    Task<bool> TogliPassaggioAsync(Guid id);
    /// <summary>Archivia, poi elimina.</summary>
    Task TogliSalvadanaioAsync(Card letta);
}

/// <summary>
/// Le scritture delle procedure guidate, una per volta. Gli id nascono nella bozza prima di scrivere e si rilegge prima:
/// se una scrittura fallisce l'errore risale e riprovando si riparte da lì, senza doppioni.
/// </summary>
public sealed class ScrittoreProcedure(IArchivioProcedure archivio)
{
    internal const string Nota = "Messi da parte";

    private readonly SemaphoreSlim _turno = new(1);

    /// <summary>Null se è scritto. Una Mancanza se intanto è cambiato qualcosa, e allora non ha scritto.</summary>
    public Task<Mancanza?> SalvaAsync(Guid spazioId, Guid autore, BozzaMeno b, DateTime oggi)
        => UnaPerVolta<Mancanza?>(async () =>
        {
            if (b.Finita) return null;

            var dati = await archivio.LeggiAsync(spazioId);
            var categoria = Procedure.CategoriaVera(b.Categoria, dati.Personali);
            Denaro.Prova(b.Importo, out var importo);

            // La risposta della creazione può essersi persa: con quell'id il limite è scritto.
            if (dati.Limiti.Any(l => l.Id == b.Limite))
            {
                b.Finita = true;
                return null;
            }

            b.Passo = PassoMeno.Fine;
            if (Procedure.Manca(b, dati) is { } manca) return manca;

            b.Tentata = true;
            if (!CategorieSpesa.Di(TipoMovimento.Spesa, dati.Personali).Contains(categoria))
                await archivio.CreaCategoriaAsync(spazioId, autore, categoria);
            var inizio = CalcoliBudget.InizioDiUnNuovo(dati.Limiti, categoria, oggi);
            var id = b.Limite ??= Guid.NewGuid();
            await archivio.CreaLimiteAsync(spazioId, autore, categoria, importo, inizio, id);
            b.Finita = true;
            return null;
        });

    public Task<Mancanza?> SalvaAsync(Guid spazioId, Guid autore, BozzaParte b, DateTime oggi)
        => UnaPerVolta<Mancanza?>(async () =>
        {
            if (b.Finita) return null;

            var dati = await archivio.LeggiAsync(spazioId);
            b.Passo = PassoParte.Fine;
            if (Procedure.Manca(b, spazioId, autore, dati) is { } manca) return manca;

            var partenza = Procedure.Partenza(b, spazioId, dati.Carte)?.Id;
            var salvadanaio = b.Salvadanaio ?? Guid.NewGuid();
            var carta = dati.Carte.Carte.FirstOrDefault(c => c.Id == salvadanaio);
            // Nuovo, o non scritto al giro di prima.
            if (carta is null)
            {
                // Manca ha già controllato che una madre c'è.
                var voci = CalcoliCarte.ConSezioni(CalcoliCarte.Elenco(spazioId, dati.Carte));
                (b.Salvadanaio, b.Creato, b.Tentata) = (salvadanaio, true, true);
                await archivio.CreaSalvadanaioAsync(spazioId, autore, CalcoliCarte.NomeDaSalvare(b.Nome), oggi,
                    CalcoliCarte.MadrePerNuovo(voci, partenza)!.Chiave, salvadanaio);
            }

            await SalvaObiettivo(b, salvadanaio, carta);

            if (Denaro.Prova(b.Importo, out var adesso))
            {
                var id = b.Trasferimento ??= Guid.NewGuid();
                if (dati.Carte.Trasferimenti.All(t => t.Id != id))
                {
                    b.Tentata = true;
                    await archivio.TrasferisciAsync(spazioId, autore, partenza, salvadanaio, adesso, oggi, id);
                }
            }

            if (b.OgniMese && partenza is { } da && dati.Carte.Passaggi.All(p => p.Id != b.Passaggio))
            {
                var id = b.Passaggio ??= Guid.NewGuid();
                var inizio = PrimaVolta.DataDelMese(b.Giorno, oggi.AddMonths(1));
                b.Tentata = true;
                await archivio.CreaPassaggioAsync(spazioId, autore, da, salvadanaio,
                    new DatiPassaggio(ModoPassaggio.Fisso, adesso, CadenzaPassaggio.Mensile, b.Giorno, null, inizio, Nota), id);
            }

            b.Finita = true;
            return null;
        });

    /// <summary>Toglie il limite che questa bozza ha scritto; falso se non ci è riuscito.</summary>
    public Task<bool> AnnullaAsync(Guid spazioId, BozzaMeno b)
        => Annulla(async () =>
        {
            if (b.Limite is { } limite
                && !await Tolto(spazioId, archivio.TogliLimiteAsync(limite), d => d.Limiti.Any(l => l.Id == limite)))
                return false;
            (b.Limite, b.Tentata, b.Finita) = (null, false, false);
            return true;
        });

    /// <summary>Toglie ciò che questa bozza ha scritto; falso se non ci è riuscito. La categoria e i nomi restano nella bozza.</summary>
    public Task<bool> AnnullaAsync(Guid spazioId, BozzaParte b)
        => Annulla(async () =>
        {
            if (b.Passaggio is { } passaggio)
            {
                if (!await Tolto(spazioId, archivio.TogliPassaggioAsync(passaggio), d => d.Carte.Passaggi.Any(p => p.Id == passaggio)))
                    return false;
                b.Passaggio = null;
            }

            if (b.Trasferimento is { } trasferimento)
            {
                if (!await Tolto(spazioId, archivio.AnnullaTrasferimentoAsync(trasferimento),
                    d => d.Carte.Trasferimenti.Any(t => t.Id == trasferimento)))
                    return false;
                b.Trasferimento = null;
            }

            if (!await AnnullaSalvadanaio(spazioId, b)) return false;

            (b.Finita, b.Tentata) = (false, false);
            return true;
        });

    // Carta null = appena creata. Con «quanto serve» vuoto non si toglie l'obiettivo di un salvadanaio che c'era.
    private async Task SalvaObiettivo(BozzaParte b, Guid salvadanaio, Card? carta)
    {
        var serve = CalcoliObiettivo.Leggi(b.Serve);
        var entro = serve is null ? null : b.Entro;
        if (serve is null && !b.Creato) return;
        if (carta?.Obiettivo == serve && carta?.ObiettivoEntro?.Date == entro?.Date) return;

        if (!b.Creato) b.ObiettivoPrima ??= (carta!.Obiettivo, carta.ObiettivoEntro);
        b.Tentata = true;
        if (!await archivio.SalvaObiettivoAsync(salvadanaio, serve, entro))
            throw new InvalidOperationException("L'obiettivo non è stato salvato.");
    }

    // False vale sia «non c'è» sia «rifiutata»: si rilegge.
    private async Task<bool> Tolto(Guid spazioId, Task<bool> togli, Func<DatiProcedure, bool> cEAncora)
        => await togli || !cEAncora(await archivio.LeggiAsync(spazioId));

    // Toglie il salvadanaio della bozza, o rimette l'obiettivo a quello che c'era.
    private async Task<bool> AnnullaSalvadanaio(Guid spazioId, BozzaParte b)
    {
        if (b.Salvadanaio is not { } salvadanaio || (!b.Creato && b.ObiettivoPrima is null)) return true;

        var carte = (await archivio.LeggiAsync(spazioId)).Carte;
        var carta = carte.Carte.FirstOrDefault(c => c.Id == salvadanaio);
        if (!b.Creato)
        {
            var (cifra, entro) = b.ObiettivoPrima!.Value;
            if (carta is not null && !await archivio.SalvaObiettivoAsync(salvadanaio, cifra, entro)) return false;
            b.ObiettivoPrima = null;
            return true;
        }

        if (carta is not null)
        {
            // Resta se intanto ha preso altro.
            if (!ScrittoreIntervista.PuoTogliereConto(salvadanaio, new(carte, []))) return true;
            await archivio.TogliSalvadanaioAsync(carta);
        }

        // Se non c'è, è già tolto.
        (b.Salvadanaio, b.Creato) = (null, false);
        return true;
    }

    private Task<bool> Annulla(Func<Task<bool>> togli)
        => UnaPerVolta(async () =>
        {
            try
            {
                return await togli();
            }
            catch (Exception ex)
            {
                Diagnostica.ErroreGestito($"[Procedure] Annullamento non riuscito: {ex.Message}");
                return false;
            }
        });

    private async Task<T> UnaPerVolta<T>(Func<Task<T>> scrivi)
    {
        await _turno.WaitAsync();
        try
        {
            return await scrivi();
        }
        finally
        {
            _turno.Release();
        }
    }
}
