# Brief 5 — unità 27: il riporto del fondo si lega alla carta nuova per id

PROGETTO: nessun CLAUDE.md di progetto; convenzioni SQL delle migration esistenti; commenti in italiano.
Repository PUBBLICO: nessuna descrizione o cifra di spese vere. Solo database locale, e in questo giro nessuno.
BUDGET: nessuna tabella, funzione o colonna nuova oltre a `cd1_fondi.c`; il corpo comune non cresce.
NON TOCCARE: ogni altro file, compreso `docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql`.

OBIETTIVO: il «riporto del fondo» mostrato accanto a ogni carta nuova e quello usato nei due controlli
si trovano con lo stesso legame fondo → carta nuova (per id), non passando per il nome.

FILE (solo questi due, e il corpo comune — da `begin;` a `-- ===== fine del corpo comune =====` — deve
restare identico fra i due):
- `docs/sql/2026-12-19_conversione_in_produzione-supabase.sql`
- `docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql`

MODIFICHE (righe del file vero; nel file di prova le stesse, spostate):
1. riga 124: `create temp table cd1_fondi (fondo uuid primary key, nome text, v uuid, c uuid);`
   (la colonna `c` è la carta nuova del fondo, scritta al passo 6). L'`insert` alla riga 133 non cambia.
2. passo 6, subito dopo `perform pg_temp.cd1_riserva('carta_nuova', 'cards', v_c, null);` (riga 314):
   `update pg_temp.cd1_fondi set c = v_c where fondo = rec_f.fondo;`
   L'update di `cd1_ctx` (sat, hype) alle righe 315-317 resta: serve ai passi 7-9.
3. passo 10, righe 495-499: la colonna `prima` diventa
   `coalesce(p.saldo, (select pp.saldo from pg_temp.cd1_saldi_prima pp join pg_temp.cd1_fondi f on f.fondo = pp.chiave where f.c = d.chiave)) as prima,`
   — senza `cd1_ctx` e senza `case`. Il resto della select (tabella derivata `q`, etichette «(nuova)»…) non cambia.
4. controlli, righe 520 e 524: al posto di `where f.nome = 'Satispay'` metti `where f.c = x.sat`; al posto
   di `where f.nome = 'Hype'` metti `where f.c = x.hype`.

NIENT'ALTRO: nessun altro cambio, nessun file nuovo, niente commenti oltre a uno breve sulla colonna `c`
se ti sembra necessario. Non lanciare script sul database e non compilare.

PROVA DA FARE TU: `diff <(sed -n '/^begin;/,/fine del corpo comune/p' <prova>) <(sed -n '/^begin;/,/fine del corpo comune/p' <vero>) && echo CORPO-IDENTICO`
con path assoluti; riporta la riga stampata.

RITORNO: file e righe toccate, l'esito del diff, eventuali scostamenti.
