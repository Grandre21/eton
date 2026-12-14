---
id: ogni-nuova-propriet-di-expense-va-aggiun-462b9412
kind: pitfall
title: "Ogni nuova proprietà di Expense va aggiunta a TabellaSpese.Copia, o la modifica di cella la azzera"
anchor: "file:Services/TabellaSpese.cs"
anchor_hash: 2b4b94fdf8d658ac
commit: bf8e41d9c95fffbb956f577bb7ea060df53a585f
created: 2026-12-14T20:37:57Z
updated: 2026-12-14T20:37:57Z
tags: ["fine-lavoro"]
---
TabellaSpese.Copia ricostruisce l'Expense a mano: una proprietà non copiata torna al default al salvataggio di una cella. È successo con FundId (ogni modifica di cella staccava la spesa dal fondo); ora c'è un test. Aggiungendo campi a Expense, aggiornare anche Copia e il suo test.
