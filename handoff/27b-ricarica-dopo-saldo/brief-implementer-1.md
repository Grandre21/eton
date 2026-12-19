BRIEF implementer 1 — unità 27b: le ricariche datate dal saldo iniziale della Mediolanum in poi si tolgono, non si convertono

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (se c'è) | convenzioni degli script: le intestazioni e i commenti degli script esistenti qui sotto

CONTESTO
La conversione (docs/sql/2026-12-19_conversione_in_produzione-supabase.sql, «vero», e
docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql, «prova») trasforma le occorrenze delle ricorrenti-fondo
(expenses con recurring_id = un fondo di pg_temp.cd1_fondi, dette «ricariche») in trasferimenti dalla Mediolanum.
Oggi si ferma (vero:294-299) se una ricarica è datata dal giorno del saldo iniziale della Mediolanum (ctx.m_dal) in poi.
Decisione: quelle ricariche NON diventano trasferimenti; si tolgono dalle spese salvando la riga intera nella riserva con
un tipo nuovo, 'ricarica_tolta'; lo script indietro le rimette identiche. Al loro posto ci pensa il passaggio automatico
del passo 9 (l'app lo genera dal suo starts_on). L'esito mostra ogni ricarica tolta in una sezione sua.

FILE DA TOCCARE (solo questi)
1. docs/sql/2026-12-19_conversione_in_produzione-supabase.sql
2. docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql
3. docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql
4. handoff/27-conversione-storico/stato-finto.sql
5. handoff/27-conversione-storico/verifica-conversione.sql

VINCOLO DURO — IL CORPO COMUNE
Fra `begin;` e la riga `-- ===== fine del corpo comune =====` prova e vero devono restare IDENTICI byte per byte. Fai
ogni modifica del corpo prima nel vero, poi la stessa identica (stesso old/new) nella prova. A fine lavoro esegui:
  diff <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql) <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione_in_produzione-supabase.sql) && echo CORPO-IDENTICO
e ricopia l'uscita nel VERIFICA. Fine riga LF (il repository ha `* text=auto eol=lf`): non introdurre CRLF.
Niente dati personali (descrizioni, importi, date vere) negli script docs/sql: le righe si trovano dalla struttura. La
data 2026-12-05 e i 175 della regola Hype ci sono già e restano.

MODIFICHE AL CORPO COMUNE (vero e prova)

A) Passo 6, dentro il blocco `do $$` (vero:278-363), al posto del commento e dell'if di vero:292-299, metti PRIMA un
   giro che toglie le ricariche dal saldo iniziale in poi, POI il controllo di prima, lasciato com'è come rete:

    -- Le ricariche datate dal giorno del saldo iniziale della Mediolanum in poi non diventano trasferimenti: dalla
    -- Mediolanum cambierebbero il suo saldo di oggi. Si tolgono dalle spese con la riga intera in riserva
    -- ('ricarica_tolta'); al loro posto ci pensa il passaggio automatico del passo 9, dal suo giorno d'inizio.
    for rec_o in select o.*
                   from public.expenses o
                   join pg_temp.cd1_fondi f on f.fondo = o.recurring_id
                  where o.space_id = ctx.s and o.spent_on >= ctx.m_dal
                  order by o.spent_on, o.id loop
        perform pg_temp.cd1_riserva('ricarica_tolta', 'expenses', rec_o.id, to_jsonb(rec_o));
        delete from public.expenses where id = rec_o.id;
    end loop;

    -- Rete: dopo il giro qui sopra nessuna ricarica resta dal saldo iniziale della Mediolanum in poi.
    if exists (... identico a vero:294-297 ...) then
        raise exception '... messaggio identico a vero:298 ...';
    end if;

   Il giro sta prima del `for rec_f`, così v_d e v_ultima (vero:303-309) si calcolano sulle ricariche rimaste: il fondo
   finisce all'ultima ricarica convertita. Non cambiare altro nel passo 6.
   Aggiorna il commento d'intestazione del passo 6 (vero:271-277) con una frase: «Le ricariche dal saldo iniziale della
   Mediolanum in poi si tolgono senza trasferimento (ci pensa il passaggio automatico).»

