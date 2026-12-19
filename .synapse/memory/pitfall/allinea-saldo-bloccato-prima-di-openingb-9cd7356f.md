---
id: allinea-saldo-bloccato-prima-di-openingb-9cd7356f
kind: pitfall
title: "Allinea saldo: bloccato prima di OpeningBalanceOn; trasferimenti verso fuori (to_card_id null) solo manuali"
anchor: "file:Services/CalcoliCarte.cs"
anchor_hash: a32395e794bfdc2e
commit: 90a1eabf970bc26f7e9b91c4786bb1280a26a1be
created: 2026-12-19T01:09:47Z
updated: 2026-12-19T01:09:47Z
tags: ["fine-lavoro"]
---
MovimentiDi ignora i trasferimenti precedenti a OpeningBalanceOn, quindi SaldoAFineDi sarebbe sbagliato per date anteriori: MotivoAllineamentoBloccato le rifiuta. Il trasferimento «verso fuori» (CardTransfer.ToCardId null) è creato solo dall'allineamento: TrasferimentoGenerato.ToCardId resta Guid perché il vincolo card_transfers_regola_fra_carte vieta ai passaggi automatici di andare fuori. ProvaSaldo accetta saldi con segno e zero, a differenza di Denaro.Verifica. Migration 20261219300000 non eseguita in locale (Docker spento) al momento della chiusura.
