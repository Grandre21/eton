---
id: spesetabella-ha-un-flag-rileggo-gemello--7b3390c9
kind: issue
title: "SpeseTabella ha un flag rileggo gemello di rileggendo (PaginaRegistro) e l'unico override di ScartaCambioSpazio"
anchor: "file:Pages/SpeseTabella.razor"
anchor_hash: 9454ab5ab9d85069
commit: c3c9d5ab898a51e7bc402fc5a907f905447934e9
created: 2026-12-17T18:36:19Z
updated: 2026-12-17T18:36:19Z
tags: ["fine-lavoro"]
---
Dopo l'unità 17 la rilettura in coda sta in Shared/PaginaRegistro.cs (rileggendo, RileggiInCoda). SpeseTabella.razor mantiene un proprio `rileggo` duplicato e rimanda al blocco «ScartaCambioSpazio:» in Spese.razor (riga ~327): non è stato unificato perché fuori perimetro. Il nuovo ramo di SuCambioSpazio (Carica in volo + pagina già caricata → scheletro) vale anche per SpeseTabella. Da unificare in un'unità dedicata.
