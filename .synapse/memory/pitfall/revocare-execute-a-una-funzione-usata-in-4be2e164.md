---
id: revocare-execute-a-una-funzione-usata-in-4be2e164
kind: pitfall
title: "Revocare EXECUTE a una funzione usata in un CHECK rompe gli insert di service_role: serve il grant esplicito"
anchor: "file:supabase/migrations/20261217000000_revoca_anon.sql"
anchor_hash: 567c8359453e65f4
commit: 565f577c2eba9d4402b4600169739f576dee34c0
created: 2026-12-14T21:37:47Z
updated: 2026-12-14T21:37:47Z
tags: ["fine-lavoro"]
---
Postgres controlla EXECUTE anche quando la funzione è chiamata da un vincolo CHECK (provato). campi_entro_dimensione sta in collections_campo_dimensione, quindi dopo la revoca a PUBLIC/anon serve grant a authenticated e a service_role. Se ne aggiungi un'altra usata in un CHECK o in una policy RLS, dai il grant ai ruoli che scrivono. Le funzioni nuove nascono {postgres=X} per gli alter default privileges della stessa migration: ogni funzione chiamabile va concessa a mano.
