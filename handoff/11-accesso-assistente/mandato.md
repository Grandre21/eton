Sei la sessione Esecutore del progetto Eton. Lavori di notte senza l'utente (/autonomo fino alle 01:00 del 2026-12-15): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 11 — Accesso per un assistente esterno (Muse): solo database, solo in locale

OBIETTIVO: il 2026-12-14 l'utente ha chiesto che il suo assistente Muse (servizio di Meta) segni da solo le spese in
Eton. Il panel `/consenso` del 2026-12-14 ha approvato l'impianto (`handoff/consenso-2026-12-14/esito.md`, leggilo
per intero: è la fonte dei passi). L'utente ha scritto: «noi sviluppiamo la parte che abbiamo e non connetto muse
fino a quando non saprò che l'hanno fatto». Risposte dell'utente: Muse scrive «Solo Personale» e «Scrive diretto»
(niente proposte da confermare).
Risultato osservabile: sul Supabase locale una chiave dell'assistente crea spese nel solo spazio a cui è legata, e
uno script di verifica prova il danno massimo limitato.
- Una migration nuova: tabella delle chiavi (legata a utente e spazio, salvata solo come impronta, scadenza 90
  giorni, revoca), tabella del registro delle chiamate, funzione di creazione spesa eseguibile dal ruolo anonimo con
  tutte le condizioni dell'esito (sezione «Punti comuni» e voce 2): stessa risposta per chiave sbagliata, scaduta o
  revocata; spazio, pagante e tipo ricavati dalla chiave; ricontrollo che il titolare sia ancora membro; tetto
  giornaliero e importo massimo contati dentro la funzione; doppioni decisi sul registro; anon esegue solo quella
  funzione e non ha privilegi sulle tabelle; cascata con l'eliminazione dell'account e dello spazio.
- Valori scelti dal capo, da ratificare: 30 spese al giorno per chiave, 500 € per singola spesa, nessuna colonna
  nuova sulle spese (le voci di Muse si riconoscono dal registro). Se un vincolo tecnico ti fa cambiare uno di questi,
  chiedi al capo.
- Script di verifica `supabase/verifica-accesso-assistente.sql`, sullo stile degli altri `verifica-*.sql`, con i casi
  dell'esito (privilegi di anon con `has_function_privilege`, chiave non valida, tetto, importo, doppione dopo
  cancellazione e dopo correzione, dati che violano i vincoli, membro rimosso, account eliminato), lanciato sul
  Supabase locale (Docker lo avvii tu e lo spegni a fine lavoro).
- Script di creazione della chiave per il SQL Editor, che genera il segreto dentro la query e lo restituisce una volta
  sola: lo scrivi in `docs/sql/` ma NON va in produzione ora, e nessun segreto compare in un file, in un commit o in
  chat. La migration non si lancia in produzione: lo deciderà l'utente quando Muse saprà filtrare le notifiche.

PERIMETRO: `supabase/migrations/` (una migration nuova, nessuna modifica alle esistenti) ·
`supabase/verifica-accesso-assistente.sql` · `docs/sql/` (solo lo script della chiave) ·
`docs/superpowers/specs/2026-11-12-analisi-sicurezza.md` (la nuova eccezione per anon) ·
`handoff/11-accesso-assistente/`.
NON TOCCARE: file C#, pagine, `Pages/Privacy.razor` (la compila un'unità a parte con titolare ed email), le migration
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna rete verso l'esterno, nessuna dipendenza.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main pubblicato, test 520; corre insieme alla 10 (pagine e servizi C#). Docker Desktop è già acceso dal capo: avvia tu il Supabase locale (`supabase start`, porte 55320+) e non spegnere Docker, lo spegne il capo. «Docker lo avvii tu e lo spegni a fine lavoro» qui sopra vale così.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi; `supabase db reset` e lo script di verifica sul locale con
tutti gli esiti attesi, riportati nel resoconto; `threat-hunter` sulla migration. Niente §7 (nessuna interfaccia). |
BUDGET: 5 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\11-accesso-assistente\handoff\11-accesso-assistente\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
