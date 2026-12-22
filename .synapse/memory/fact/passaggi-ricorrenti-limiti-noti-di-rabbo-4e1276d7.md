---
id: passaggi-ricorrenti-limiti-noti-di-rabbo-4e1276d7
kind: fact
title: "Passaggi ricorrenti: limiti noti di rabbocco e di regola ferma (carta archiviata)"
anchor: "file:Services/CalcoliPassaggi.cs"
anchor_hash: 0b1a02eeb3284c2b
commit: a24f9d06edf1c49a6d4205e7f3304f825efe256b
created: 2026-12-19T00:09:54Z
updated: 2026-12-22T00:16:52Z
tags: ["fine-lavoro"]
retired: true
---
Il rabbocco usa SaldoPrimaDi (esclude il giorno) + i passaggi automatici del giorno (calcolati o gia scritti con RuleId): un trasferimento manuale, o di regola cancellata (RuleId null), dello stesso giorno NON conta. Una regola ferma (carta archiviata) non avanza il watermark: alla riattivazione genera tutti i periodi arretrati. In CarteRepository le regole si leggono PRIMA dei trasferimenti (un watermark avanzato implica trasferimenti gia visibili). Il trigger check_card_transfer_rule e solo su insert (le carte non sono nel grant di update); la policy card_transfers_insert_regola e RESTRICTIVE in AND con card_transfers_insert di carte.sql, che non si ricrea.
