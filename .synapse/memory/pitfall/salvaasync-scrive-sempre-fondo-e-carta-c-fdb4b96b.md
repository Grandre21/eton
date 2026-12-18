---
id: salvaasync-scrive-sempre-fondo-e-carta-c-fdb4b96b
kind: pitfall
title: "SalvaAsync scrive sempre fondo e carta: chi salva una spesa deve passare la carta che ha"
anchor: "file:Services/ExpenseRepository.cs"
anchor_hash: 14b1fb04fbf6e86a
commit: 477a131f792745f0cb6cb052b6d5cbac19a52adf
created: 2026-12-18T19:53:41Z
updated: 2026-12-18T19:53:41Z
tags: ["fine-lavoro"]
links: [{"type":"supersedes","to":"salvaasync-a-7-argomenti-non-tocca-card--b0abe82e"}]
---
Dopo l'unità 21 resta una sola SalvaAsync(..., Guid? fondo, Guid? carta), che scrive SEMPRE entrambi. Chi modifica una spesa (es. SpeseTabella, che passa nuova.CardId) deve ripassare la carta esistente, altrimenti la azzera.
Regola collegata: una spesa con card_id non può puntare a una carta collegata a un fondo (trigger expenses_carta_valida), o conterebbe due volte nel mese; PagataCon fa vincere il fondo sulla carta collegata.
