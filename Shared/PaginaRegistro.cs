using Microsoft.AspNetCore.Components;
using Eton.Models;
using Eton.Services;

namespace Eton.Shared;

/// <summary>
/// La macchina di caricamento comune ai registri dell'applicazione (note, collezioni, spese): un
/// primo caricamento all'apertura della pagina, una rilettura quando l'utente preme Riprova, e un
/// riallineamento quando lo spazio attivo cambia mentre la pagina è già a schermo — con le stesse
/// garanzie di non sovrapposizione fra letture in corsa in tutti e tre i casi.
/// <para>
/// Due punti di estensione, non di più: <see cref="ScartaCambioSpazio"/> serve a una pagina che
/// alza una guardia propria prima di chiamare Carica(), oltre a quella su un caricamento già in
/// volo; <see cref="PrimaDiRicaricare"/> serve a una pagina con uno stato proprio da azzerare solo
/// sulle ricariche innescate da un cambio di spazio, non su quelle che avvia da sé. Oggi li usano
/// SpeseTabella (tutti e due) e Spese (il secondo).
/// </para>
/// <para>
/// In più la rilettura in coda (<see cref="RileggiInCoda"/>), per le pagine che rileggono dati che
/// hanno già, su un'azione di chi le usa o su un esito del pannello «Segna una spesa»: la guardia
/// <see cref="rileggendo"/> è di questa classe, e sta anche nel cambio di spazio.
/// </para>
/// </summary>
public abstract class PaginaRegistro : ComponentBase, IDisposable
{
    [Inject] protected SpaceStateService Spazi { get; set; } = default!;

    // Il ponte del pannello «Segna una spesa». Le pagine derivate hanno già una proprietà `Pannello` dello stesso tipo:
    // il nome è diverso di proposito, per non nasconderla né farla scontrare con questa.
    [CascadingParameter] protected SegnaSpesa? PonteSpesa { get; set; }

    protected bool caricato;

    // Distingue "questo spazio non ha dati" da "i dati non sono riuscito a leggerli": l'elenco è
    // vuoto in entrambi i casi, ma dire "ancora nessun elemento qui" quando la lettura è fallita è
    // un'affermazione precisa su uno spazio di cui non sappiamo niente.
    protected bool datiNonLetti;

    protected string? errore;
    protected Guid spazioMostrato;

    // Vero mentre Carica() è in volo. La guardia sull'id non basta: AssicuraCaricatoAsync emette
    // Cambiato PRIMA di restituire il controllo, quindi alla prima visita della pagina l'evento
    // arriva mentre siamo ancora dentro Carica(), con spazioMostrato ancora vuoto — e il confronto
    // fra un id vero e uno vuoto lascia passare tutto. Il risultato sarebbe una seconda lettura
    // identica alla prima, in parallelo. Scartare l'evento non perde niente: il caricamento in
    // corso lo spazio aggiornato lo legge comunque.
    private bool inCaricamento;

    // Vero mentre una rilettura chiesta dalla pagina (Riprova, scelta del mese, salvataggio dal
    // pannello) è in volo: a differenza di 'caricato', che è falso solo quando non c'è ancora niente
    // da mostrare, qui la pagina ha già i suoi dati e li tiene a schermo mentre li rilegge.
    // Convenzione: chi aggiunge un percorso che fa un await prima di Carica() alza rileggendo prima di quell'await.
    protected bool rileggendo;

    // Una rilettura chiesta con un'altra in volo (o a pagina in caricamento) ne chiede una dopo: v.
    // RileggiInCoda.
    private bool rileggiAncora;

    /// <summary>
    /// Il nome plurale della cosa che la pagina elenca, come compare nei messaggi
    /// d'errore: "le note", "le collezioni", "le spese". Con l'articolo: il valore finisce
    /// interpolato dentro una frase ("non ho potuto leggerne {NomePlurale}"), non scritto
    /// da solo come un'etichetta.
    /// </summary>
    protected abstract string NomePlurale { get; }

    /// <summary>
    /// L'unica parte che cambia fra una pagina e l'altra: azzera i propri campi dati
    /// e li rilegge per lo spazio passato. Se la lettura dei dati principali fallisce,
    /// l'implementazione chiama SegnalaNonLetti(ex) e ritorna.
    /// <para>
    /// Azzerati PRIMA di leggere, come in Home.CaricaDettagli. L'intestazione stampa già
    /// @Spazi.Attivo.Name, cioè il nome NUOVO: lasciare a schermo i dati del vecchio spazio li
    /// farebbe passare per dati di questo, e non c'è niente che smentisca.
    /// </para>
    /// </summary>
    protected abstract Task Leggi(Space attivo);

    /// <summary>
    /// Punto di estensione per una guardia AGGIUNTIVA in SuCambioSpazio, oltre a
    /// inCaricamento e a <see cref="rileggendo"/>. Oggi la usa solo SpeseTabella.
    /// </summary>
    protected virtual bool ScartaCambioSpazio() => false;

