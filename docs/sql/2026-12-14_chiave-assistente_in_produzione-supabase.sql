-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)
-- NON LANCIARE ORA: serve prima la migration 20261214000000_accesso_assistente.sql, che l'utente lancerà solo quando l'assistente saprà filtrare le notifiche.
--
-- Cosa fa: crea una chiave per l'assistente esterno (Muse), legata a UNA persona e al suo spazio
-- Personale, valida 90 giorni. Con quella chiave l'assistente può soltanto creare spese in
-- quello spazio, a nome di quella persona.
--
-- Prima di lanciarlo: sostituisci 'METTI-QUI-LA-EMAIL' (una sola riga, qui sotto, nella prima
-- parte della query) con l'email con cui la persona entra in Eton, lasciando gli apici.
-- Se l'email non corrisponde a nessun account la query restituisce zero righe e non crea nulla.
--
-- Si lancia così com'è con Run: il risultato è una riga sola con la chiave; copiala subito.
-- Lo script è una sola istruzione, quindi è atomico: o crea la chiave e la mostra, o non crea nulla.
-- Se manca la migration la query si ferma con l'errore «relation "public.assistant_keys" does
-- not exist» e non crea nulla: prima va lanciata la migration.
--
-- IL SEGRETO COMPARE UNA VOLTA SOLA, nella colonna «segreto» del risultato: copialo subito e
-- consegnalo all'assistente. Non si può recuperare: nel database resta soltanto la sua impronta
-- (sha256), non il segreto. Se lo perdi, revoca la chiave e creane un'altra rilanciando lo script.
--
-- Revocare una chiave ed elencare quelle attive: vedi in fondo (righe commentate; per usarle si
-- incollano in una query nuova). Revocare è immediato.
-- Ogni lancio crea una chiave NUOVA: lanciarlo due volte crea due chiavi, entrambe valide.

-- Il segreto si genera dentro la query e serve due volte (impronta salvata e colonna mostrata):
-- Postgres lo calcola una sola volta, perché la funzione è volatile.
with persona as (
    select u.id as user_id, s.id as space_id
      from auth.users u
      join public.spaces s on s.owner_id = u.id and s.is_personal
     where lower(u.email) = lower('METTI-QUI-LA-EMAIL')
),
segreto as (
    select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as valore
),
nuova as (
    insert into public.assistant_keys (user_id, space_id, key_hash, label)
    select p.user_id, p.space_id, extensions.digest(s.valore, 'sha256'), 'Assistente'
      from persona p cross join segreto s
    returning id, expires_at
)
select s.valore as segreto, n.id as id_chiave, n.expires_at as scade_il
  from nuova n cross join segreto s;

-- ---------------------------------------------------------------------------------------
-- Le due query qui sotto sono commentate: per usarle incollale in una query NUOVA,
-- togliendo i due trattini iniziali.
--
-- Per revocare una chiave:
-- update public.assistant_keys set revoked_at = now() where id = '<id della chiave>';
--
-- Per vedere le chiavi attive:
-- select k.id, k.label, u.email, k.created_at, k.expires_at, k.revoked_at
--   from public.assistant_keys k join auth.users u on u.id = k.user_id
--  where k.revoked_at is null and k.expires_at > now()
--  order by k.created_at desc;
