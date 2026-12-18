---
id: nelle-migration-non-usare-il-cast-regpro-37b67001
kind: pitfall
title: "Nelle migration non usare il cast ::regprocedure su funzioni che in produzione possono mancare: usa to_regprocedure()"
anchor: "file:supabase/migrations/20261218000000_carte.sql"
anchor_hash: 86a1d36e0a367d23
commit: 7b8fbb230af5dee8b9646f9ddcec558b93fc5123
created: 2026-12-18T20:13:26Z
updated: 2026-12-18T20:13:26Z
tags: ["fine-lavoro"]
---
public.assistant_add_expense (Muse) esiste in locale ma NON in produzione (lo script di Muse non e' stato lanciato). Un cast `'...'::regprocedure` a un nome inesistente fallisce con 42883 e annulla la migration; `to_regprocedure()` restituisce null. La guardia finale della migration carte usa percio' `p.oid is distinct from to_regprocedure(...)`. La prova locale passava solo perche' il locale ha la funzione: per simulare la produzione, in un solo psql: `begin; drop function ...; <migration>; rollback;`. 20261217000000_revoca_anon.sql riga ~251 usa ancora il cast ma crea la funzione prima, quindi regge.
