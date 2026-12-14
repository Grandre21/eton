---
id: privilegiinserttests-lancia-su-ogni-gran-099f2f29
kind: pitfall
title: "PrivilegiInsertTests lancia su ogni grant/revoke non riconosciuto: nelle migration solo i pattern ammessi"
anchor: "file:Eton.Tests/PrivilegiInsertTests.cs"
anchor_hash: 95224c1b08c7a1f8
commit: 565f577c2eba9d4402b4600169739f576dee34c0
created: 2026-12-14T21:37:49Z
updated: 2026-12-14T21:37:49Z
tags: ["fine-lavoro"]
---
PatternNonPertinente lancia un'eccezione per ogni istruzione con grant/revoke che non riconosce, quindi una migration con SQL dinamico che contiene quelle parole fa fallire il test. Accetta `alter default privileges ... on functions` (pattern volutamente ristretto a `on functions`, non più largo). Un nuovo tipo di grant/revoke richiede di estendere il pattern in modo mirato.
