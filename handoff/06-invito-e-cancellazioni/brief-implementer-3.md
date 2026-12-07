BRIEF 3 — correzioni dei brief 1 e 2

Worktree: G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni (path assoluti, tutto qui dentro).
PROGETTO: nessuno. Convenzioni: commenti in italiano che dicono il perché; testi a schermo in italiano semplice.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (§4 Pulsanti: un solo primario per vista;
§1 riquadro di conferma distruttiva). WCAG: 2.1 AA.

## 1. Shared/ConfermaAzione.razor — commento in testa, righe 24-27 (rilievo BE1)
Il paragrafo «Avvertenza è un RenderFragment, non una stringa: … genericità pagata da chi non ne ha bisogno.» ora
contraddice il parametro stringa `Perdita`. Sostituiscilo con:
   Due canali per l'avviso del ramo armato, e non sono doppioni. Perdita (stringa) è il «Riquadro di conferma
   distruttiva» della guida (§1): il <p> lo rende questo componente, perché solo così porta lo scope del suo foglio
   di stile (.conferma-perdita) — un <p> scritto dal call-site porterebbe lo scope della pagina e resterebbe senza
   stile. Avvertenza (RenderFragment) resta per il markup libero che non è quel riquadro (CollectionEdit). Se ci
   sono entrambi, Perdita sta prima.
Nessun cambio di codice.

## 2. Shared/ConfermaAzione.razor.css — commento su .conferma-perdita (rilievo CF1)
Sopra `.conferma-perdita` aggiungi il commento che portano Pages/Profile.razor.css:38-39 e Pages/Privacy.razor.css:33-34:
i valori sono quelli del «Riquadro di conferma distruttiva» della guida (§1); --errore-bordo/--errore-sfondo di app.css
sono colori diversi e non si usano qui. Nessun cambio di valori.

## 3. Pages/NoteEdit.razor — frase del riquadro (rilievo BH2)
La `Perdita` usa `TitoloSchermata`, cioè il titolo digitato e non salvato, e a conferma armata ogni tasto nel campo
titolo cambia il testo di un role="alert". Sostituiscila con un testo fisso:
   Perdita="Eliminando la nota perdi tutto il suo testo, anche per gli altri membri dello spazio. Non si può annullare."

## 4. Pages/RicorrenteEdit.razor — due testi (note di backend-expert)
- :285 (ramo non piano di `Perdita` di Termina) ripete la `Spiegazione` di :280. Diventa:
   "Non si può riattivare: per riprendere dovrai crearne una nuova."
  (Il ramo `Piano` di :284 resta.)
- :308 `Perdita` di Elimina è al femminile anche sotto «Elimina il piano». Diventa:
   Perdita="Sparisce dall'elenco con tutte le sue impostazioni. Non si può annullare."

## 5. Pages/SpaceDetail.razor — InviaInvito (rilievi BH1-2, BH2-2) e il pulsante che apre l'invito
a) Guardia `generazione`, come CambiaCodice (`var mia = generazione;` in testa, `if (mia != generazione) return;`
   dopo l'await e in testa al catch, prima di scrivere `avviso`).
b) Campo `bool invioInCorso`: `true` subito prima della chiamata al modulo, `false` in un `finally`; il pulsante
   «Invia l'invito» (:83) diventa `disabled="@(occupato || invioInCorso)"`. Motivo: un secondo tocco mentre il foglio
   di condivisione è aperto fa rifiutare la seconda `navigator.share`, il modulo cade nel ripiego della copia e la
   pagina dice «Qui la condivisione non si apre» a foglio aperto. Aggiorna il commento :447-448: niente `occupato`
   (la condivisione non scrive dati e non deve spegnere il resto della pagina), ma il solo pulsante di invio è spento
   finché la condivisione non è chiusa.
c) Il pulsante «Invita una persona» (:70) è primario solo a scheda chiusa: `class="@(invitoAperto ? "btn" : "btn primario")"`.
   Motivo: a scheda aperta il primario della vista è «Invia l'invito» (guida §4: un primario per vista).

## Budget di complessità
Nessuna astrazione nuova, nessun tipo nuovo, nessun file nuovo. Tocca solo i cinque file sopra. NON toccare
wwwroot/js/condividi.js, Pages/Profile.razor(.css), README.md, Pages/SpesaEdit.razor, wwwroot/css/app.css.

## Verifica
`mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build` e `mcp__synapse__test` con
`root=G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni` (nessun altro compila adesso). `dotnet build|test` in shell lo
nega `hooks/build-via-synapse.ps1`; solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel
resoconto. Riporta FATTO / DEVIAZIONI / VERIFICA / NOTE con file:line di ogni correzione.
