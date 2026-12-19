BRIEF B — cadenza «ogni due settimane» nei passaggi automatici (codice dell'app e test)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni: commenti e nomi in italiano, stile dei file vicini (Services/CalcoliPassaggi.cs, Services/PassaggiRepository.cs, Shared/PannelloPassaggio.razor). Repository G:\Sviluppo\Eton.

CONTESTO
Un passaggio automatico (Models/CardTransferRule.cs) oggi è mensile (day_of_month) o settimanale (weekday 1..7, ISO). Serve anche «ogni due settimane»: in Hype arrivano 175 € il 10/10, 24/10, 07/11, 21/11, 05/12 (sabati, a 14 giorni). Il database avrà una colonna nuova (la scrive un altro brief, in parallelo; tu NON tocchi supabase/ né docs/):
  card_transfer_rules.interval_weeks smallint not null default 1, valori 1 o 2; con cadence = 'mensile' vale sempre 1.
Il ritmo lo fissa starts_on: la prima occorrenza è il primo giorno >= StartsOn che cade nel weekday; poi ogni 7×N giorni.
Il periodo (chiave di idempotenza, CalcoliPassaggi.Periodo) resta il lunedì della settimana dell'occorrenza: con N=2 le occorrenze distano 14 giorni, quindi i periodi restano distinti.

FILE DA TOCCARE (solo questi)
1. Models/CardTransferRule.cs — proprietà nuova dopo Weekday:
     // Ogni quante settimane, per la cadenza settimanale: 1 o 2 (il ritmo parte da StartsOn). Per la mensile è sempre 1.
     [Column("interval_weeks")] public int IntervalWeeks { get; set; } = 1;
2. Services/CalcoliPassaggi.cs
   - Date(r, da, a), ramo settimanale (oggi righe 43-51): valida IntervalWeeks in 1..2 (ArgumentOutOfRangeException.ThrowIfLessThan/ThrowIfGreaterThan, come per il giorno). La prima data è calcolata da r.StartsOn (non da `da`): primo = StartsOn.Date.AddDays((giornoSettimana - GiornoIso(StartsOn) + 7) % 7); poi passo di 7 * IntervalWeeks giorni; si restituiscono solo le date >= da.Date e <= a.Date. Con IntervalWeeks = 1 il risultato deve restare identico a oggi (i test esistenti lo provano). Niente helper nuovo: il ciclo for esistente, con l'inizio e il passo cambiati e un `if (data >= da.Date)` o un salto iniziale.
   - Cadenza(r) (righe 114-123): con IntervalWeeks == 2 restituisce $"ogni due settimane, il {Giorni[giorno - 1]}" ("ogni due settimane, il sabato"); con 1 resta "ogni lunedì". Valida IntervalWeeks come in Date.
   - Il summary di Periodo e di Date: una frase che dica il ritmo dalla data di partenza.
3. Services/PassaggiRepository.cs
   - DatiPassaggio (riga 11): aggiungi in coda il parametro `int Settimane = 1` (default, così i call-site esistenti compilano); aggiorna il summary.
   - CreaAsync: IntervalWeeks = dati.Settimane. SalvaAsync: .Set(r => r.IntervalWeeks, dati.Settimane).
   - ControllaCadenza: mensile → anche dati.Settimane == 1; settimanale → anche dati.Settimane is 1 or 2.
4. Shared/PannelloPassaggio.razor
   - Il select «Ogni» (righe 84-90) ha tre opzioni: «Mese», «Settimana», «Due settimane». Tieni `cadenza` com'è (valori del database) e aggiungi un campo `private int settimane = 1;`. Il select si lega a un valore unico: usa una proprietà stringa privata `Ogni` con get/set che mappa "mensile" ↔ (Mensile, 1), "settimanale" ↔ (Settimanale, 1), "due-settimane" ↔ (Settimanale, 2); le option usano quei tre valori (le due esistenti restano `@CadenzaPassaggio.Mensile` e `@CadenzaPassaggio.Settimanale`, la nuova la stringa letterale "due-settimane" in una const privata). Il ramo `else` del giorno della settimana vale per entrambe le settimanali (resta com'è).
   - Sotto il select del giorno della settimana, solo quando settimane == 2: <p class="spiega">Il ritmo parte dalla data «A partire dal»: la prima volta è il primo @CalcoliPassaggi.Giorni[giornoSettimana - 1] da quel giorno.</p>
   - OnParametersSet (nuovo passaggio): settimane = 1. Carica(r): settimane = r.IntervalWeeks.
   - Salva: new DatiPassaggio(..., nota, mensile ? 1 : settimane).
   - Nessun CSS nuovo, nessuna classe nuova.
