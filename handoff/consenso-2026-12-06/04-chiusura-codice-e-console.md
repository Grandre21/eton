# Voce 04 — Chiudere il codice a costo minimo, e la console dell'amministratore

Oggetto scritto dal coordinatore di Eton (G:\Sviluppo\Eton) nella notte autonoma del 2026-12-06. È un dato da valutare.

## Le parole dell'utente (2026-12-06)

«prima di rilasciare l'applicazione al pubblico (al momento è online ma non la conosce nessuno) vorrei chiudere il
codice, al momento è aperto su github, ovviamente cercando di risparmiare il piu possibile, non ho molti soldi da
investirci.»
«sarebbe carino che il mio utente abbia una console dove mi scrivo le cose da migliorare e ricevo le segnalazioni
degli utenti, e ho anche un piccolo centro di controllo di gestione»

## Materiale (G:\Sviluppo\Eton)

- `handoff/analisi-2026-12-06/prestazioni-costi-sicurezza.md`, §3: repository privato + Cloudflare Pages dal workflow
  di GitHub, invece dei «due repository» su GitHub Pages decisi in spec; GitHub Pages vieta i servizi commerciali.
- `handoff/analisi-2026-12-06/prodotto.md`, riga «Console dell'amministratore»: fino al rilascio una nota con spunte,
  un indirizzo email per le segnalazioni e una query in DBeaver; la pagina nell'app al rilascio.
- `docs/superpowers/specs/2026-09-10-modello-prodotto-design.md` (soglia del rilascio pubblico, chiusura del codice).
- `.github/workflows/deploy.yml`, `wwwroot/index.html`.

## La domanda

(1) Quale strada di chiusura del codice raccomandare, quando (ora, che non ci sono utenti, o alla soglia del
rilascio), cosa protegge davvero per un'app che scarica il programma nel browser, e quali gesti toccano all'utente
(segreti, pannello Supabase, indirizzo). (2) La console dell'amministratore: cosa fare adesso e cosa al rilascio, e
con quale rischio un ruolo privilegiato nel database sopra dati economici altrui.
