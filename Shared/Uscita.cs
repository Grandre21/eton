using Eton.Models;
using Eton.Services;
using Logica = Eton.Services.Intervista;

namespace Eton.Shared;

/// <summary>Una riga di ciò che deve uscire, in Home e in «Come ci arrivo».</summary>
internal sealed record Uscita(DateTime Data, string Nome, decimal Importo, string Sotto, string Sigla, string Href, string Icona)
{
    // Una spesa con una regola porta alla regola; una scritta senza regola, alla spesa. «Non ancora segnata» solo se non è scritta.
    public static Uscita Di(Expense e, DateTime oggi, bool nonContata = false)
    {
        var daSegnare = e.CreatedAt == default;
        var sotto = daSegnare && e.SpentOn.Date < oggi ? $"Doveva uscire {Testi.IlGiorno(e.SpentOn)}, non ancora segnata"
            : daSegnare && e.SpentOn.Date == oggi ? "Esce oggi, non ancora segnata"
            : Testi.Maiuscola(Testi.IlGiorno(e.SpentOn));
        if (nonContata) sotto += ", senza carta: non è nel conto";
        // L'icona della voce di ogni mese, riconosciuta dal nome; se no, quel poco che dice la categoria.
        var icona = Logica.IconaDellaVoce(e.Description)
            ?? e.Category switch { "Casa" => "casa", "Bollette" => "bolletta", _ => "altro" };
        return new(e.SpentOn.Date, e.Description, e.Amount, sotto, CategorieSpesa.Iniziale(e.Category),
            e.RecurringId is { } regola ? $"expenses/recurring/{regola}" : $"expenses/{e.Id}", icona);
    }

    public static Uscita Di(PassaggioDovuto p, IReadOnlyList<Card> carte)
    {
        var carta = carte.FirstOrDefault(c => c.Id == p.Regola.ToCardId);
        var nome = carta?.Name ?? "";
        // Uno spostamento porta l'icona del tipo di carta in cui entra.
        var icona = carta?.Kind switch
        {
            TipoCarta.Risparmio => "salvadanaio",
            TipoCarta.Investimento => "investimento",
            _ => "spese"
        };
        return new(p.Data.Date, $"Da mettere in {nome}", p.Importo, Testi.Maiuscola(Testi.IlGiorno(p.Data)),
            CategorieSpesa.Iniziale(nome), "expenses/budgets", icona);
    }
}