B) Passo 10, esito. Dopo l'insert della sezione 'righe' (vero:502-506) e prima dei 'controllo', una sezione nuova:

    -- Le ricariche tolte senza trasferimento: data e importo, e se il passaggio automatico nuovo verso la stessa carta
    -- cade quel giorno (dal suo inizio, con la regola di CalcoliPassaggi.Date). Se no, va sistemata con «Allinea saldo».
    insert into pg_temp.cd1_esito (sezione, voce, prima, dopo)
    select 'tolte, ci pensa il passaggio automatico',
           f.nome || ' ' || to_char(q.giorno, 'YYYY-MM-DD'),
           to_char(q.importo, 'FM999999990.00'),
           case when exists (<regola_nuova con to_card_id = f.c che ha una data uguale a q.giorno>)
                then 'il passaggio automatico la rifà quel giorno'
                else 'nessun passaggio automatico quel giorno: sistemala con Allinea saldo' end
      from (select r.n, (r.prima ->> 'recurring_id')::uuid as fondo, (r.prima ->> 'spent_on')::date as giorno,
                   (r.prima ->> 'amount')::numeric as importo
              from public.conversione_d1_riserva r where r.tipo = 'ricarica_tolta') q
      join pg_temp.cd1_fondi f on f.fondo = q.fondo
     order by q.n;

   La condizione «la regola g ha una data uguale a d» (g = public.card_transfer_rules unita a riserva tipo
   'regola_nuova' su g.id = r.id), esatta come Services/CalcoliPassaggi.cs:47-65 e CalcoliRicorrenti.Dovuti:
   - sempre d >= g.starts_on;
   - g.cadence = 'mensile': extract(day from d) = least(g.day_of_month,
       extract(day from (date_trunc('month', d) + interval '1 month - 1 day'))) (giorno troncato all'ultimo del mese);
   - g.cadence = 'settimanale': weekday è ISO (1 = lunedì … 7 = domenica, CalcoliPassaggi.cs:29); il primo giorno è
       primo = g.starts_on + ((g.weekday - extract(isodow from g.starts_on)::int + 7) % 7), e d è dovuto se
       d >= primo and (d - primo) % (7 * g.interval_weeks) = 0.
   Scrivila inline nell'exists, senza funzioni nuove.

C) Righe: nella lista dei tipi della sezione 'righe' (vero:504-506) aggiungi 'ricarica_tolta' dopo 'spesa_tolta'.

D) Controlli (vero:508-522). Le ricariche tolte erano nel riporto del fondo e non arrivano alla carta: si sottraggono.
   - Satispay: voce 'saldo Satispay = riporto del fondo − ricariche tolte − azioni'; al membro destro di vero:517-518
     sottrai anche la somma delle ricariche tolte del fondo di Satispay.
   - Hype: voce 'saldo Hype = riporto del fondo − ricariche tolte'; idem.
   La somma: (select coalesce(sum((r.prima ->> 'amount')::numeric), 0)
                from public.conversione_d1_riserva r
                join pg_temp.cd1_fondi f on f.fondo = (r.prima ->> 'recurring_id')::uuid
               where r.tipo = 'ricarica_tolta' and r.prima ->> 'kind' = 'expense' and f.c = x.sat)   (x.hype per Hype)
   (il riporto del fondo conta solo kind = 'expense': vero:193). «saldo Mediolanum invariato» resta com'è.

