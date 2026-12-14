---
id: una-spesa-con-fund-id-non-conta-nel-mese-971d6d4e
kind: fact
title: "Una spesa con fund_id non conta nel mese, a prescindere da is_fund (predicato ContaNelMese)"
anchor: "file:Services/CalcoliSpese.cs"
anchor_hash: 704d844f85968d08
commit: bf8e41d9c95fffbb956f577bb7ea060df53a585f
created: 2026-12-14T20:37:59Z
updated: 2026-12-14T20:37:59Z
tags: ["fine-lavoro"]
---
Le spese pagate da un fondo (fund_id valorizzato) sono escluse dal conteggio mensile tramite ContaNelMese: il costo è già contato con la ricarica del fondo. La regola vale per fund_id, non per is_fund della ricorrente. La FK expenses.fund_id è on delete set null (con no action bloccava delete_my_account quando un altro membro aveva spese sul fondo).