    /// <summary>
    /// Punto di estensione eseguito subito prima di una ricarica innescata dal cambio
    /// di spazio. Oggi la usano Spese e SpeseTabella.
    /// </summary>
    protected virtual void PrimaDiRicaricare() { }

    protected override async Task OnInitializedAsync()
    {
        Spazi.Cambiato += SuCambioSpazio;
        await Carica();
    }

    protected async Task Carica()
    {
        inCaricamento = true;
        try
        {
            // Ciclo e non chiamata singola: SuCambioSpazio SCARTA gli eventi che arrivano mentre
            // questo metodo è in volo, e scartarli senza rileggere dopo li perderebbe per sempre.
            // Resterebbero l'intestazione di uno spazio e i dati di un altro, senza che nulla lo
            // corregga finché l'utente non esce dalla pagina e rientra.
            while (true)
            {
                // Catturato PRIMA del giro, ed è il punto delicato di tutto il metodo. Il confronto
                // finale si fa contro questo, non soltanto contro spazioMostrato: se il caricamento
                // fallisce, spazioMostrato non viene aggiornato: guardare solo quello lascerebbe la
                // condizione vera per sempre, e la pagina rifarebbe all'infinito una lettura che
                // fallisce sempre allo stesso modo. Confrontare lo spazio attivo di adesso con
                // quello di partenza distingue "è cambiato davvero" da "non è cambiato niente e la
                // lettura è andata male".
                var partenza = Spazi.Attivo?.Id;

                await CaricaUnGiro();

                var adesso = Spazi.Attivo?.Id;
                if (adesso is null || adesso == partenza || adesso == spazioMostrato) break;
            }
        }
        finally
        {
            caricato = true;
            inCaricamento = false;
        }
    }

    protected virtual async Task Riprova()
    {
        caricato = false;
        await Carica();
    }

    // L'unico punto da cui una pagina rilegge per un'azione di chi la usa: Riprova, la scelta del mese
    // e il salvataggio dal pannello. rileggiAncora e non un secondo giro in parallelo: un esito che
    // arriva mentre una lettura è in volo trova la lettura partita prima che la spesa esistesse,
    // quindi ne serve una dopo; il flag la chiede senza farne partire due insieme.
    protected async Task RileggiInCoda()
    {
        // !caricato: il pannello vive nel layout e può salvare mentre la pagina sta ancora caricando
        // (Carica() iniziale o di un cambio di spazio, che non alzano rileggendo). Entrarci adesso
        // lancerebbe due letture in parallelo: si chiede il giro dopo, e OnAfterRenderAsync lo avvia.
        if (rileggendo || !caricato)
        {
            rileggiAncora = true;
            return;
        }
        rileggendo = true;
        try
        {
            do
            {
                rileggiAncora = false;
                await Carica();
            }
            while (rileggiAncora);
        }
        finally
        {
            rileggendo = false;
        }
    }

    // Il render prima dell'attesa: chi chiama da un punto senza un gestore di evento (un avviso del
    // pannello, il render dopo la lettura) non ha il ridisegno che il gestore fa al primo await, e
    // senza il registro non cederebbe il posto allo scheletro né le scelte del periodo si spegnerebbero.
    protected async Task RileggiERidisegna()
    {
        var rilettura = RileggiInCoda();
        StateHasChanged();
        await rilettura;
        StateHasChanged();
    }

