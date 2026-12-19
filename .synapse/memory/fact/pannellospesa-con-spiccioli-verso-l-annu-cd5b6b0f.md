---
id: pannellospesa-con-spiccioli-verso-l-annu-cd5b6b0f
kind: fact
title: "PannelloSpesa: con «Spiccioli verso» l'annuncio Segnata parte solo dopo la risposta alla domanda"
anchor: "file:Shared/PannelloSpesa.razor"
anchor_hash: 2ea54b80529e6831
commit: 393c2762d2222c4555724800d1d99938aca2efe8
created: 2026-12-19T12:10:30Z
updated: 2026-12-19T12:10:30Z
tags: ["fine-lavoro"]
---
Dopo il salvataggio di una spesa con carta che ha «Spiccioli verso» il pannello resta aperto con la domanda. L'annuncio Segnata viene ritardato alla risposta perché il gestore SuSegnata di Spese.razor può navigare ai budget e chiuderebbe il pannello con la domanda ancora aperta. Chi cambia l'ordine rischia di far sparire la domanda.
