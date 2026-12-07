Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 08 — Foto del profilo solo da Google, e confronto col mese scorso allo stesso giorno

OBIETTIVO: due decisioni dell'utente del 2026-12-07 (chat):
(1) «Sì, solo foto Google». `profiles.avatar_url` accetta solo indirizzi delle foto degli account Google, cioè
`^https://lh[0-9]+\.googleusercontent\.com/`, e resta il tetto dei 2000 caratteri. Il vincolo va in una migrazione nuova,
`supabase/migrations/20261207020000_foto_profilo_google.sql`. La migrazione prima svuota le foto esistenti che non
rispettano il vincolo, sul modello della bonifica in `20261207000000_inviti_sicuri.sql`, e poi lo aggiunge.
- Il trigger che crea il profilo dai dati di Google (`handle_new_user`) va riscritto con la stessa regola: una foto
  fuori regola diventa vuota, e non deve mai bloccare la registrazione.
- `Services/AllineatoreProfilo.cs` scarta la foto fuori regola prima di scrivere: nome e foto partono insieme, e un
  rifiuto lascerebbe fermo anche il nome a ogni avvio.
- Si allineano alla regola: il controllo in `Services/SpaceRepository.cs` (avatar ammesso), `Eton.Tests/AvatarAmmessoTests.cs`
  e la sezione 17 di `supabase/verifica-rls.sql`, che oggi danno per buono un indirizzo qualunque.
- Script per l'utente: `docs/sql/2026-12-07_foto-profilo-google_in_produzione-supabase.sql`. La prima riga dice database
  e connessione DBeaver (`produzione-supabase`), come gli altri due script del 2026-12-07. Lo script prima elenca quanti
  profili hanno una foto da ciascun indirizzo (host) e quante foto verranno svuotate, poi applica la migrazione.
(2) «Allo stesso giorno». In Home, e nella pagina Spese quando mostra il mese in corso, il confronto col mese prima usa
le spese dal giorno 1 allo stesso giorno del mese scorso, come dice la guida approvata (`docs/direzione-visiva.md`,
sezione del confronto in Home). Ha ragione la guida, non la nota attuale «confronto col totale di <mese>».
- Il calcolo sta in `Services/CalcoliSpese.cs`: aggiungi un parametro facoltativo «fino al giorno»; il calcolo usato
  dal Budget resta com'è.
- Il giorno 31 su un mese più corto vale come ultimo giorno di quel mese; a gennaio si confronta con dicembre.
- Correggi i testi di Home che diventerebbero falsi, per esempio «il mese scorso non hai segnato spese».
- In `Eton.Tests/CalcoliSpeseTests.cs` aggiungi i casi: taglio al giorno, 31 su mese corto, gennaio.
(3) In `supabase/migrations/20261207010000_limiti_campi.sql` aggiungi un commento SQL vicino alla funzione usata dal
vincolo sui campi delle collezioni. Testo: «non si modifica mai; se cambia, funzione e vincolo nuovi con un nome nuovo».
Solo il commento: nessun'altra riga di quel file.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md. Cambiano solo i testi del confronto. WCAG 2.1 AA.

PERIMETRO: la migrazione nuova · il commento in `20261207010000_limiti_campi.sql` · `supabase/verifica-rls.sql` · lo
script nuovo in `docs/sql/` · `Services/AllineatoreProfilo.cs` · `Services/SpaceRepository.cs` ·
`Services/CalcoliSpese.cs` · `Pages/Home.razor` · `Pages/Spese.razor` · `Eton.Tests/` · `handoff/08-foto-e-confronto/`.
NON TOCCARE: le altre migrazioni, gli altri script in `docs/sql/`, `wwwroot/css/`, `Layout/`, `handoff/PIANO.md`,
`handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: nessuna firma pubblica cambia, tranne il parametro facoltativo nuovo in `CalcoliSpese`.
STATO: main con i lotti 1-4 uniti, test 508. Il Supabase locale è acceso e già ricreato da zero, con le migrazioni fino
a `20261207010000`. Lo puoi rifare con `supabase db reset` e lanciare lo script di verifica come scritto in testa a
`supabase/verifica-rls.sql`. Docker lo spegne il coordinatore a lavoro finito. Il database di produzione non si
tocca. Gli script del 2026-12-07 per la produzione li lancia l'utente.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. `supabase db reset` e lo script di verifica sul locale: la
sezione 17 aggiornata deve dare gli esiti attesi. `threat-hunter` sul diff della migrazione. Le prove nel browser le fa
la sessione con l'utente. | BUDGET: 10 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\08-foto-e-confronto\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
Chiudi chat e resoconto con `COMPLETATO <hash>`, `COMPLETATO nessuna modifica` o `ASPETTA L'UTENTE: <cosa>`, e manda
la stessa riga con SendMessage alla sessione del capo.
