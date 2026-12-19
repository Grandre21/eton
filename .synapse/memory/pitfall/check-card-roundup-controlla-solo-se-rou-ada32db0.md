---
id: check-card-roundup-controlla-solo-se-rou-ada32db0
kind: pitfall
title: "check_card_roundup controlla solo se roundup_to_id cambia: il client riscrive sempre la colonna"
anchor: "file:supabase/migrations/20261219500000_spiccioli.sql"
anchor_hash: 9cec63a1cb256c26
commit: 393c2762d2222c4555724800d1d99938aca2efe8
created: 2026-12-19T12:10:28Z
updated: 2026-12-19T12:10:28Z
tags: ["fine-lavoro"]
links: [{"type":"see","to":"trigger-before-update-su-cards-non-rimet-ecad02db"}]
---
CarteRepository.AggiornaAsync scrive sempre roundup_to_id, anche invariato. Il trigger check_card_roundup (migration 20261219500000_spiccioli.sql) quindi valida solo quando il valore cambia, altrimenti un collegamento a una sezione poi archiviata o spostata bloccherebbe ogni modifica della carta. Conseguenza voluta: nel database può restare un collegamento ormai non valido; il client lo tratta come «nessuna» (CalcoliCarte.DomandaSpiccioli rivalida parent, spazio e archiviazione). Lato UI PannelloCarta, se la persona non tocca il select, riscrive il valore letto e non quello mostrato («Nessuna»), per non cancellare scelte altrui dopo un Conflitto.
