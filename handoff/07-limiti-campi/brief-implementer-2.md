BRIEF implementer 2 — unità 07: correzione BE2 (script di produzione, controllo iniziale scritto una volta sola)

PROGETTO: nessuno
ROOT: G:\Sviluppo\Eton\.unita\07-limiti-campi
FILE: SOLO docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql, righe 8-48 (parti (a) e (b)). Tutto il resto del
file (righe 1-6, la copia della migrazione da riga 50, `commit;`) NON si tocca.

PROBLEMA: le dieci condizioni «riga fuori tetto» sono scritte due volte (select (a) a righe 9-21, blocco do (b) a righe
30-42): cambiare una soglia obbliga a toccarle entrambe senza che nulla segnali la dimenticanza.

COSA FARE: un elenco solo, in una tabella temporanea che vive fino alla fine della transazione:
    -- (a) …commento come oggi…
    create temp table fuori_tetto on commit drop as
              select 'spaces_name_lunghezza'::text as vincolo, count(*) as righe, true as blocca from public.spaces where length(name) > 60
    union all select …le altre nove, con le STESSE condizioni di oggi (righe 10-19)…, true
    union all select 'persone con più di 50 spazi propri (non blocca)', count(*), false from (…come oggi righe 20-21…) t;

    select vincolo, righe as righe_fuori_tetto from fuori_tetto;

    -- (b) …commento come oggi (righe 23-25)…
    do $$
    declare v_fuori text;
    begin
        select string_agg(vincolo, ', ') into v_fuori from fuori_tetto where blocca and righe > 0;
        if v_fuori is not null then
            raise exception 'Righe già fuori tetto per i vincoli: % — nulla è stato cambiato. Accorcia quelle righe e rilancia lo script.', v_fuori;
        end if;
    end;
    $$;
Le condizioni si ricopiano identiche da quelle di oggi (non riscriverle). Aggiorna la riga 5 della testata solo se dice
qualcosa che non è più vero (oggi non serve).

NON TOCCARE: ogni altro file; la parte dalla riga 50 in giù di questo file.
BUDGET: nessuna astrazione nuova.

VERIFICA: confronta a occhio che i dieci predicati siano identici a quelli di prima (riportali nel VERIFICA come «10
predicati invariati», elencando i nomi), e che dalla riga `-- ====…` della testata della migrazione in giù il file sia
ancora identico a supabase/migrations/20261207010000_limiti_campi.sql (un diff, riportane l'esito). Nessuna build:
il file non entra nella soluzione. Nessun database.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE oppure BLOCKED.
