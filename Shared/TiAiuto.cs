using Eton.Services;
using Microsoft.AspNetCore.Components;

namespace Eton.Shared;

/// <summary>
/// Il ponte fra chi chiede «Ti aiuto io» e il foglio, che vive una volta sola in MainLayout e passa alle pagine come
/// CascadingValue, sul modello di <see cref="SegnaSpesa"/>.
/// </summary>
public sealed class TiAiuto
{
    private readonly Dictionary<(string Utente, Guid Spazio), BozzeProcedura> bozze = [];

    // La cifra e la carta di «Sposta soldi»: chi apre non dice di chi è la bozza, le riceve la prima che viene chiesta.
    private string? importoDaRiportare;
    private Guid? daDaRiportare;
    private PassoIntervista? richiesto;

    public bool Aperto { get; private set; }

    /// <summary>Dove torna il fuoco alla chiusura; null se chi apre non ha un elemento da ritrovare.</summary>
    public ElementReference? Invocante { get; private set; }

    /// <summary>Null = l'elenco delle voci.</summary>
    public Procedura? Quale { get; private set; }

    public event Action? Cambiato;

    /// <summary>La ascolta chi ospita l'intervista (la Home), che consuma la richiesta con <see cref="PrendiRichiesta"/>.</summary>
    public event Action<PassoIntervista?>? ChiediIntervista;

    /// <summary>L'intervista è stata chiesta e nessuno l'ha ancora presa.</summary>
    internal bool InSospeso { get; private set; }

    public void Apri(ElementReference? invocante, Procedura? quale = null, string? importo = null, Guid? da = null)
    {
        if (Aperto) return;
        (Invocante, Quale, Aperto) = (invocante, quale, true);
        (importoDaRiportare, daDaRiportare) = (importo, da);
        Cambiato?.Invoke();
    }

    /// <summary>Dall'elenco alla procedura.</summary>
    public void Scegli(Procedura quale)
    {
        if (!Aperto) return;
        Quale = quale;
        Cambiato?.Invoke();
    }

    public void Chiudi()
    {
        if (!Aperto) return;
        Aperto = false;
        Cambiato?.Invoke();
    }

    public BozzeProcedura Bozze(string utente, Guid spazio)
    {
        if (!bozze.TryGetValue((utente, spazio), out var sue)) bozze[(utente, spazio)] = sue = new();
        // Di una bozza già iniziata cambiano solo questi due campi; su una scritta a metà, con la cifra di prima, nessuno.
        if (sue.Parte is not { Tentata: true, Finita: false })
        {
            if (!string.IsNullOrWhiteSpace(importoDaRiportare)) sue.Parte.Importo = importoDaRiportare;
            if (daDaRiportare is { } carta) sue.Parte.Da = carta;
        }

        (importoDaRiportare, daDaRiportare) = (null, null);
        return sue;
    }

    public void ApriIntervista(PassoIntervista? passo)
    {
        Chiudi();
        (richiesto, InSospeso) = (passo, true);
        ChiediIntervista?.Invoke(passo);
    }

    public PassoIntervista? PrendiRichiesta(out bool ce)
    {
        var passo = richiesto;
        ce = InSospeso;
        (richiesto, InSospeso) = (null, false);
        return passo;
    }
}