    // Qui riparte anche la rilettura chiesta mentre la pagina caricava ancora (v. RileggiInCoda): il
    // pannello vive nel layout e può salvare prima che il primo Carica() sia finito, e la lettura
    // nuova deve partire dopo, quando la spesa esiste.
    //
    // A rilettura finita (dopo una spesa segnata) i pulsanti disabilitati mentre `rileggendo` era vero sono di nuovo accesi:
    // è il momento in cui il pannello può rendere il fuoco a chi l'ha aperto (v. SegnaSpesa.PaginaPronta).
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (rileggiAncora && caricato && !rileggendo) await RileggiERidisegna();
        else if (caricato && !rileggendo) PonteSpesa?.PaginaPronta();
    }

    /// <summary>
    /// Il messaggio di "i dati non si sono letti", scritto qui e non nelle pagine: lo chiamano i
    /// catch di Notes, Collections e Spese, quindi anche la riga di diagnosi vale per tutte e tre e
    /// nessuno di quei catch resta muto.
    /// <para>
    /// "Riprova" è letterale: questo ramo alza <see cref="datiNonLetti"/>, e tutte e tre le pagine
    /// mostrano un pulsante "Riprova" dentro quel ramo del markup.
    /// </para>
    /// <para>
    /// Il marcatore di console è [Registro] e non [Note]/[Spese]: una riga scritta qui esce da tre
    /// pagine diverse, e prendere il marcatore di una sola sarebbe falso sulle altre due. È il nome
    /// che il progetto dà già a questa cosa — la classe si chiama PaginaRegistro.
    /// </para>
    /// </summary>
    protected void SegnalaNonLetti(Exception ex)
    {
        Diagnostica.ErroreGestito($"[Registro] Lettura del registro non riuscita: {ex.Message}");
        errore = $"Lo spazio si è caricato, ma non è stato possibile leggerne {NomePlurale}: può essere la connessione, oppure il tuo accesso a questo spazio che è cambiato. Riprova.";
        datiNonLetti = true;
    }

    private async Task CaricaUnGiro()
    {
        errore = null;
        datiNonLetti = false;

        Space? attivo;
        try
        {
            attivo = await Spazi.AssicuraCaricatoAsync();
        }
        catch (Exception ex)
        {
            // Qui a mancare sono gli SPAZI, non i dati — e il markup reagisce diversamente:
            // senza spazio attivo l'errore si prende tutta la pagina, col pulsante Riprova,
            // invece di essere una riga sopra un elenco che comunque esiste.
            //
            // "Riprova fra un momento" e non "Riprova": qui il pulsante NON è garantito. Il ramo col
            // pulsante è quello di <ErroreRiprova>, che le tre pagine derivate scelgono solo quando
            // Spazi.Attivo è nullo — e non lo è sempre. SpaceStateService è un singleton il cui
            // stato sopravvive alla navigazione: quando la lettura fallisce rimette _caricato a
            // false ma tiene l'elenco e lo spazio attivo precedenti, di proposito, quindi
            // AssicuraCaricatoAsync può lanciare con Attivo ancora valorizzato. Lì a schermo resta
            // il <div class="errore"> nudo, e una frase che dice "Riprova" nominerebbe un pulsante
            // che non c'è. La formula senza pulsante è quella che il progetto usa ovunque.
            Diagnostica.ErroreGestito($"[Registro] Elenco degli spazi non caricato: {ex.Message}");
            errore = "Non è stato possibile caricare i tuoi spazi: può essere la connessione, oppure la sessione che è scaduta. Riprova fra un momento, e se non basta esci e rientra.";
            return;
        }

        if (attivo is null) return;

        spazioMostrato = attivo.Id;

        await Leggi(attivo);
    }

    // Lo spazio attivo si cambia dalla Home, che resta montata sotto questa pagina solo in senso
    // logico: se cambia mentre siamo qui, i dati a schermo sono di un altro spazio.
    private void SuCambioSpazio() => _ = InvokeAsync(async () =>
    {
        if (inCaricamento)
        {
            // BH2-3: il giro in volo rilegge da sé lo spazio nuovo (v. il ciclo di Carica), ma fino ad allora a schermo
            // resterebbero i dati del vecchio spazio sotto il nome del nuovo: si mostra il caricamento. Il ramo vale
            // solo qui perché è il Carica in volo a rileggere lo spazio nuovo (v. il ciclo di Carica) e a rimettere
            // caricato = true nel suo finally.
            if (caricato && Spazi.Attivo is { } nuovo && nuovo.Id != spazioMostrato)
            {
                PrimaDiRicaricare();
                caricato = false;
                StateHasChanged();
            }
            return;
        }
        if (rileggendo || ScartaCambioSpazio()) return;
        if (Spazi.Attivo?.Id == spazioMostrato) return;

        PrimaDiRicaricare();
        caricato = false;
        StateHasChanged();
        try
        {
            await Carica();
        }
        catch (Exception ex)
        {
            // Carica() cattura già le proprie eccezioni, quindi qui si arriva solo per qualcosa che
            // sfugge a quel try. Senza questo blocco l'eccezione morirebbe dentro un Task che
            // nessuno osserva — il '_ =' rende esplicito che non lo osserva nessuno — e la pagina
            // resterebbe su "Caricamento…" per sempre, senza niente a schermo che lo spieghi.
            //
            // L'azione è ricaricare, e nient'altro: "scegli di nuovo lo spazio" sarebbe stato un
            // consiglio inefficace. SpaceStateService.Imposta esce subito quando lo spazio scelto è
            // già quello attivo, senza emettere Cambiato, e anche passando da un terzo spazio la
            // guardia su spazioMostrato qui sopra scarterebbe l'evento, perché CaricaUnGiro l'ha
            // già aggiornato al nuovo spazio prima di fallire.
            //
            // Il costo è dichiarato: su Spese il modulo "segna una spesa" è sempre a schermo e può
            // contenere un importo e una descrizione appena digitati, che la ricarica butta via.
            // Si accetta perché l'alternativa non funziona, e un'azione che non produce niente è
            // peggio di una che costa qualcosa. Su Notes e Collections non c'è nulla da perdere.
            Diagnostica.ErroreGestito($"[Registro] Aggiornamento dopo il cambio di spazio non riuscito: {ex.Message}");
            errore = $"Non è stato possibile aggiornare {NomePlurale} dopo il cambio di spazio: può essere la connessione, oppure il tuo accesso al nuovo spazio che è cambiato. Ricarica la pagina.";
            caricato = true;
        }
        StateHasChanged();
    });

    public virtual void Dispose() => Spazi.Cambiato -= SuCambioSpazio;
}
