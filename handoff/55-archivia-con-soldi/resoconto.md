UNITÀ: 55 — ESITO: FATTO

TOCCATI:
- `Eton.Tests/CalcoliCarteTests.cs` → +56/−0
- `Eton.Tests/CalcoliPassaggiTests.cs` → +40/−0
- `Pages/Budget.razor` → +14/−3
- `Services/CalcoliCarte.cs` → +26/−1
- `Services/CalcoliPassaggi.cs` → +18/−0
- `Shared/PannelloCarta.razor` → +6/−2
- `Shared/VotoInput.razor.css` → +2/−0 (nuovo)

REVIEW:

```
review: 1+2+3 — archiviare con soldi
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: l'aspetto reale di «Nessun voto» disabilitato sia da spento sia con la classe `accesa`. `.pastiglia.accesa` imposta bordo, sfondo e colore, e `opacity: .5` si somma. Il testo da leggere va confermato a vista.
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: la resa di `.pastiglia:disabled` in Shared\VotoInput.razor.css (opacità e cursore del pulsante «Nessun voto» spento)
  test rosso      Archiviando_con_dei_soldi_dentro_l_avviso_dice_quanto_e_come_non_perderli: Eton.Tests/CalcoliCarteTests.cs:1188:26  error CS0117: 'CalcoliCarte' does not contain a definition for 'AvvisoSaldoArchiviando' [Eton.Tests]
  test rosso      Senza_soldi_o_gia_archiviata_l_avviso_del_saldo_non_c_e: Eton.Tests/CalcoliCarteTests.cs:1228:34  error CS0117: 'CalcoliCarte' does not contain a definition for 'AvvisoSaldoArchiviando' [Eton.Tests]
  test rosso      Eliminando_la_conferma_dice_quanti_passaggi_automatici_spariscono: Eton.Tests/CalcoliPassaggiTests.cs:628:29  error CS0117: 'CalcoliPassaggi' does not contain a definition for 'AvvisoEliminazione' [Eton.Tests]
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0
  checker         VERDETTI: risolti 4 · non risolti 0 · non verificabili 0
  ui-critic       non lanciato — §7 al capo (GATE del mandato)
```

CONTRATTI: il mandato non ne fissa. Firme nuove:
- `public static string? AvvisoSaldoArchiviando(Guid cartaId, IReadOnlyList<VoceCarta> elenco)` — `Services/CalcoliCarte.cs:327`
- `public static HashSet<Guid> Famiglia(Guid cartaId, DatiCarte dati)` — `Services/CalcoliCarte.cs:120`
- `public static string? AvvisoEliminazione(Guid cartaId, DatiCarte dati)` — `Services/CalcoliPassaggi.cs:220`
- `[Parameter] public string? PassaggiPersi { get; set; }` — `Shared/PannelloCarta.razor:182`

ADJUDICA:
- conformity CC1: fondato → corretto — la famiglia (carta più sezioni) era calcolata in due punti — `var famiglia = CalcoliCarte.Famiglia(cartaId, dati);` — verificato: risolto — Services/CalcoliCarte.cs:120-121
- conformity CC2: fondato → corretto — `Array.Empty<string>()` dove il progetto usa `[]` — `if (cartaInGestione is not { } c || datiCarte is not { } dati) return [];` — verificato: risolto — Pages/Budget.razor (AvvisiArchiviazione)
- backend-expert BE1: fondato → corretto — espressione annidata difficile da leggere, ora getter con uscita anticipata — `return CalcoliCarte.AvvisoSaldoArchiviando(c.Id, voci) is { } saldo ? [saldo, .. avvisi] : avvisi;` — verificato: risolto — Pages/Budget.razor (AvvisiArchiviazione)
- backend-expert BE2: fondato → corretto — condizioni e testo del suggerimento ripetuti — `return dove is null ? testo : $"{testo} Se vuoi continuare a contarlo, trasferiscilo prima {dove}.";` — verificato: risolto — Services/CalcoliCarte.cs:329-342

FUORI SCOPE: nessuno

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\55-archivia-con-soldi` → `test: 0 failed, 1058 passed, 0 skipped` (lanciato dopo l'ultima modifica ai sorgenti)

SCOSTAMENTI:
- M25, cifra dell'investimento: nel totale entra il versato, non il valore segnato (`TotaleSaldi` in `Pages/Budget.razor` somma `VoceCarta.Saldo`), quindi la frase dice «Il versato è di …».
- M25, saldo negativo: la frase c'è, col segno, ma senza il suggerimento di trasferire. Il suggerimento manca anche se non c'è un'altra carta attiva.
- M25: il `checker` nota che una carta con una sola sezione attiva e nessun'altra carta avrebbe il suggerimento «in un'altra carta». Non si vede: con sezioni attive l'archiviazione è bloccata e il pannello non mostra gli avvisi (`Shared/PannelloCarta.razor:121`).
- M26, cosa succede davvero: con almeno un passaggio automatico `delete_card` nasconde la carta e la regola resta nel database, ma nessuna scheda la mostra più e non genera più nulla. Per chi usa l'app è sparita, e la frase dice questo. Si contano anche i passaggi delle sezioni della carta, non quelli con un capo già eliminato. Se la lettura dei passaggi fallisce la frase manca.
- M27: valori presi da `.btn:disabled` dell'app (opacità .5, cursore normale), non dalla guida visiva (riga 178: .55 e cursore vietato), perché il mandato chiede quelli già in uso. Acceso e disabilitato resta blu, ma attenuato.
- I test rossi li ha lanciati la sessione e non l'`implementer`, perché il mandato riserva la build alla sessione. Uscita: `C:/Users/Andre!/AppData/Local/Synapse/raw/20261222-074835-723-test-300bfc74.log`.
- Le correzioni del brief 3 le ha verificate il `checker` insieme alla suite; i quattro revisori non sono ripartiti.
- Ramo non pushato: il mandato non lo chiede.
- NON VERIFICABILE, da provare nel browser (§7 al capo):
  1. «Gestisci» di una carta, un salvadanaio e un investimento con un valore segnato diverso dal versato: con saldo positivo la frase dice la cifra e suggerisce il trasferimento; con saldo negativo solo la cifra; con saldo zero niente.
  2. L'unica carta dello spazio, con dei soldi: frase senza suggerimento.
  3. Carta con sezioni attive (archiviazione bloccata) e carta già archiviata da riattivare: nessuna frase sul saldo.
  4. Archiviando, il saldo totale scende proprio della cifra detta.
  5. Conferma di eliminazione con 0, 1 e 2 passaggi automatici, su un salvadanaio e su una carta con sezioni.
  6. «Nessun voto» disabilitato (durante il salvataggio, o con l'elemento sparito), acceso e non acceso: si vede spento, si legge ancora, il cursore non è la mano. Da attivo è come prima.
  7. Tastiera (Tab e Maiusc+Tab) nel pannello «Gestisci» e nella schermata del voto.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Con saldo negativo il pannello dice quanto esce dal totale ma non suggerisce niente. Raccomandazione: tenerlo così, un debito non si «trasferisce». Per annullare: togliere `saldo > 0` in `AvvisoSaldoArchiviando`.

SEGNALAZIONI: nessuna

NOTE: nessuna — i due fatti emersi (delete_card che nasconde la carta lasciando la regola di passaggio nel database; TotaleSaldi che somma il versato per gli investimenti) sono già scritti nei summary di AvvisoEliminazione e AvvisoSaldoArchiviando.

COMMIT: a267dd64f50a0c91294f51d4cc6c6605ef5f4b61
