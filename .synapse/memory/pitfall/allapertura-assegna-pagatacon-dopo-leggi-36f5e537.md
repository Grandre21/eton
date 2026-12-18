---
id: allapertura-assegna-pagatacon-dopo-leggi-36f5e537
kind: pitfall
title: "AllApertura: assegna pagataCon dopo LeggiPagateConAsync, che lo azzera in modo sincrono"
anchor: "file:Shared/PannelloSpesa.razor"
anchor_hash: c0c8d8eda8de0af6
commit: 477a131f792745f0cb6cb052b6d5cbac19a52adf
created: 2026-12-18T19:53:43Z
updated: 2026-12-18T19:53:43Z
tags: ["fine-lavoro"]
links: [{"type":"supersedes","to":"allapertura-assegna-il-fondo-preselezion-a4766012"}]
---
In PannelloSpesa.AllApertura la preselezione di pagataCon (SegnaSpesa.Apri con fondo o carta) va assegnata DOPO `_ = LeggiPagateConAsync();`: prima del primo await quel metodo azzera pagataCon se lo spazio cambia, e la preselezione andrebbe persa. Dopo la lettura la scelta resta solo se la voce è ancora nell'elenco. Poi RiallineaCategoria().
