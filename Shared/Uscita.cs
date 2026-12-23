using Eton.Models;
using Eton.Services;

namespace Eton.Shared;

/// <summary>Una riga di ciò che deve uscire, in Home e in «Come ci arrivo».</summary>
internal sealed record Uscita(DateTime Data, string Nome, decimal Importo, string Sotto, string Sigla, string Href)
{
    // Una spesa con una regola porta alla regola; una scritta senza regola, alla spesa. «Non ancora segnata» solo se non è scritta.
    public static Uscita Di(Expense e, DateTime oggi, bool nonContata = false)
    {
        var daSegnare = e.CreatedAt == default;
        var sotto = daSegnare && e.SpentOn.Date < oggi ? $"Doveva uscire {Testi.IlGiorno(e.SpentOn)}, non ancora segnata"
            : daSegnare && e.SpentOn.Date == oggi ? "Esce oggi, non ancora segnata"
            : Testi.Maiuscola(Testi.IlGiorno(e.SpentOn));
        if (nonContata) sotto += ", senza carta: non è nel conto";
        return new(e.SpentOn.Date, e.Description, e.Amount, sotto, CategorieSpesa.Iniziale(e.Category),
            e.RecurringId is { } regola ? $"expenses/recurring/{regola}" : $"expenses/{e.Id}");
    }

    public static Uscita Di(PassaggioDovuto p, IReadOnlyList<Card> carte)
    {
        var nome = carte.FirstOrDefault(c => c.Id == p.Regola.ToCardId)?.Name ?? "";
        return new(p.Data.Date, $"Da mettere in {nome}", p.Importo, Testi.Maiuscola(Testi.IlGiorno(p.Data)),
            CategorieSpesa.Iniziale(nome), "expenses/budgets");
    }
}
