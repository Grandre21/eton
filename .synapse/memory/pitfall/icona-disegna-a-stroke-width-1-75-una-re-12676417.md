---
id: icona-disegna-a-stroke-width-1-75-una-re-12676417
kind: pitfall
title: "Icona disegna a stroke-width 1.75: una regola CSS sull'svg vince sull'attributo, per .avvertenza serve 2"
anchor: "file:wwwroot/css/app.css"
anchor_hash: 5a0ae8e3c23962a7
commit: c3c9d5ab898a51e7bc402fc5a907f905447934e9
created: 2026-12-17T18:36:17Z
updated: 2026-12-17T18:36:17Z
tags: ["fine-lavoro"]
---
Il componente Icona imposta lo spessore del tratto come attributo SVG (1.75). Una proprietà CSS batte sempre l'attributo di presentazione, quindi `.avvertenza svg { stroke-width: 2 }` in app.css è ciò che dà lo spessore all'icona "avviso" in Budget e Home (prima era un SVG in linea a 2). Non togliere la regola credendola ridondante: l'icona tornerebbe a 1.75.
