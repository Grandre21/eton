---
id: upsert-di-postgrest-4-4-0-ignora-le-colo-9c839821
kind: pitfall
title: "Upsert di Postgrest 4.4.0 ignora le colonne IgnoreOnUpdate: i passaggi generati usano un modello di sola scrittura"
anchor: "file:Services/PassaggiRepository.cs"
anchor_hash: 399a5640c2a64ff7
commit: a24f9d06edf1c49a6d4205e7f3304f825efe256b
created: 2026-12-19T00:09:52Z
updated: 2026-12-19T00:09:52Z
tags: ["fine-lavoro"]
---
CardTransfer ha RuleId/RulePeriod ignoreOnInsert+Update (cosi i trasferimenti manuali funzionano anche prima dello script SQL di produzione). Ma Upsert di Supabase.Postgrest 4.4.0 scarta le colonne IgnoreOnUpdate, quindi rule_id/rule_period non verrebbero scritti: la generazione usa il modello interno TrasferimentoGenerato (stesso schema di OccorrenzaRicorrente in ExpenseRepository). Non riunificare i due modelli. L'unicita (rule_id, rule_period) in DB rende idempotente la generazione.
