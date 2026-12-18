---
id: pagina-entra-fill-mode-both-forwards-ren-5be1ee14
kind: pitfall
title: ".pagina-entra: fill-mode both/forwards rende la pagina blocco contenitore dei position:fixed"
anchor: "file:wwwroot/css/app.css"
anchor_hash: 592f29bae8f6c60c
commit: d89a133514edcce0f5514f59dafe9a44684573ba
created: 2026-12-18T18:21:08Z
updated: 2026-12-18T18:21:08Z
tags: ["fine-lavoro"]
---
`.pagina-entra` (Layout/MainLayout.razor:56) avvolge @Body. Con `animation-fill-mode: both` o `forwards` il transform finale resta attivo a fine corsa, e l'elemento diventa blocco contenitore di ogni `position: fixed` discendente (dettaglio spesa, velo `.fuori` e popover dei chip): si posizionano sulla pagina, non sulla finestra. Per questo il fill-mode e `backwards`: a riposo il transform e none (misurato nel browser). Non rimettere both/forwards, e non aggiungere transform/filter/will-change permanenti a quel wrapper.
