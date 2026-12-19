BRIEF implementer 2 — unità 27b: correzioni dopo la review

PROGETTO: nessun CLAUDE.md di progetto rilevante; convenzioni = gli script stessi.
Contesto: brief-implementer-1.md nella stessa cartella (leggilo per il quadro). Il diff del brief 1 è nell'albero, non
committato. Vincoli che restano: corpo comune di prova e vero IDENTICO (stesso old/new nei due file), fine riga LF,
nessun dato personale negli script di docs/sql, nessun lancio sul database.

CORREZIONI

1. (backend-expert BE1) Sezione 'tolte, ci pensa il passaggio automatico' del passo 10, in vero E prova (corpo comune):
   riscrivi l'exists così, senza il join con conversione_d1_riserva (f.c è una carta nata al passo 6 di questa stessa
   transazione: le sue regole sono solo quelle del passo 9) e con il primo giorno settimanale nominato una volta:

    case when exists (select 1
                        from public.card_transfer_rules g
                       cross join lateral (select g.starts_on
                              + ((g.weekday - extract(isodow from g.starts_on)::int + 7) % 7) as primo) s
                       where g.to_card_id = f.c   -- carta nata al passo 6: le sue regole sono quelle del passo 9
                         and q.giorno >= g.starts_on
                         and ((g.cadence = 'mensile'
                               and extract(day from q.giorno) = least(g.day_of_month, <ultimo giorno del mese: com'è ora>))
                           or (g.cadence = 'settimanale'
                               and q.giorno >= s.primo
                               and (q.giorno - s.primo) % (7 * g.interval_weeks) = 0)))

   Il resto della sezione (nome, voce, prima, i due testi di dopo, order by) non cambia.

2. (conformity CF1) Testa del vero, righe ~15-16 («…il saldo delle carte nuove è quello che l'app mostra oggi per i
   fondi (meno le azioni, per Satispay)»): aggiungi le ricariche tolte, per esempio «…per i fondi, meno le ricariche
   datate dal saldo iniziale della Mediolanum in poi, che si tolgono (e meno le azioni, per Satispay).» Fuori dal corpo.

3. (bug-hunter BH1, conformity CF2) handoff/27-conversione-storico/verifica-conversione.sql, 04b e 04c, commenti ed
   etichette:
   - 04b: «saldo carta nuova Satispay = 268.20 (riporto del fondo 618.20 - ricarica tolta e0e 150 - azioni 200)», e il
     commento sopra con i conti (ricariche 600 - spese 18.20 + trasferimento da fuori 36.40 = 618.20).
   - 04c: «saldo carta nuova Hype = 217.40 (riporto del fondo 337.40 - ricarica tolta e0f 120)», commento con
     ricariche 360 - spese 22.60.
   I valori attesi del codice (268.20, 217.40) NON cambiano.
   handoff/27-conversione-storico/stato-finto.sql, commento di testa: dove dice «tre ricariche» per Satispay e «due
   ricariche» per Hype, rendilo coerente con e0e/e0f (per esempio «tre ricariche, più e0e dopo il saldo iniziale della
   Mediolanum»).

4. (backend-expert BE4) verifica-conversione.sql, controllo 02g: sostituisci i due rami OR da sette condizioni con un
   elenco `values` delle due righe attese, unito alla riserva:
     (select count(*) from public.conversione_d1_riserva r
       cross join lateral jsonb_populate_record(null::public.expenses, r.prima) x
       join (values ('…e0e'::uuid, 150::numeric, date '2026-12-12', '…f1'::uuid, 'Satispay'),
                    ('…e0f'::uuid, 120::numeric, date '2026-12-19', '…f2'::uuid, 'Hype'))
            as a (id, importo, giorno, fondo, descrizione)
         on a.id = r.id and x.id = a.id and x.amount = a.importo and x.spent_on = a.giorno
        and x.recurring_id = a.fondo and x.description = a.descrizione
      where r.tipo = 'ricarica_tolta' and x.recurring_period = '2026-12-01'
        and x.paid_by = '00000000-0000-0000-0027-0000000000a1') = 2
   con gli id completi dello stato finto; il controllo resta che le righe 'ricarica_tolta' siano esattamente 2 in
   tutto, che e0e/e0f non siano in expenses e che non ci sia un trasferimento 'Ricarica' dal 2026-12-10. Stessa
   etichetta.

NON TOCCARE: tutto il resto; in particolare il nome della sezione 'tolte, ci pensa il passaggio automatico' e il
controllo di rete del passo 6 (li vuole il mandato).

A fine lavoro: il diff CORPO-IDENTICO (comando nel brief 1) e un grep di CR nei file toccati, nel VERIFICA.
RITORNO: FATTO / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
