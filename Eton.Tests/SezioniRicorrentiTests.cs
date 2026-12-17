using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class SezioniRicorrentiTests
{
    private static readonly DateTime Oggi = new(2026, 10, 20);

    private static RecurringExpense Regola(decimal importo = 10, int mesi = 1, string descrizione = "Regola",
        DateTime? fine = null, string tipo = TipoMovimento.Spesa, bool fondo = false, int? rate = null) => new()
    {
        Id = Guid.NewGuid(), Amount = importo, Description = descrizione, Kind = tipo, IsFund = fondo,
        Installments = rate, PlanTotal = rate is null ? null : importo * rate,
        EveryMonths = mesi, DayOfMonth = 1, StartsOn = new DateTime(2026, 1, 1), EndsOn = fine
    };

    [Fact]
    public void Un_entrata_va_in_Entrate_anche_se_e_un_fondo()
    {
        Assert.Equal(SezioneRicorrenti.Entrate, SezioniRicorrenti.Sezione(Regola(tipo: TipoMovimento.Entrata, fondo: true), Oggi));
    }

    [Fact]
    public void Un_piano_a_rate_va_in_Rate()
    {
        var piano = Regola(rate: 24);
        Assert.Equal(SezioneRicorrenti.Rate, SezioniRicorrenti.Sezione(piano, Oggi));
    }

    [Fact]
    public void Un_fondo_va_in_Fondi()
    {
        Assert.Equal(SezioneRicorrenti.Fondi, SezioniRicorrenti.Sezione(Regola(fondo: true), Oggi));
    }

    [Fact]
    public void Una_mensile_normale_va_in_UsciteFisse()
    {
        Assert.Equal(SezioneRicorrenti.UsciteFisse, SezioniRicorrenti.Sezione(Regola(), Oggi));
    }

    [Fact]
    public void Una_terminata_va_in_Terminate_con_totale_nullo()
    {
        var terminata = Regola(fine: Oggi.AddMonths(-1), fondo: true);
        Assert.Equal(SezioneRicorrenti.Terminate, SezioniRicorrenti.Sezione(terminata, Oggi));
        var sezione = Assert.Single(SezioniRicorrenti.Raggruppa([terminata], Oggi));
        Assert.Null(sezione.TotaleMensile);
    }

    [Fact]
    public void Le_sezioni_escono_nell_ordine_dell_enum_e_le_vuote_mancano()
    {
        var sezioni = SezioniRicorrenti.Raggruppa([
            Regola(fine: Oggi.AddMonths(-1)), Regola(tipo: TipoMovimento.Entrata), Regola(),
            Regola(fondo: true), Regola(rate: 24)], Oggi);
        Assert.Equal([SezioneRicorrenti.Fondi, SezioneRicorrenti.UsciteFisse, SezioneRicorrenti.Entrate,
            SezioneRicorrenti.Rate, SezioneRicorrenti.Terminate], sezioni.Select(s => s.Sezione));
        Assert.Equal([SezioneRicorrenti.UsciteFisse], SezioniRicorrenti.Raggruppa([Regola()], Oggi).Select(s => s.Sezione));
        Assert.Empty(SezioniRicorrenti.Raggruppa([], Oggi));
    }

    [Fact]
    public void Il_totale_e_la_quota_mensile_e_le_regole_sono_ordinate_per_descrizione()
    {
        var sezione = Assert.Single(SezioniRicorrenti.Raggruppa([
            Regola(importo: 120, mesi: 12, descrizione: "Zeta"), Regola(importo: 30, mesi: 3, descrizione: "alfa")], Oggi));
        Assert.Equal(20m, sezione.TotaleMensile);
        Assert.Equal(["alfa", "Zeta"], sezione.Regole.Select(r => r.Description));
        var annuale = Assert.Single(SezioniRicorrenti.Raggruppa([Regola(importo: 120, mesi: 12)], Oggi));
        Assert.Equal(10m, annuale.TotaleMensile);
    }
}
