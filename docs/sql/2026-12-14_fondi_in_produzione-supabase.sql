-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)
--
-- Cosa fa: aggiunge i fondi. Permette di marcare una spesa ricorrente come fondo (la ricarica
-- mensile di Satispay, per esempio) e di collegare a quel fondo le spese pagate da lì, che l'app
-- non somma di nuovo ai totali del mese. Controlla che il fondo scelto esista, sia davvero un
-- fondo e stia nello stesso spazio della spesa. Se il fondo sparisce (la regola cancellata, o
-- l'account di chi l'aveva creata), le spese che ne uscivano restano e tornano a contare nel mese.
--
-- È la copia, identica, della migration 20261216100000_fondi.sql.
-- Si incolla per intero nel SQL Editor e si lancia con Run. È rieseguibile: lanciarlo due volte
-- non cambia niente la seconda volta. Sta dentro begin/commit, quindi se una riga fallisce non
-- resta metà schema.
--
-- Va lanciato PRIMA di pubblicare la versione dell'app che usa i fondi: la versione nuova manda
-- la colonna fund_id e senza lo script le spese non si segnerebbero.
-- L'app già pubblicata non legge le colonne nuove, quindi lanciarlo prima non rompe niente.

begin;

-- =====================================================================================
-- Eton — fondi: una spesa ricorrente marcata come fondo (la ricarica mensile di Satispay),
-- e le spese pagate da quel fondo, che il client non somma di nuovo ai totali del mese.
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge le colonne nuove.
--
-- Dipende da 20260922000000_ricorrenti.sql per recurring_expenses e per la FK no action di
-- expenses.recurring_id (che dice quando una regola si può cancellare), da
-- 20261020000000_rate_entrate.sql per kind e installments, e da 20260824000000_spese.sql per i
-- privilegi di colonna di expenses.
-- =====================================================================================

-- ---------- recurring_expenses.is_fund ----------
alter table public.recurring_expenses add column if not exists is_fund boolean not null default false;

-- Un fondo è una spesa ricorrente semplice: niente entrate, niente piani a rate.
alter table public.recurring_expenses drop constraint if exists recurring_expenses_fondo_solo_spese;
alter table public.recurring_expenses
    add constraint recurring_expenses_fondo_solo_spese
    check (not is_fund or (kind = 'expense' and installments is null));

-- Si accende e si spegne. Spegnerlo non tocca le spese già collegate (v. expenses.fund_id).
grant insert (is_fund) on public.recurring_expenses to authenticated;
grant update (is_fund) on public.recurring_expenses to authenticated;

-- ---------- expenses.fund_id ----------
-- on delete set null. Una spesa dal fondo sta fuori dal mese solo perché i suoi soldi sono già
-- contati nelle ricariche. Una regola si cancella solo se non ha ricariche scritte (la FK no action
-- di expenses.recurring_id lo impedisce altrimenti, 20260922000000_ricorrenti.sql), e quando sparisce
-- con l'account del pagante le sue ricariche spariscono con lui (expenses.paid_by è on delete
-- cascade). In entrambi i casi la spesa, staccata, torna a contare nel mese: è il conto giusto,
-- niente è contato due volte. Una no action farebbe fallire la cancellazione dell'account di chi
-- ha un fondo usato da un altro membro. Spegnere il fondo (is_fund = false) invece non stacca niente.
-- Senza references qui: la FK si ricrea sotto, così il database dove la versione precedente è già
-- stata applicata si corregge.
alter table public.expenses add column if not exists fund_id uuid;
alter table public.expenses drop constraint if exists expenses_fund_id_fkey;
alter table public.expenses
    add constraint expenses_fund_id_fkey
    foreign key (fund_id) references public.recurring_expenses (id) on delete set null;

-- Serve al controllo della FK quando si cancella una regola e alla lettura delle spese di un fondo.
create index if not exists expenses_fund_idx on public.expenses (fund_id) where fund_id is not null;

-- Un'entrata non si paga da un fondo, e un'occorrenza di una ricorrente (la ricarica compresa)
-- non esce da un fondo.
alter table public.expenses drop constraint if exists expenses_fondo_solo_spese_a_mano;
alter table public.expenses
    add constraint expenses_fondo_solo_spese_a_mano
    check (fund_id is null or (kind = 'expense' and recurring_id is null));

-- A differenza di recurring_id il collegamento al fondo si cambia: chi ha sbagliato lo corregge.
grant insert (fund_id) on public.expenses to authenticated;
grant update (fund_id) on public.expenses to authenticated;

-- ---------- il collegamento è valido ----------
-- Non SECURITY DEFINER, come handle_expense_insert: la lettura passa dalla RLS di chi scrive, e chi
-- scrive una spesa è membro dello spazio, quindi vede le sue regole. Il controllo scatta solo quando
-- il collegamento nasce o cambia: una spesa già collegata a un fondo poi spento si salva ancora
-- (importo, descrizione) e il collegamento resta, così nessun dato si perde; riaccendendo il fondo
-- il residuo torna.
create or replace function public.check_expense_fund()
returns trigger language plpgsql
set search_path = public as $$
begin
    if new.fund_id is not null
       and (tg_op = 'INSERT' or new.fund_id is distinct from old.fund_id) then
        perform 1 from public.recurring_expenses r
         where r.id = new.fund_id and r.space_id = new.space_id and r.is_fund;
        if not found then
            raise exception 'Il fondo scelto non c''è più, o non è più un fondo di questo spazio: scegline un altro.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

-- Una funzione trigger non serve a nessuno da chiamare: l'EXECUTE si controlla solo alla create trigger.
revoke all on function public.check_expense_fund() from public, anon, authenticated;

drop trigger if exists expenses_fondo_valido on public.expenses;
create trigger expenses_fondo_valido
    before insert or update of fund_id on public.expenses
    for each row execute function public.check_expense_fund();

commit;
