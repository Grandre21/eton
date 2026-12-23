namespace Eton.Services;

/// <summary>Le categorie da mostrare subito e quelle dietro «Altre categorie».</summary>
public sealed record CategorieInVista(IReadOnlyList<string> Testa, IReadOnlyList<string> Altre)
{
    /// <summary>Quelle da disegnare: con <paramref name="tutte"/> l'elenco intero; senza, la testa più la scelta se sta fra le altre,
    /// così una categoria scelta non sparisce dalla vista.</summary>
    public IReadOnlyList<string> Mostrate(string scelta, bool tutte)
    {
        if (tutte) return [.. Testa, .. Altre];
        return Altre.Contains(scelta, StringComparer.Ordinal) ? [.. Testa, scelta] : Testa;
    }
}

/// <summary>Le scorciatoie per segnare una spesa con meno tocchi: la descrizione che si può non scrivere e le categorie più usate in testa.</summary>
public static class SegnaVeloce
{
    /// <summary>Sotto questo numero di spese (di categorie dell'elenco) l'abitudine non dice abbastanza e l'ordine resta quello di sempre.</summary>
    public const int SpeseMinime = 10;

    /// <summary>Quante categorie stanno in testa; un elenco che ne ha una più di queste non si divide.</summary>
    public const int MassimoInTesta = 5;

    /// <summary>La descrizione scritta, senza spazi ai bordi, o la categoria se non c'è niente di scritto.</summary>
    public static string Descrizione(string? scritta, string categoria)
        => string.IsNullOrWhiteSpace(scritta) ? categoria : scritta.Trim();

    /// <summary>La data con cui riparte il pannello: con un importo scritto resta com'è; dopo una voce appena segnata resta una
    /// passata (chi segna più scontrini di seguito); una bozza abbandonata senza importo riparte da oggi.</summary>
    public static DateTime? DataAllApertura(DateTime? ricordata, DateTime oggi, bool conImporto, bool appenaSegnata)
        => conImporto || (appenaSegnata && ricordata <= oggi) ? ricordata : oggi;

    /// <summary>Divide <paramref name="elenco"/> in testa e altre. <paramref name="usate"/> ha una voce per spesa; le categorie
    /// che non stanno nell'elenco non contano. A parità di spese vale l'ordine dell'elenco (<c>OrderByDescending</c> è stabile).</summary>
    public static CategorieInVista Categorie(IReadOnlyList<string> elenco, IReadOnlyList<string> usate)
    {
        if (elenco.Count <= MassimoInTesta + 1 || usate.Count(u => elenco.Contains(u)) < SpeseMinime) return new CategorieInVista(elenco, []);

        var testa = elenco.OrderByDescending(c => usate.Count(u => u == c)).Take(MassimoInTesta).ToList();
        return new CategorieInVista(testa, [.. elenco.Where(c => !testa.Contains(c, StringComparer.Ordinal))]);
    }
}
