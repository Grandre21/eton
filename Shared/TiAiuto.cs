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

    // La cifra e la provenienza di «Sposta soldi»: chi apre non dice di chi è la bozza, le riceve la prima che viene chiesta.
    private (string? Importo, Guid? Da, bool DaFuori)? daRiportare;
    private PassoIntervista? richiesto;

    public bool Aperto { get; private set; }

    /// <summary>Dove torna il fuoco alla chiusura; null se chi apre non ha un elemento da ritrovare.</summary>
    public ElementReference? Invocante { get; private set; }

    /// <summary>Null = l'elenco delle voci.</summary>
    public Procedura? Quale { get; private set; }

    public event Action? Cambiato;

    /// <summary>La ascolta chi ospita l'intervista (la Home), che consuma la richiesta con <see cref="PrendiRichiesta"/>.</summary>
    public event Action? ChiediIntervista;

    /// <summary>L'intervista è stata chiesta e nessuno l'ha ancora presa.</summary>
    internal bool InSospeso { get; private set; }

    public void Apri(ElementReference? invocante, Procedura? quale = null, string? importo = null, Guid? da = null, bool daFuori = false)
    {
        if (Aperto) return;
        (Invocante, Quale, Aperto) = (invocante, quale, true);
        daRiportare = string.IsNullOrWhiteSpace(importo) && da is null && !daFuori ? null : (importo, da, daFuori);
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
        // Di una bozza già iniziata cambiano solo la cifra e la provenienza; su una scritta a metà aspettano che
        // GuidaProcedura abbia tolto ciò che era scritto con quelle di prima.
        if (daRiportare is { } nuovo)
        {
            // Ciò che il nuovo non dice resta quello ancora in attesa.
            if (sue.Riporto is { } attesa)
            {
                if (string.IsNullOrWhiteSpace(nuovo.Importo)) nuovo.Importo = attesa.Importo;
                if (nuovo.Da is null && !nuovo.DaFuori) (nuovo.Da, nuovo.DaFuori) = (attesa.Da, attesa.DaFuori);
            }

            sue.Riporto = nuovo;
            if (sue.Parte is not { Tentata: true, Finita: false }) sue.Riporta();
        }

        daRiportare = null;
        return sue;
    }

    public void ApriIntervista(PassoIntervista? passo)
    {
        Chiudi();
        (richiesto, InSospeso) = (passo, true);
        ChiediIntervista?.Invoke();
    }

    public PassoIntervista? PrendiRichiesta(out bool ce)
    {
        var passo = richiesto;
        ce = InSospeso;
        (richiesto, InSospeso) = (null, false);
        return passo;
    }
}
