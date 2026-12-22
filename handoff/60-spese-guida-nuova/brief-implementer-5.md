# Brief 5 — Pannelli, tastiera, foglio comune
Leggi prima `brief-comune.md` in questa cartella.
FILE: `Shared/PannelloSpesa.razor`, `PannelloCarta`, `PannelloTrasferimento`, `PannelloAllineamento`, `PannelloAllineaTutto`, `PannelloValore`, `PannelloPassaggio` (`.razor` e `.razor.css`), `Shared/BancaComprende.razor`, `Pages/SpesaEdit.razor`,
`wwwroot/js/pannelli.js`, `wwwroot/css/app.css` (solo tu), `Eton.Tests/PannelliTests.cs`. NON `PannelloPrimiPassi`.
PAGINA: CSS 147-389; Segna una spesa 2006-2178; Sposta soldi 2294-2321; Allinea 2343-2405; Valore 2405-2417; Carta 2440-2482; Spostamento automatico 2519-2548; Arrotonda 2549-2556; tastiera 1605-1750.
`Eton.Tests/PannelliTests.cs` esige in ogni `Shared/Pannello*.razor` la stringa `<div class="pannello-corpo"><fieldset disabled="@occupato">`.

1. **Pannelli**: aspetto e testi della pagina: da 900px largo 480 con 28px ai lati; testa attaccata in alto con la X; piede attaccato in basso con il pulsante largo 54px; importo in un riquadro `.quanto` (raggio 20, cifra 2.5rem su 64px); campi 52px.
   Gli stili comuni stanno in `app.css` (blocco dei pannelli, circa r. 2532-2626, e con-tastiera 2874-2898); il file può spostarli ma non duplicarli. `.razor.css` di `PannelloAllineamento` ripete `.allineamento` globale: togli il doppione.
   Testi: «Segna una spesa» («Una volta / Ogni mese / A rate», categorie a tessere: le prime 6 più «Altre», «Aggiungi dettagli facoltativo», «Segna 12,50 €»); «Sposta soldi» («Qui lo segni soltanto: in banca li sposti tu. Non conta come spesa.»,
   «Prendili da», «Mettili in»); controllo del saldo («Quanto c'è adesso su X?», «In Eton risultano … €», «Sono un conto a parte / Sono dentro questa cifra» in `BancaComprende`, «Torna: è giusto così», «Carta 1 di 3», «Salta questa carta»);
   valore («Quanto vale adesso X?», «Ne hai messi dentro …: ci guadagni/perdi Y €»); carta («Nuova carta o salvadanaio», «Nascondi / Rimetti in uso», «È la principale», «È una tessera che si ricarica»); spostamento automatico; arrotonda.
   Ogni campo, controllo, avviso, conferma di oggi resta. Trappole di `PannelloSpesa`: niente autofocus; `sceltaPagataCon` null = non toccato e "" = Nessuna scelta a mano; `nuovaData` è `DateTime?`; `aria-pressed` è una stringa;
   toccare una categoria la sceglie soltanto, non salva.
2. **PannelloValore e AllineaTutto** mostrano il valore corrente con `Voce.ValoreOggi` (proprietà nuova `decimal?` su `VoceCarta`, la aggiunge ora il brief 3: `diagnostics` può segnalarla mancante finché non c'è); «al <data>» solo accanto al valore segnato.
3. **Tastiera** (`body.con-tastiera`, `--tastiera`, `--alto-visibile`, contratti della 59): ogni campo e il pulsante di salvataggio restano raggiungibili: piede compatto (`margin-top --s3; padding 6px 20px`), `.quanto` 54px/1.75rem.
4. **`pannelli.js`, difetto**: a 1280x800, tornando col puntatore nel campo dell'importo di «Allinea», la riga «Differenza» finisce 13px sotto il bordo. `mostraEsito(campo)` gira su `input` e su `focusin` solo se `!premuto`: deve girare anche dopo il rilascio
   del puntatore, e deve contare l'altezza del piede attaccato in basso. Non portare mai il campo attivo fuori vista e non basarti su `document.activeElement` per i radio (Safari).
5. **`app.css`**, modifiche piccole e raggruppate:
   a. il tasto fisso nella pagina del modulo «ogni mese» (regola `@media (max-width: 899.98px) { html:has(.pagina-entra > .campi-ricorrente) .tasto-segna …`): nascosto a OGNI larghezza (a 900px copre «Dal»), battendo `.tasto-segna.anche-largo` di
      `Layout/MainLayout.razor.css` (isolato: guarda la specificità; il Layout non si tocca).
   b. da 900px, dove la testata ha già «Segna una spesa» (`html:has(.testata .segna-largo)`), il tasto fisso largo non si mostra: sarebbe doppio.
   c. residuo della 59: `.rich-sezione` (la testa di sezione di `Shared/Richiudibile.razor`, guarda dove sta il testo sullo sfondo) nel selettore comune `.testata, .barra-elenco, .vuoto` (circa r. 713), se il testo sta davvero sullo sfondo e non in una scheda.
   d. `.allineamento` e ogni riga dell'area spese sotto i 48px: 48. Centesimi sotto i 13px: 13.
   Gli alias vecchi in `:root` NON si tolgono. Le classi usate dalle altre pagine (note, collezioni, spazi, profilo) non cambiano resa.
6. **SpesaEdit.razor**: testi e campi come il pannello, «limite» per «budget», «Salvo…», ritorno a `expenses`; niente si perde.
7. Un tocco durante «Salva»: nei pannelli il `fieldset disabled` è voluto; verifica che in ogni pannello e in SpesaEdit, mentre si salva, il pulsante dica «Salvo…» e un tocco non chiuda il pannello perdendo la scritta. Se trovi un percorso in cui il tocco
   si perde in silenzio, correggilo e dillo.
TEST: aggiorna `PannelliTests` solo se fissa un testo cambiato. Budget: nessun file nuovo, nessun tipo nuovo.
