# Brief 7 — correzioni dopo la revisione: componenti, grafo, informativa, test

Valgono `brief-comune.md` e il brief 4. Pagina = `docs/direzione-visiva.html` (mai la riga 15). FILE: `Shared/ConfermaAzione.razor` e `.css`, `Shared/{ChipFiltro,NavigazioneSpese,Richiudibile,DettaglioSpesa,Cifra}.razor.css`,
`Layout/MainLayout.razor.css`, `Pages/Profile.razor` e `.css`, `Pages/Privacy.razor`, `wwwroot/js/grafo-spazio.js`, `Eton.Tests/AspettiTests.cs`. `app.css` lo cambia ADESSO il brief 6: leggilo per le classi e variabili nuove
(`.conferma`, `--durata-pannello`, `--raggio-pannello`, `--tasto-alto`, `--sopra-nav`, `--sopra-tasto`).

1. **Conferma**: in `ConfermaAzione.razor`, ramo armato, con `Perdita` o `Avvertenza` presenti: `<div class="conferma">` attorno a frase, `Avvertenza` e coppia di pulsanti; senza, la coppia resta sola come oggi. Ordine, testi, `role="alert"`, fuoco su «Annulla»: invariati.
   Controlla che nessun chiamante metta il componente dentro un `<p>` o uno `<span>`. `.conferma-perdita` e `.conferma-elimina` perdono fondo, raggio e padding (li ha il riquadro) e i loro doppioni; `Profile.razor.css` tiene solo ciò che serve ancora.
2. **Tocco**: chip, pillole, voci e ricerca del popover alti `--tocco` (`ChipFiltro`, `NavigazioneSpese`); `Richiudibile`: testa 68px, `small` a `--t-sm` (pagina 248-250). La barra delle pillole deve continuare a scorrere di lato a 390px senza allargare la pagina.
3. **Richiudibile**, `.rich-sezione` fuori da una scheda: fondo sfumato come `.velato` della pagina (`box-shadow: 0 0 10px 10px var(--sfondo)`), così il testo non tocca il bordo; dentro `.scheda` niente.
4. **DettaglioSpesa** (pagina 338-339): titolo 1.375rem, importo 2.75rem, `small` .6em, `dt` `--t-sm`; durata e raggio dalle variabili nuove; larghezza 480px se la disposizione regge, altrimenti dillo.
5. **Cifra**: `max(13px, var(--decimali))`. **MainLayout.razor.css:4**: usa `--sopra-tasto`/`--tasto-alto` al posto dei 56px scritti a mano.
6. **grafo-spazio.js**: il grigio dei nomi si legge da `--testo-tenue` con `leggiRgb` (ripiego: `--testo`, poi com'è oggi); l'opacità minima di nomi e voti passa da .62 a .85, quella delle persone da .82 a .9, così reggono 4,5:1 su Colori. Nient'altro nel disegno.
7. **Privacy.razor:33**: la frase nuova oggi fa credere che resti solo l'aspetto. Riscrivila: dopo «Si cancellano quando premi “Esci”.» → «Restano invece, finché non cancelli i dati del sito dal browser, l'aspetto scelto nel Profilo e il segno delle guide che hai già visto o
   chiuso.» Verifica le chiavi (`Shared/Tutorial.razor`, `Shared/InvitoPrimiPassi.razor`) e aggiungile al commento delle fonti; controlla anche `eton.profilo`: se «Esci» la cancella ed è un dato della persona, aggiungi nell'elenco cosa contiene, in parole normali.
8. **AspettiTests.cs**: il test sull'ordine pretende anche `name="color-scheme"` prima dello script. I colori a mano si trovano con una sola espressione:
   `#[0-9a-fA-F]{3,8}(?![\w-])(?=[^{}]*[;}])|\b(?:rgba?|hsla?)\(` (un hex è un valore se dopo viene `;` o `}` prima di `{`), senza catena annidata né riordino.

Niente build né test, niente git. Verifica: `mcp__synapse__diagnostics` sui `.razor`/`.cs`.
