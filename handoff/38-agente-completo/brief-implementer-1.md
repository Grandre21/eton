# Brief 1 — giro di soli test

Radice: `G:\Sviluppo\Eton\.unita\38-agente-completo`. Leggi per intero `handoff/38-agente-completo/contratto.md`: è la verità sul
comportamento. La migration ancora NON lo rispetta: i test nascono rossi, ed è voluto. Non toccare nessun file di produzione.
PROGETTO: nessuno (convenzioni: i file omologhi citati qui sotto).

## Parte A — `Eton.Tests/ApiAgenteTests.cs` e `Eton.Tests/IstruzioniAgenteTests.cs`
TEST NUOVO: `ApiAgenteTests.I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto` — aggiorna le righe `InlineData` di
`agent_add_movement` e `agent_create_recurring` e aggiungine una per `agent_create_savings` e una per `agent_create_transfer_rule`.
TEST NUOVO: `ApiAgenteTests.Le_funzioni_concesse_ad_anon_e_ad_authenticated_sono_quelle_del_contratto` — le funzioni di `anon` sono otto (ordine
ordinale); correggi anche il commento sopra («sei»).
TEST NUOVO: `ApiAgenteTests.Le_cadenze_delle_ricorrenti_sono_quelle_dell_app` — un `[Fact]`: i valori che `agent_create_recurring` ammette per la
cadenza (nel corpo della funzione, l'elenco della forma `not in (1, 2, 3, 6, 12)`) sono uguali, in ordine, ai valori delle
`<option value="N">` numeriche nel `<select @bind="ogniMesi"` di `Pages/RicorrenteEdit.razor` (righe 250-263; l'opzione `@ogniMesi` non è
numerica e non conta). Verifica che ogni regex trovi qualcosa, come fa `Le_categorie_fisse_…` con `corpo.Success`.
TEST NUOVO: `IstruzioniAgenteTests.Ogni_esempio_ha_i_parametri_della_funzione` — il numero atteso di sezioni passa da 6 a 8.
Budget: nessun helper nuovo, nessun altro test. Una regex sugli `args` che si ferma alla prima `)` va bene: i default del contratto non
hanno parentesi.
Non compilare e non lanciare i test: lo fa la sessione.

## Parte B — `handoff/35-api-agente/verifica-api-agente.sql`
È uno script di prove che gira in una transazione con rollback; le sue convenzioni stanno in testa al file (righe 1-15) e valgono: ASCII
senza accenti, ogni blocco `do $$` col suo `exception when others`, `pg_temp.reg('<numero> <descrizione>', <condizione>, <visto>)`, le funzioni
dell'agente chiamate col ruolo `anon`. Leggilo per intero prima di cambiarlo.

Aggiorna ciò che il contratto cambia:
- 09: otto funzioni e «negate 8 su 8»; 10: firme nuove e gli array (otto, tre, sei; rinomina le variabili di conseguenza); 11 se elenca le
  funzioni; 13: anche le due nuove senza permesso (13a, 13b: sette righe e sette azioni; 13c); 14a: dieci campi, con `passaggi`; 15: anche
  `passaggi` vuoto; 28b: diciassette funzioni.
- 16a e ogni prova che oggi si aspetta `card_id` null da una spesa senza carta: in S1 la principale `c1` è usabile, quindi una spesa su
  Ristoranti (budget con carta `c8` archiviata) o su Casa finisce su `c1`, e una su Altro sulla `c2` del suo budget. 16a deve anche controllare il
  campo `carta` della risposta (id e nome `Principale`).
- 27: i conteggi delle voci create cambiano con le prove nuove fatte con la chiave `all`; per le prove nuove usa di preferenza spazi e chiavi
  nuovi, così i conteggi vecchi restano. La chiave `new` di a8 ha già venti carte create in 23e-g.

Aggiungi (numeri nuovi, dal 30 in poi, prima della sezione STRUTTURA o dove stanno bene; crea gli utenti finti che servono con lo stesso schema di
id, e le loro chiavi con `pg_temp.nuova_chiave`):
- 30, carta di una spesa: budget del mese della data con carta usabile; budget chiuso il mese scorso, con spesa datata nel mese scorso (usa la
  data `v_mese - 1` solo se è entro 31 giorni da oggi, lo è sempre) e la stessa categoria oggi (va sulla principale); budget con la carta
  archiviata → principale; principale collegata a un fondo → nessuna carta; spazio senza carte → nessuna; `p_no_card` vero → nessuna anche col
  budget; `p_no_card` vero più `p_card_id` → rifiutata, senza campo `carta`; `p_no_card` null → come false; entrata → nessuna carta, `carta` null; carta-fondo
  esplicita → `fund_id` e `carta` con id e nome della carta-fondo; `gia_registrata` riporta la stessa `carta`; dopo aver cancellato la spesa
  `carta` è null; una spesa di un altro spazio non cambia mai la scelta.
- 31, `agent_create_savings`: creata (tipo, madre, saldo, data, autore, non principale); `gia_presente` con maiuscole diverse; stesso nome sotto un'altra
  carta → creata; madre inesistente, di un altro spazio, archiviata, salvadanaio, con fondo, null → rifiutate; nome vuoto e di 41 caratteri, saldo NaN,
  tre decimali, sopra il milione, data del 1999 → rifiutati; il ventunesimo salvadanaio attivo dello spazio → rifiutato; righe di registro.
- 32, `agent_create_transfer_rule`: mensile con i valori di partenza (fisso, da oggi, interval_weeks 1, nota null, autore il titolare); settimanale
  ogni due settimane; rabbocco verso un salvadanaio; da un salvadanaio alla sua madre; dalla carta-fondo a una normale; `gia_presente` con importo diverso;
  stesse carte con altro giorno → creata. Rifiutati, uno per caso: carte uguali; partenza e arrivo inesistenti, archiviati, di un altro spazio;
  arrivo con fondo; investimento da una parte e dall'altra; da un salvadanaio a una carta che non è la madre; importi 0, 10000.01, NaN, tre decimali; modo e
  cadenza sconosciuti; mensile senza giorno, col giorno 32, con weekday, con interval_weeks 2; settimanale senza giorno, con giorno 8, con day_of_month, con
  interval_weeks 3; inizio ieri e oltre un anno; nota di 151 caratteri e con un a capo. Nessuna riga nata dai rifiuti.
- 33, `agent_create_recurring`: le cadenze 2, 3, 6 e 12 create con `every_months` giusto; null → 1; 0, 4, 13 rifiutate; inizio futuro salvato in
  `starts_on`; inizio ieri e oltre un anno rifiutati.
- 34, `agent_context` dopo 31 e 32: i salvadanai con `carta_madre_id`, i passaggi coi campi del contratto e nessun altro, nessun importo (usa importi
  riconoscibili, per esempio 8123.45 e 731.29) né nota (usa un testo riconoscibile); un passaggio con una carta archiviata dopo non compare.
- 35, tetto comune: una chiave che ha già creato 40 configurazioni è rifiutata anche per salvadanaio e passaggio (la chiave `c40` a prova 26 finita:
  le serve una carta scritta da postgres).
Una chiave ha 200 chiamate al giorno e 40 creazioni; una persona al massimo 5 chiavi attive.

Consegna: `FATTO / DEVIAZIONI / VERIFICA / NOTE`. In `VERIFICA` di' cosa hai riletto; il rosso lo ricopia la sessione.
