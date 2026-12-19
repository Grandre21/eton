---
id: cards-valore-e-allineamento-azzera-il-va-7cc90487
kind: pitfall
title: "cards_valore_e_allineamento: azzera il valore solo se kind cambia; i CHECK cards_valore_* non sono in LimitiCampi"
anchor: "file:supabase/migrations/20261219600000_investimenti_valore.sql"
anchor_hash: f9f563815d01ef58
commit: bc81523da25a644cae5b191ab514bf60d859ff22
created: 2026-12-19T12:37:59Z
updated: 2026-12-19T12:37:59Z
tags: ["fine-lavoro"]
---
Il trigger BEFORE UPDATE azzera market_value e market_value_on solo quando new.kind cambia rispetto a old.kind: i CHECK si valutano dopo i BEFORE, quindi un valore scritto su una carta che non è investimento (kind invariato) deve restare e farsi rifiutare dal CHECK, non essere azzerato in silenzio. aligned_at la scrive sempre il database (now()), mai il client. I vincoli cards_valore_* non hanno traduzione in LimitiCampi apposta: il test Ogni_vincolo_tradotto_esiste_nella_migrazione lega LimitiCampi alle migration, e il client valida prima; se si aggiunge la traduzione, aggiornare anche il test.
