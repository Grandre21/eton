---
id: richiudibile-legge-apertaallinizio-solo--3300941d
kind: pitfall
title: "Richiudibile legge ApertaAllInizio solo alla creazione: la @key della scheda del giorno forza la riapertura"
anchor: "file:Pages/Spese.razor"
anchor_hash: ce75e513509b995e
commit: eba2fa1222c77188862673d87fdb1b23d961c789
created: 2026-12-17T18:16:20Z
updated: 2026-12-17T18:16:20Z
tags: ["fine-lavoro"]
---
Le schede dei giorni usano Richiudibile, che applica ApertaAllInizio una volta sola. Per riaprire i giorni quando cambia un filtro o compare la spesa appena segnata, la @key della scheda porta (g.Giorno, filtri.Attivi, contieneNuova): toglierne un pezzo lascia le schede chiuse/aperte come prima. Nel dettaglio laterale, durante la rilettura del mese speseDelMese e vuoto: aggiornare spesaDelDettaglio solo a lettura finita, altrimenti la scheda si chiude/riapre e ruba il fuoco.
