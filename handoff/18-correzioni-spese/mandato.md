Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 18 — Correzioni dalla prova nel browser dell'area spese (unità 15, 16, 17)

OBIETTIVO: la prova nel browser del 2026-12-18 (live-testing, sull'app avviata in locale) ha trovato tre difetti
nell'area spese portata nel codice dalle unità 15-17 sulla guida approvata dall'utente il 2026-12-17. Correggili:
1. GRAVE. Il contenitore della pagina con l'animazione d'ingresso (`.pagina-entra`, `animation: pagina-entra .2s both`)
   resta con un `transform` dopo l'animazione, e diventa il blocco contenitore di tutto ciò che è `position: fixed` al
   suo interno: il velo dei popover (`.fuori`), i popover dei chip e la scheda del dettaglio. Misurato a 1280px: il
   dettaglio sta a x 738-1162, y 64, alto 487 invece che a destra della finestra (x 840-1264, y 16, alto 768); il velo
   copre solo la pagina, quindi un clic sulla barra laterale o sulla barra in basso non chiude il popover; a 390px il
   popover «Periodo» copre il chip che l'ha aperto, e con una pagina più alta della finestra dettaglio e popover
   scorrerebbero via con la pagina. Dettaglio, velo e popover devono riferirsi alla finestra. Rimedio probabile, da
   verificare: l'animazione non lascia un `transform` a fine corsa (`animation-fill-mode: backwards`), oppure i tre
   elementi escono dal contenitore animato. Controlla ogni altro `position: fixed` dentro `.pagina-entra` (pannello
   rapido, barre, pulsante «+»).
2. Sotto 900px il riepilogo a tre schede scorre con aggancio ma senza `scroll-padding`: al caricamento la prima scheda
   sta a filo del bordo dello schermo (x=0) mentre titolo e pillole stanno a 16px. Deve allinearsi a 16px.
3. Il popover di un chip sta a 4px sotto il chip; la guida dell'area spese dice 8px.
La pillola «Vista tabella» nascosta sotto 900px è voluta (la vista tabella è solo per schermi larghi): non toccarla.

SPECIFICA-UI: guida approvata | `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.md`. WCAG 2.1 AA.

PERIMETRO: i fogli di stile e i componenti di Spese, Ricorrenti, Budget e fondi, Home, dei chip di filtro, del
dettaglio, del riepilogo e del blocco richiudibile · `wwwroot/css/app.css` · il layout che applica `.pagina-entra`, solo
per l'animazione · i test · `handoff/18-correzioni-spese/`.
NON TOCCARE: `supabase/`, le regole di calcolo, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main dopo l'unione delle unità 15, 16, 17 (test 609). L'app di sviluppo la avvii tu con
`app_start project=Eton.csproj profile=Eton` (fermala a fine lavoro); il browser integrato ha un login di collaudo
con due spazi vuoti. I DATI SONO DEL DATABASE DI PRODUZIONE: non creare, modificare né cancellare dati senza il sì
dell'utente, chiesto nella tua chat.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi; §7: live-testing che rimisura i tre difetti a 390 e 1280px
(dettaglio, velo e popover riferiti alla finestra, prima scheda a 16px, popover a 8px), poi ui-critic. | BUDGET: 2 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\18-correzioni-spese\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.

Chiudi chat e resoconto con `COMPLETATO <hash>`, `COMPLETATO nessuna modifica` o `ASPETTA L'UTENTE: <cosa>`, e manda
la stessa riga con SendMessage al capo.
