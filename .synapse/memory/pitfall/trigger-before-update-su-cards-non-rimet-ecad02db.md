---
id: trigger-before-update-su-cards-non-rimet-ecad02db
kind: pitfall
title: "Trigger BEFORE UPDATE su cards: non rimettere a old le colonne con FK on delete set null"
anchor: "file:supabase/migrations/20261218000000_carte.sql"
anchor_hash: e20b22d47caf41d9
commit: 4fd692b676080be9b88bafc4ed05119655e67284
created: 2026-12-18T19:11:16Z
updated: 2026-12-18T19:11:16Z
tags: ["fine-lavoro"]
---
L'azione referenziale (set null su created_by e fund_id) passa dal trigger BEFORE UPDATE di handle_card_update: se il trigger ripristina old.created_by o old.fund_id, annulla il set null e lascia riferimenti pendenti. Quelle colonne sono già protette dal grant di colonna, quindi non vanno resettate. Il pattern di handle_category_budget_update lo ripristina senza danno solo perché lì created_by è cascade: non copiarlo alla cieca.
Inoltre la carta principale si cambia con un solo UPDATE: il trigger toglie la vecchia nello stesso statement (UPDATE annidato, non provato su database; migration non applicata, Docker spento).
