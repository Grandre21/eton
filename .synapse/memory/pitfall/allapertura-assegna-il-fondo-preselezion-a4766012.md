---
id: allapertura-assegna-il-fondo-preselezion-a4766012
kind: pitfall
title: "AllApertura: assegna il fondo preselezionato dopo LeggiFondiAsync, che azzera fondoScelto in modo sincrono"
anchor: "file:Shared/PannelloSpesa.razor"
anchor_hash: c622c878e43ab85c
commit: 4f554fa812cdcd78a72ad5f45c4168e109483129
created: 2026-12-17T17:27:32Z
updated: 2026-12-18T19:54:58Z
tags: ["fine-lavoro"]
retired: true
---
In PannelloSpesa.AllApertura, la preselezione di fondoScelto (SegnaSpesa.Apri con Guid? fondo) va assegnata DOPO `_ = LeggiFondiAsync();`: quel metodo azzera fondoScelto in modo sincrono prima del primo await quando lo spazio cambia, e la preselezione andrebbe persa. Poi chiamare RiallineaCategoria().
