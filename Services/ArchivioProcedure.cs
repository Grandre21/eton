using Eton.Models;

namespace Eton.Services;

/// <summary><see cref="IArchivioProcedure"/> sopra i repository.</summary>
public sealed class ArchivioProcedure(CarteRepository carte, BudgetRepository limiti, ExpenseCategoryRepository categorie,
    PassaggiRepository passaggi, ExpenseRepository spese) : IArchivioProcedure
{
    public async Task<DatiProcedure> LeggiAsync(Guid spazioId)
    {
        var primo = CalcoliBudget.PrimoDelMese(DateTime.Today);
        // Prima le spese, che materializzano: le regole si leggono dopo, con la versione fresca. Le previste contano, come in Home:
        // così «ne restano» coincide.
        var periodo = await spese.ElencaConPrevisteAsync(spazioId, primo, primo.AddMonths(1).AddDays(-1));
        return new(await carte.LeggiDatiAsync(spazioId), await limiti.ElencaAsync(spazioId), await categorie.NomiAsync(spazioId),
            periodo.Righe);
    }

    public Task CreaCategoriaAsync(Guid spazioId, Guid autore, string nome) => categorie.CreaAsync(spazioId, autore, nome);

    public Task CreaLimiteAsync(Guid spazioId, Guid autore, string categoria, decimal importo, DateTime inizio, Guid id)
        => limiti.CreaAsync(spazioId, autore, categoria, importo, "", inizio, null, null, id);

    public Task<bool> TogliLimiteAsync(Guid limiteId) => limiti.EliminaAsync(limiteId);

    public Task CreaSalvadanaioAsync(Guid spazioId, Guid autore, string nome, DateTime oggi, Guid madre, Guid id)
        => carte.CreaAsync(spazioId, autore, nome, 0, oggi, tipo: TipoCarta.Risparmio, madre: madre, id: id);

    public Task<bool> SalvaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro)
        => carte.AggiornaObiettivoAsync(cartaId, obiettivo, entro);

    public Task TrasferisciAsync(Guid spazioId, Guid autore, Guid? da, Guid a, decimal importo, DateTime data, Guid id)
        => carte.TrasferisciAsync(spazioId, autore, da, a, importo, data, ScrittoreProcedure.Nota, id);

    public Task<bool> AnnullaTrasferimentoAsync(Guid id) => carte.AnnullaTrasferimentoAsync(id);

    public Task CreaPassaggioAsync(Guid spazioId, Guid autore, Guid da, Guid a, DatiPassaggio dati, Guid id)
        => passaggi.CreaAsync(spazioId, autore, da, a, dati, id);

    public Task<bool> TogliPassaggioAsync(Guid id) => passaggi.EliminaAsync(id);

    public Task TogliSalvadanaioAsync(Card letta) => carte.TogliAsync(letta);
}
