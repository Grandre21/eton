using System.Reflection;
using Eton.Models;
using Supabase.Postgrest.Attributes;

namespace Eton.Tests;

public class CarteSchemaTests
{
    // Le carte tengono solo il nome: niente numero, IBAN, scadenza o codici.
    private static readonly string[] Vietate = ["number", "iban", "expir", "cvv", "numero", "scadenza"];

    private static IEnumerable<string> Colonne(Type modello)
        => modello.GetProperties().Select(p => p.GetCustomAttribute<ColumnAttribute>()?.ColumnName).OfType<string>();

    private static bool Sospetta(string colonna)
    {
        var minuscola = colonna.ToLowerInvariant();
        return Vietate.Any(minuscola.Contains) || minuscola.Split('_').Any(segmento => segmento.StartsWith("pan"));
    }

    [Theory]
    [InlineData(typeof(Card))]
    [InlineData(typeof(CardTransfer))]
    public void I_modelli_delle_carte_non_hanno_colonne_per_dati_di_pagamento(Type modello)
    {
        var colonne = Colonne(modello).ToList();

        Assert.NotEmpty(colonne);
        Assert.Empty(colonne.Where(Sospetta));
    }

    [Fact]
    public void Le_spese_hanno_card_id_nullable()
    {
        var proprieta = typeof(Expense).GetProperties()
            .Single(p => p.GetCustomAttribute<ColumnAttribute>()?.ColumnName == "card_id");

        Assert.Equal(typeof(Guid?), proprieta.PropertyType);
    }
}
