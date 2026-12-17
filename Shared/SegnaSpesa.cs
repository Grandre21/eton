using Eton.Models;
using Eton.Services;
using Microsoft.AspNetCore.Components;

namespace Eton.Shared;

/// <summary>
/// Il ponte fra chi apre il pannello (tasto «+» del layout, testata di Home e Spese) e il pannello
/// stesso, che vive una volta sola in MainLayout e passa alle pagine come CascadingValue.
/// </summary>
public sealed class SegnaSpesa
{
    public bool Aperto { get; private set; }

    /// <summary>La preselezione arrivando da un budget; null altrimenti.</summary>
    public string? Categoria { get; private set; }

    /// <summary>Il fondo da preselezionare in «Pagata da», arrivando da una scheda di fondo; null altrimenti.</summary>
    public Guid? Fondo { get; private set; }

    /// <summary>Dove torna il fuoco alla chiusura; null se chi apre non ha un elemento da ritrovare.</summary>
    public ElementReference? Invocante { get; private set; }

    /// <summary>Ascoltato da MainLayout (per l'inerte e il tasto) e dal pannello.</summary>
    public event Action? Cambiato;

    /// <summary>Ascoltato da Home e Spese, che alla notizia rileggono ciò che mostrano.</summary>
    public event Action<EsitoSegna>? Segnata;

    public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null)
    {
        if (Aperto) return;
        Invocante = invocante;
        Categoria = categoria;
        Fondo = fondo;
        Aperto = true;
        Cambiato?.Invoke();
    }

    public void Chiudi()
    {
        if (!Aperto) return;
        Aperto = false;
        Cambiato?.Invoke();
    }

    public void Annuncia(EsitoSegna esito) => Segnata?.Invoke(esito);
}

/// <summary>Come si segna ciò che si è inserito: una volta sola, come ricorrente, o a rate.</summary>
public enum FormaSpesa { UnaVolta, Ricorrente, ARate }

/// <summary>
/// Cosa è nato dal salvataggio. Il testo è lo stesso dell'avviso a scomparsa e di quello della pagina.
/// </summary>
public sealed record EsitoSegna(Guid SpazioId, Expense? Creata, string Tipo, string Titolo, string Dettaglio)
{
    /// <summary>È nata una regola fra le ricorrenti (piano o ricorrente), non una spesa: Creata è null.</summary>
    public bool Regola => Creata is null;

    public static EsitoSegna Singola(Guid spazioId, Expense creata)
        => new(spazioId, creata, creata.Kind, "Segnata", $"{creata.Description} · {Denaro.Testo(creata.Amount)} €");

    public static EsitoSegna Piano(Guid spazioId, decimal totale, int rate)
        => new(spazioId, null, TipoMovimento.Spesa, "Piano a rate creato", $"{rate} rate da {Denaro.Testo(CalcoliRicorrenti.ImportoRata(totale, rate))} €");

    public static EsitoSegna Ricorrente(Guid spazioId, string tipo, DatiRegola dati)
        => new(spazioId, null, tipo, "Ricorrente creata", $"{dati.Descrizione.Trim()}, {CalcoliRicorrenti.Cadenza(dati.OgniMesi, dati.Giorno, dati.Inizio)}");
}
