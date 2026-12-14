---
id: anon-esegue-16-funzioni-di-public-per-i--8bd32cdb
kind: pitfall
title: "anon esegue 16 funzioni di public per i grant di default di Supabase, le migration vecchie non li revocano"
anchor: "file:supabase/migrations/20261214000000_accesso_assistente.sql"
anchor_hash: 7e4436644a1db46a
commit: 3dc69f91938e294715301048bc5b2092a2393ef9
created: 2026-12-14T19:35:02Z
updated: 2026-12-14T21:37:41Z
tags: ["fine-lavoro"]
retired: true
---
Supabase concede EXECUTE sulle funzioni di public a anon di default. Le migration precedenti non lo revocano, quindi anon può eseguire 16 funzioni (handle_* trigger, campi_entro_dimensione, 5 booleane). Una nuova funzione riservata va revocata a PUBLIC e concessa esplicitamente, come fa assistant_add_expense (solo anon, per scelta). Quando si controllano i permessi di anon, non fidarsi dell'assenza di GRANT nelle migration. Inoltre il DETAIL degli errori di vincolo su expenses mostra la riga rifiutata, quindi può esporre i valori inviati.
