---
id: salvaasync-a-7-argomenti-non-tocca-card--b0abe82e
kind: pitfall
title: "SalvaAsync a 7 argomenti non tocca card_id: SpeseTabella lo usa, l'overload a 8 scrive sempre carta e fondo"
anchor: "file:Services/ExpenseRepository.cs"
anchor_hash: e16dd427203cb616
commit: 4fd692b676080be9b88bafc4ed05119655e67284
created: 2026-12-18T19:11:18Z
updated: 2026-12-18T19:54:58Z
tags: ["fine-lavoro"]
retired: true
---
Pages/SpeseTabella.razor (circa righe 562 e 639) salva con la firma a 7 argomenti, che lascia card_id invariato (salvo se c'è un fondo, che lo azzera). L'overload a 8 scrive sempre carta e fondo. Non cambiare la firma corta per scrivere card_id, o la modifica di cella toglie la carta. Unione delle firme rimandata all'unità 21.
Regola collegata: una spesa con card_id non può puntare a una carta collegata a un fondo (trigger expenses_carta_valida), altrimenti conterebbe due volte nel mese.
