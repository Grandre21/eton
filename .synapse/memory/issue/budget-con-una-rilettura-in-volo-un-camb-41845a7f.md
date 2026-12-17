---
id: budget-con-una-rilettura-in-volo-un-camb-41845a7f
kind: issue
title: "Budget: con una rilettura in volo un cambio di spazio è scartato e le schede aperte non si chiudono"
anchor: "file:Pages/Budget.razor"
anchor_hash: e731008cd89bf2a2
commit: 4f554fa812cdcd78a72ad5f45c4168e109483129
created: 2026-12-17T17:27:34Z
updated: 2026-12-17T18:35:57Z
tags: ["fine-lavoro"]
retired: true
---
Residuo noto: con una rilettura in volo, un cambio di spazio è scartato da PaginaRegistro (inCaricamento) e il primo giro di Carica finisce senza azzerare lo stato. Le schede richiudibili si chiudono solo cambiando PaginaRegistro, che era fuori dal perimetro dell'unità 15. Leggi non azzera in testa (per non distruggere le schede aperte) salvo spazioLetto cambiato o lettura fallita.
