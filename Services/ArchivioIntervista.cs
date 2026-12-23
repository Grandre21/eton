using Eton.Models;

namespace Eton.Services;

/// <summary><see cref="IArchivioIntervista"/> sopra i repository.</summary>
public sealed class ArchivioIntervista(CarteRepository carte, RecurringExpenseRepository ricorrenti, ExpenseRepository spese)
    : IArchivioIntervista
{
    public async Task<DatiIntervista> LeggiAsync(Guid spazioId)
    {
        var oggi = DateTime.Today;
        // Prima le spese, che materializzano: le regole si leggono dopo, con la versione fresca. Le previste non sono movimenti.
        var periodo = await spese.ElencaConPrevisteAsync(spazioId, new DateTime(oggi.Year, oggi.Month, 1), oggi.AddDays(40));
        return new(await carte.LeggiDatiAsync(spazioId), periodo.Righe.Where(e => !periodo.Previste.Contains(e.Id)).ToList());
    }

    public Task<Card> CreaContoAsync(Guid spazioId, Guid autore, string nome, decimal saldo, DateTime oggi)
        => carte.CreaAsync(spazioId, autore, nome, saldo, oggi);

    public Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid cartaId) => carte.ScegliPrincipaleAsync(spazioId, cartaId);

    public async Task<bool> RinominaContoAsync(Card letta, string nome)
        => (await carte.AggiornaAsync(letta.Id, letta.Version, nome, null, letta.SpiccioliVerso)).Esito == EsitoSalvataggio.Salvata;

    public Task CorreggiSaldoAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime oggi)
        => carte.AllineaAsync(spazioId, autore, cartaId, differenza, oggi, null);

    public async Task TogliContoAsync(Card letta)
    {
        if ((await carte.ArchiviaAsync(letta.Id, letta.Version, true)).Esito != EsitoSalvataggio.Salvata)
            throw new InvalidOperationException("La carta non è stata nascosta.");
        await carte.EliminaAsync(letta.Id);
    }

    public Task<RecurringExpense> CreaRegolaAsync(Guid spazioId, Guid autore, DatiRegola dati) => ricorrenti.CreaAsync(spazioId, autore, dati);

    public Task SegnaPrimaAsync(RecurringExpense regola, DateTime periodo, DateTime data) => spese.PrimaOccorrenzaAsync(regola, periodo, data);

    public async Task<bool> SalvaRegolaAsync(RecurringExpense letta, DatiRegola dati)
        => (await ricorrenti.SalvaAsync(letta.Id, letta.Version, dati)).Esito == EsitoSalvataggio.Salvata;

    public Task<bool> TogliRegolaAsync(Guid regolaId) => ricorrenti.EliminaConOccorrenzeAsync(regolaId);
}