TESTE (fuori dal corpo, diverse fra prova e vero: va bene)
- prova, righe 10-17 «Cosa guardare nell'esito»: aggiungi la sezione «tolte, ci pensa il passaggio automatico» (ogni
  ricarica datata dal saldo iniziale della Mediolanum in poi: tolta senza trasferimento; dice se il passaggio automatico
  la rifà quel giorno o se va sistemata con «Allinea saldo») e aggiorna i nomi dei due controlli.
- vero, il punto «ogni ricarica dei fondi diventa un trasferimento…»: aggiungi «tranne quelle datate dal saldo iniziale
  della Mediolanum in poi, che si tolgono: ci pensa il passaggio automatico».

INDIETRO (file 3)
- vero:56: `elsif rec_r.tipo = 'spesa_tolta' then` diventa `elsif rec_r.tipo in ('spesa_tolta', 'ricarica_tolta') then`
  (stesso insert da jsonb_populate_record). Nient'altro, salvo una parola nel commento di testa se serve.

STATO FINTO (file 4) — dati inventati, rieseguibile come oggi
- Aggiungi due ricariche dopo il saldo iniziale della Mediolanum finta (2026-12-10), card_id null:
  e0e: Satispay (f1), 150, '2026-12-12', recurring_period '2026-12-01'  → nessun passaggio quel giorno
  e0f: Hype (f2), 120, '2026-12-19', recurring_period '2026-12-01'       → il passaggio Hype parte il 19 se oggi è il 19
  stesse colonne dell'insert delle ricariche (stato-finto.sql:55-67), nello stesso insert o in uno subito dopo, col
  commento che spiega perché ci sono.
- Aggiorna il commento di testa: elenco, «Saldi di oggi dei fondi» (Satispay 618.20, Hype 337.40) e una riga «Dopo la
  conversione: e0e ed e0f tolte, i saldi delle carte nuove restano 268.20 e 217.40».
- Lascia materialized_through com'è.

VERIFICA (file 5)
- Il controllo 06 (verifica:234-257): in `in_riserva` prendi i tipi ('spesa_spostata', 'spesa_tolta', 'ricarica_tolta');
  `occorrenze` = tipo in ('spesa_tolta', 'ricarica_tolta') con recurring_id non null; `azioni` resta tipo 'spesa_tolta'
  con recurring_id null. Aggiorna il commento.
- 02c resta (le tolte con trasferimento sono le 'spesa_tolta' con recurring_id: sempre 5).
- Controllo nuovo dopo 02f:
  '02g le ricariche dal saldo iniziale della Mediolanum in poi (e0e, e0f): sparite da expenses, in riserva come
   ricarica_tolta con la riga intera, senza trasferimento'
  ok se: nessuna expenses con id e0e o e0f; esattamente 2 righe di riserva tipo 'ricarica_tolta', con id e0e ed e0f, e la
  riga in prima ricostruita con jsonb_populate_record(null::public.expenses, r.prima) ha id, amount (150 / 120),
  spent_on ('2026-12-12' / '2026-12-19'), recurring_id (f1 / f2), recurring_period '2026-12-01', description e paid_by
  dello stato finto; nessun card_transfers dello spazio con transferred_on >= '2026-12-10' e note = 'Ricarica'.
- Il commento di testa (righe 6-7): spese e01..e0f.

BUDGET DI COMPLESSITÀ
Nessuna funzione temporanea nuova, nessuna tabella nuova. Un tipo di riserva nuovo ('ricarica_tolta') e basta. Diff
atteso: ~40 righe per vero e prova, ~2 per indietro, ~15 per stato finto, ~25 per verifica.

NON TOCCARE
Codice C#, migration, handoff/PIANO.md, handoff/CODA.md, handoff/analisi-2026-12-18/, gli altri file di
handoff/27-conversione-storico/. Non lanciare nulla sul database (né locale né produzione): le prove le fa la sessione.

RITORNO: FATTO / DEVIAZIONI / VERIFICA (con l'uscita del diff CORPO-IDENTICO) / NOTE, oppure BLOCKED: <domanda>.
