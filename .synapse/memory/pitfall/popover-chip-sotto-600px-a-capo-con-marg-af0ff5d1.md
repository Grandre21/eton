---
id: popover-chip-sotto-600px-a-capo-con-marg-af0ff5d1
kind: pitfall
title: "Popover chip sotto 600px: a capo con margin-right calc, non con flex-basis 100% + max-width"
anchor: "file:Shared/ChipFiltro.razor.css"
anchor_hash: 3fc81a33e3f1cce2
commit: db54b5def338ccbaba2e27b4d9fa99b697429323
created: 2026-12-18T18:58:01Z
updated: 2026-12-18T18:58:01Z
tags: ["fine-lavoro"]
---
Sotto 600px `.chip-box` è `display: contents` e `.popover` sta in flusso nella riga flex dei chip (relative, width min(320px,100%)). Per farlo andare a capo la larghezza esterna deve essere 100%, quindi `margin-right: calc(100% - min(320px,100%))`. La via `flex-basis: 100%` + `max-width` non funziona: max-width riduce la dimensione ipotetica e il popover resta sulla riga dei chip. Per lo stesso motivo `.chip-riga` in Pages/Spese.razor.css non ha più position: relative (non è più àncora). Non provato nel browser al momento della scrittura.