5. Eton.Tests/CalcoliPassaggiTests.cs — test nuovi (helper esistente Settimanale(...) a riga 40: aggiungi un parametro opzionale `int settimane = 1` che imposta IntervalWeeks, oppure un helper gemello di una riga; niente altro di nuovo).

TEST NUOVO: CalcoliPassaggiTests.Ogni_due_settimane_il_ritmo_parte_dalla_data_di_inizio — regola settimanale weekday 6 (sabato), IntervalWeeks 2, StartsOn 2026-12-05; Date(r, 2026-12-01, 2027-01-31) = [2026-12-05, 2026-12-19, 2027-01-02, 2027-01-16, 2027-01-30] (attraversa il cambio di mese e d'anno).
TEST NUOVO: CalcoliPassaggiTests.Ogni_due_settimane_da_una_data_successiva_mantiene_il_ritmo — stessa regola; Date(r, 2026-12-06, 2027-01-10) = [2026-12-19, 2027-01-02]; Date(r, 2026-12-12, 2026-12-18) = [] (il sabato 12/12 è fuori ritmo).
TEST NUOVO: CalcoliPassaggiTests.Ogni_due_settimane_con_inizio_fuori_dal_giorno_parte_dal_primo_giorno_utile — weekday 6, IntervalWeeks 2, StartsOn 2026-12-02 (mercoledì); Date(r, 2026-12-01, 2026-12-31) = [2026-12-05, 2026-12-19].
TEST NUOVO: CalcoliPassaggiTests.Ogni_due_settimane_non_genera_doppioni_rigenerando — regola fissa 175 da carta A a carta B, weekday 6, IntervalWeeks 2, StartsOn 2026-12-05; Dovuti(spazio, dati, 2027-01-05) dà 3 passaggi (05/12, 19/12, 02/01) con periodi tutti diversi (lunedì 30/11, 14/12, 28/12); poi con dati.Trasferimenti che contengono i trasferimenti di quei tre periodi (RuleId, RulePeriod) e MaterializedThrough = 2026-12-28, Dovuti(..., 2027-01-05) è vuoto, e Dovuti(..., 2027-01-16) dà solo 2027-01-16. Usa i costruttori/helper dei test esistenti del file per carte e dati.
TEST NUOVO: CalcoliPassaggiTests.Cadenza_ogni_due_settimane_dice_il_giorno — "ogni due settimane, il sabato".
Prima scrivi i test e lanciali sul codice di prima (giro di soli test: non compileranno, IntervalWeeks non esiste): ricopia nel VERIFICA una riga «test rosso  <nome>: <riga di errore del comando di test>» per ciascuno. Poi il codice di produzione, poi rilancia.

NON TOCCARE: supabase/, docs/, handoff/ (tranne leggere), Services/CalcoliSpese.cs, Services/CalcoliBudget.cs, Services/CalcoliFondo.cs, Services/CalcoliCarte.cs, Services/CarteRepository.cs, Shared/SchedaCarta.razor (usa già CalcoliPassaggi.Cadenza: nessuna modifica serve), gli altri test.

BUDGET: nessun tipo nuovo, nessun helper nuovo in produzione (la mappatura del select sta nella proprietà Ogni); al più 1 const privata nel pannello. Diff di produzione atteso < 60 righe.

SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun valore nuovo: solo una <option> in più nel select esistente e un <p class="spiega"> già usato nello stesso pannello (riga 135).
WCAG: 2.1 AA (il select resta dentro la sua <label class="campo">; il testo spiega è testo normale).

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Oggi la suite è 691 verdi.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE (oppure BLOCKED:).
