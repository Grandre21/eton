# Brief 1 — caselle spuntabili: SOLI TEST

Giro di soli test: tocchi solo `Eton.Tests/`. Il codice di produzione lo scrive il brief 2, dopo che la sessione ha lanciato i test
e li ha visti fallire. **Non lanciare build né test** (mandato: li lancia solo la sessione). `diagnostics` darà errori sulle firme che
non esistono ancora: è atteso, elencali e basta.

FILE: `Eton.Tests/MarkdownRendererTests.cs`, `Eton.Tests/PagineEditorTests.cs`.
PROGETTO: nessuno (nomi dei test in italiano con `_`, commenti in italiano solo dove il perché non si vede).

## Firme che esisteranno (brief 2)

    // Services/MarkdownRenderer.cs
    public string InHtml(string? markdown, bool caselleAttive = false)
    public string? Spunta(string? markdown, int posizione, bool spuntata)
    // Pages/NoteEdit.razor, @code (privato)
    private Task<bool> SpuntaCasella(int posizione, bool spuntata)
    // Shared/MarkdownView.razor
    [Parameter] public bool CaselleAttive { get; set; }

`posizione` = indice nel testo Markdown del carattere `[` della casella. HTML atteso:
- attive: `<label class="casella"><input type="checkbox" data-casella="N" aria-label="NOME" /></label>`, con ` checked="checked"` se spuntata;
- spente (default): `<input type="checkbox" disabled="disabled" aria-label="NOME" />`, con ` checked="checked"` se spuntata, senza `data-casella`.
NOME = testo della riga dopo la casella, senza formattazione, con escape HTML; «Casella» se è vuoto.
Non legare le asserzioni all'ordine degli attributi: cerca i singoli attributi.

`Spunta` rende il testo con **un solo carattere** cambiato (`' '` ↔ `'x'`), oppure `null` se lì non c'è una casella vera o se è già nello
stato chiesto.

## Test

In `MarkdownRendererTests.cs`, sezione nuova «caselle»:
- `TEST NUOVO: Spuntare_cambia_solo_il_segno_di_quella_casella` — Theory: spunta e togli, `[X]` maiuscola → `[ ]`, testo con CRLF.
- `TEST NUOVO: Con_due_righe_uguali_cambia_solo_quella_toccata`
- `TEST NUOVO: Una_casella_in_un_blocco_di_codice_non_si_spunta` — recinto ``` e blocco rientrato di 4 spazi: `Spunta` alla posizione della riga
  di codice → null; e la casella vera scritta uguale dopo il recinto si spunta senza toccare quella di codice.
- `TEST NUOVO: Ogni_casella_di_una_nota_mista_si_spunta_al_suo_posto` — il test forte: una nota con titolo, elenco annidato (anche rientrato con tab),
  elenco numerato, citazione con caselle, blocco di codice, grassetto e link prima e dentro le voci, emoji fuori dal BMP, righe vuote. Estrai dall'HTML
  attivo tutti i `data-casella="N"` con una Regex; il loro numero è quello atteso; per ognuno `testo[N] == '['`, e `Spunta` rende un testo della
  stessa lunghezza che differisce **solo** all'indice N+1.
- `TEST NUOVO: Una_posizione_sbagliata_o_uno_stato_gia_vero_non_cambia_niente` — null su posizione negativa, oltre la fine, a metà testo, su casella già in
  quello stato, su testo null e vuoto.
- `TEST NUOVO: Le_caselle_attive_portano_posizione_e_nome` — `data-casella`, nome senza asterischi (`- [ ] **pane** e latte` → `pane e latte`), nome
  «Casella» per la voce vuota se Markdig la rende come casella (se `- [ ] ` senza testo non lo è, usa `- [ ] ![](https://esempio.it/a.png)`), nessun `disabled`.
- `TEST NUOVO: Il_nome_di_una_casella_non_puo_uscire_dall_attributo` — `- [ ] "><img src=x onerror=alert(1)>` e `- [ ] " onfocus="alert(1)`, in entrambe le
  modalità: l'HTML non contiene `<img` né ` onfocus="`.
- `TEST NUOVO: Una_casella_nel_testo_di_un_immagine_non_diventa_un_elemento` — `- ![[ ] x](https://esempio.it/a.png)` attiva: fra `alt="` e la virgoletta che lo
  chiude non c'è `<`, e l'HTML non contiene `<input`.
- `TEST NUOVO: Le_caselle_spente_non_portano_la_posizione` — default: `disabled`, niente `data-casella`, `aria-label` c'è.

In `PagineEditorTests.cs`, accanto a `NotaEsistente` (riga 239), chiamando `SpuntaCasella` per reflection come fa `SegnaPersa` (riga 295), e
impostando `Markdown` (servizio iniettato `MarkdownRenderer`) e `anteprima = true`:
- `TEST NUOVO: Una_casella_non_salvata_resta_com_era` — nota esistente con corpo `- [ ] pane` (serve `nota.Body` uguale: estendi il modo in cui
  costruisci la nota senza rompere i test esistenti); `Repository` resta null, quindi il salvataggio lancia: `SpuntaCasella(2, true)` rende false,
  `corpo` è identico, `errore` contiene «rimasta com'era», `occupato` è false.
- `TEST NUOVO: In_una_nota_nuova_la_spunta_cambia_il_testo` — `Id` null: rende true, `corpo` è `- [x] pane`, `errore` null.
- `TEST NUOVO: Con_un_conflitto_aperto_le_caselle_non_rispondono` — con `conflitto` non null rende false e il corpo non cambia.
- `TEST NUOVO: Le_caselle_si_accendono_solo_se_l_editor_e_collegato` — parametro `CaselleAttive` di `MarkdownView` nei frame
  (`AttributoDelComponente`, riga 286): falso con `istanza` null, vero con un `IJSObjectReference` finto minimo e chi può modificare, falso con `conflitto`.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo tranne il finto `IJSObjectReference` privato nella classe di test; al più due helper privati.
NON TOCCARE: ogni altro file; i test esistenti restano come sono.
RITORNO: FATTO / DEVIAZIONI / VERIFICA / NOTE. La riga `test rosso` la raccoglie la sessione.
