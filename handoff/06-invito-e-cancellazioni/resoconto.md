UNITÀ: 06 — ESITO: FATTO

COSA CAMBIA PER CHI USA L'APP:
- Spazi: accanto a ogni spazio condiviso di cui sei proprietario c'è «Invita una persona», che apre la pagina dello spazio con l'invito già aperto. La scheda «Entra con un codice» si chiama «Ho ricevuto un codice» («Scrivi il codice che ti ha mandato chi ti ha invitato.»); aiuto e testo di «Crea uno spazio» rimandano a «Invita una persona».
- Pagina dello spazio (proprietario): in cima il tasto «Invita una persona» apre la scheda del codice, con «Invia l'invito» (apre la condivisione del telefono — WhatsApp, messaggi, email — con il messaggio già scritto: nome dello spazio, indirizzo di Eton, «tocca «Ho ricevuto un codice»», il codice), «Copia» (solo il codice) e «Cambia codice». Se il browser non ha la condivisione, il messaggio viene copiato e la pagina lo dice; se non riesce nemmeno la copia, dice di mandare il codice a mano. Da chiusa la scheda non mostra il codice.
- «Rimuovi» un membro chiede conferma: «Togliendo X dallo spazio non vedrà più niente di quello che contiene, e il codice invito cambierà. Quello che ha scritto resta.»
- «Elimina lo spazio» sta in fondo, in una zona propria con filetto, e a conferma armata dice cosa si perde (note, collezioni con i voti, spese, budget, ricorrenti, per tutti i membri; non si annulla).
- Nota: «Elimina la nota» non sta più accanto a «Salva» e «Chiudi»: è in fondo, in una zona propria, con la frase «Eliminando la nota perdi tutto il suo testo, anche per gli altri membri dello spazio. Non si può annullare.»
- Ricorrente e piano a rate: «Termina» (per un piano «Ferma il piano») ed «Elimina» stanno ciascuno in una zona propria sotto «Salva», con titolo, spiegazione e la frase di conferma (non si riattiva / sparisce con tutte le impostazioni).
- Benvenuto: «codice di otto caratteri» (era «sei»).
- Intatti: il codice d'invito e il suo funzionamento (visibile al solo proprietario), tutte le cancellazioni, «Esci dallo spazio», e ogni altro uso del pulsante di conferma (Spesa, Budget, Collezione, Elemento, Profilo, Tabella spese, Recensioni) che rende come prima.

TOCCATI:
Eton.Tests/MessaggioInvitoTests.cs (nuovo) → +35/−0
Pages/Benvenuto.razor → +2/−2
Pages/NoteEdit.razor → +12/−8
Pages/RicorrenteEdit.razor → +37/−36
Pages/SpaceDetail.razor → +133/−52
Pages/SpaceDetail.razor.css (nuovo) → +5/−0
Pages/Spaces.razor → +13/−5
Pages/Spaces.razor.css (nuovo) → +7/−0
Shared/ConfermaAzione.razor → +45/−9
Shared/ConfermaAzione.razor.css (nuovo) → +36/−0
supabase/verifica-rls.sql → +8/−0
wwwroot/js/condividi.js (nuovo) → +28/−0
handoff/06-invito-e-cancellazioni/brief-implementer-1.md, -2.md, -3.md (nuovi)

REVIEW:
review: brief-implementer-1 — zona delle cancellazioni: ConfermaAzione, NoteEdit, RicorrenteEdit
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: in NoteEdit il div `.azioni` (Salva/Chiudi) non è più l'ultimo figlio, quindi prende `margin-bottom: var(--s5)`. La sezione sotto ha `margin-top: var(--s5)`. Lo stacco totale è 24px solo se i due margini collassano nel contenitore di pagina, cosa che non ho potuto controllare.
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: NoteEdit: la `<div class="azioni">` di Salva/Chiudi non è più `:last-child`, quindi prende `margin-bottom: var(--s5)` da `.azioni:not(:last-child)` (app.css:991). Lo stacco sopra la zona può diventare 24px o 48px a seconda che i margini collassino nel contenitore.
                  NON VERIFICABILE — per live-testing/ui-critic: RicorrenteEdit: le frasi informative («Concluso il…», «Non si può eliminare…») restano fuori da qualunque zona o `.scheda`, sotto «Salva». Se bastano come stacco visivo dal filetto lo dice solo la resa.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: (a) in RicorrenteEdit i `<p class="testo-tenue">` informativi («Concluso il…», «Terminata il…», «Non si può eliminare: …», righe 289/293/312) ora stanno fuori da ogni section, senza titolo né filetto: subito sotto la fila di «Salva», oppure in coda alla zona «Termina» dove sembrano appartenerle; (b) due zone impilate (Termina + Elimina) ciascuna con filetto e 24px; (c) a pulsante armato Spiegazione e Perdita di «Termina» ripetono la stessa frase («da domani non segna più …») una sopra l'altra; (d) testo: `Perdita="Eliminandola sparisce…"` (RicorrenteEdit:308) sotto il titolo «Elimina il piano» è al femminile.
  checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 3 · non verificabili 0
review: brief-implementer-2 — invito, pagina dello spazio, Spazi, Benvenuto, verifica-rls
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing: l'attivazione utente di navigator.share dopo il giro .NET→JS (`await modulo.InvokeAsync` è la prima await di InviaInvito, quindi la chiamata JS parte in modo sincrono nel gestore del click). Non ho potuto provarlo su Safari iOS e Chrome Android reali. Verificare anche in resa il `flex-wrap` di `.membro` con il riquadro `.conferma-perdita` armato a 360px.
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: l'aspetto reale a 360px della riga `li.con-invito` (nome dello spazio più «Invita una persona» compatto) e della `.campo` che va a capo con codice e tre pulsanti. Il riquadro di conferma di «Rimuovi» dentro `.membro` col wrap non l'ho verificato.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: (1) SpaceDetail, «Rimuovi» armato dentro `li.membro` con `flex-wrap`: il riquadro `.conferma-perdita` (flex-basis 100%) e i due pulsanti finiscono su righe sotto il nome, da vedere a 360px come si allineano con `.azione-distruttiva`; (2) scheda invito aperta: due `btn primario` visibili insieme («Invita una persona» sopra, «Invia l'invito» dentro) con etichette quasi uguali, e la riga codice + tre pulsanti che va a capo; (3) Spaces: «Invita una persona» in `btn compatto` con `white-space: nowrap` accanto al nome dello spazio su 360px, quanto spazio resta al nome e alle pastiglie.
  test rosso      MessaggioInvitoTests: Eton.Tests/MessaggioInvitoTests.cs:12:33  error CS0117: 'SpaceDetail' does not contain a definition for 'MessaggioInvito' [Eton.Tests]
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0
  checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
review: brief-implementer-3 — correzioni BE1 CF1 BH2 BH1-2 BH2-2 e due testi di RicorrenteEdit
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 5 files changed, 23 insertions(+), 12 deletions(-)
  backend-expert  non lanciato — 5 files changed, 23 insertions(+), 12 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
  live-testing    non lanciato — il §7 spetta alla sessione con l'utente (GATE del mandato)
  ui-critic       non lanciato — il §7 spetta alla sessione con l'utente; per la tabella §7 è dovuto (riga 3: .razor.css nuovi e metro SPECIFICA-UI) — 12 files changed, 361 insertions(+), 112 deletions(-)

CONTRATTI:
- Codice d'invito: usato come da mandato, senza modifiche: `Repository.CodiceInvitoAsync(Id)` (Pages/SpaceDetail.razor, CodiceONullaAsync) e `Repository.CambiaCodiceAsync(Id)` (CambiaCodice); la scheda e i tasti d'invito si mostrano solo a `sonoProprietario && !spazio.IsPersonal` (SpaceDetail) e `!s.IsPersonal && s.OwnerId == mioId` (Spaces).
- Shared/ConfermaAzione.razor:56-58 (nuovi, facoltativi, default null):
      [Parameter] public string? Titolo { get; set; }
      [Parameter] public string? Spiegazione { get; set; }
      [Parameter] public string? Perdita { get; set; }
  Senza i tre parametri il markup reso è quello di prima (verificato da bug-hunter brief 1 sul sorgente); unica differenza l'attributo di scope CSS sui pulsanti (v. ADJUDICA BH1). L'unità 05 (SpesaEdit) può usarli o no, senza cambiare nulla.
- Pages/SpaceDetail.razor:163 `[SupplyParameterFromQuery(Name = "invita")] public int? Invita { get; set; }` — `spaces/{id}?invita=1` apre la scheda dell'invito.
- Pages/SpaceDetail.razor:426 `public static string MessaggioInvito(string nomeSpazio, string codice, string indirizzo)`.
- wwwroot/js/condividi.js:12 `export async function condividi(titolo, testo)` → "condiviso" | "annullato" | "copiato" | "fallito".

ADJUDICA:
- bug-hunter BH1: infondato — l'attributo di scope b-xxxx che il foglio nuovo aggiunge ai pulsanti non cambia né resa né comportamento (nessun selettore o test dipende dalla sua assenza; 14 componenti lo hanno già); il vincolo del capo era non cambiare ciò che SpesaEdit rende — `.conferma-perdita[b-wqjv5k9mcy] {` (obj/.../ConfermaAzione.razor.rz.scp.css:25)
- bug-hunter BH2: fondato → corretto — la frase del riquadro usava il titolo digitato e non salvato, e a conferma armata ogni tasto cambiava un role="alert" — `Perdita="@($"Eliminando «{TitoloSchermata}» perdi tutto il suo testo, …")"`
  verificato: risolto — Pages/NoteEdit.razor:136 `Perdita="Eliminando la nota perdi tutto il suo testo, anche per gli altri membri dello spazio. Non si può annullare." />`
- conformity CF1: fondato → corretto (solo il commento; la duplicazione col Profilo è fuori scope: Profile.razor fuori perimetro) — il foglio nuovo non diceva perché non usa --errore-bordo/--errore-sfondo — `border: 1px solid rgba(255, 155, 155, .35);`
  verificato: risolto — Shared/ConfermaAzione.razor.css:25-26 `/* Valori del «Riquadro di conferma distruttiva» di docs/direzione-visiva.md (sezione 1): --errore-bordo/--errore-sfondo di app.css sono colori diversi e non si usano qui. */`
- backend-expert BE1: fondato → corretto — il commento del componente diceva che un parametro stringa per l'avviso armato era genericità inutile, e il diff lo aggiungeva — `Avvertenza è un RenderFragment, non una stringa: … genericità pagata da chi non ne ha bisogno.`
  verificato: risolto — Shared/ConfermaAzione.razor:24 `Due canali per l'avviso del ramo armato, e non sono doppioni. Perdita (stringa) è il «Riquadro di conferma`
- backend-expert BE2: fuori scope — il Profilo potrebbe usare `Perdita` e togliere il suo `.conferma-elimina` duplicato, ma Pages/Profile.razor(.css) è fuori perimetro — `<p class="conferma-elimina" role="alert">Eliminando l'account cancelli per sempre …</p>`
- bug-hunter BH1-2: fondato → corretto — InviaInvito senza guardia `generazione`: un esito tardivo scriveva l'avviso sullo spazio nuovo — `var esito = await modulo.InvokeAsync<string>("condividi", …);`
  verificato: risolto — Pages/SpaceDetail.razor:454,469,479 `var mia = generazione;` · `if (mia != generazione) return;`
- bug-hunter BH2-2: fondato → corretto — «Invia l'invito» attivo durante la condivisione: un secondo tocco cadeva nel ripiego della copia e la pagina diceva «Qui la condivisione non si apre» a foglio aperto — `<button type="button" class="btn primario" @onclick="InviaInvito" disabled="@occupato">Invia l'invito</button>`
  verificato: risolto — Pages/SpaceDetail.razor:83 `disabled="@(occupato || invioInCorso)"`, :465 `invioInCorso = true;`, :483 `finally { invioInCorso = false; }`
- conformity CF1-2: fuori scope — README.md:7 dice ancora «codice di sei caratteri»; README fuori perimetro — `vede; gli spazi condivisi si creano e si aprono agli altri con un codice di sei caratteri, e da`
Corretti anche, su note NON VERIFICABILE di backend-expert (brief 1, punti c e d), due testi di RicorrenteEdit: la Perdita di «Termina» non ripete più la Spiegazione (:285) e quella di «Elimina» non è più al femminile sotto «Elimina il piano» (:308). Su nota di backend-expert (brief 2, punto 2): «Invita una persona» è primario solo a scheda chiusa (:70), così a scheda aperta il primario è «Invia l'invito».
Campione sugli infondati: BH1 — riaperto da me sul brief e sulla citazione del checker (il file scoped esiste ed è l'unica differenza): confermato infondato per il vincolo del capo.
Rilievi di sicurezza aperti da me: nessuno (threat-hunter 0 in tutti e tre i giri).

FUORI SCOPE:
- README.md:7 dice «codice di sei caratteri» (il codice ne ha 8): da correggere in un'unità che possa toccare il README.
- Pages/Profile.razor potrebbe usare il parametro `Perdita` di ConfermaAzione e togliere da Profile.razor.css il blocco `.conferma-elimina`, oggi duplicato in Shared/ConfermaAzione.razor.css (la zona `.zona-elimina` invece resta sua: ha margine e un errore in mezzo).
- Se un browser non risolvesse mai `navigator.share`, «Invia l'invito» resterebbe spento fino al ricaricamento (caso limite segnalato da bug-hunter giro 3, non verificato).

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni → build: succeeded — 0 errors, 0 warnings — 3.4s — root: G:/Sviluppo/Eton/.unita/06-invito-e-cancellazioni
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni → test: 0 failed, 490 passed, 0 skipped — 5.9s — root: G:/Sviluppo/Eton/.unita/06-invito-e-cancellazioni

SCOSTAMENTI:
- Perimetro allargato dal capo: Shared/ConfermaAzione.razor.css (nuovo) e Pages/Spaces.razor.css (nuovo). Domanda inviata 2026-12-07 poco prima delle 01:06 (ora d'invio non registrata), risposta di ETON COORD 01 ricevuta alle 01:06 circa: «sì a entrambi» — ConfermaAzione con i parametri facoltativi Titolo, Spiegazione, Perdita e senza di essi resa invariata (l'unità 05 lavora su SpesaEdit; dimostrarlo con un test o con la review: dimostrato dalla review di bug-hunter, perché il progetto non ha una libreria per testare il markup dei componenti e aggiungerla sarebbe una dipendenza); Spaces.razor.css con il tasto fratello del link, solo per gli spazi propri, verso spaces/{id}?invita=1.
- Pages/Benvenuto.razor.css, nel perimetro, non è stato toccato: non serviva.
- La conferma con frase di «Rimuovi» c'è nella riga del membro e non «in fondo»: nell'app, a differenza del prototipo, «Rimuovi» non sta accanto a «Copia» ma nell'elenco dei membri, dove nessun «Salva» è vicino.
- Nella scheda dell'invito il codice si vede solo dopo aver toccato «Invita una persona» (prima era sempre a schermo per il proprietario).
- §7 non eseguito qui: lo fa la sessione con l'utente (GATE del mandato). Da provare, oltre alle righe NON VERIFICABILE del tracciato: Spazi a 360px (riga con «Invita una persona»), pagina dello spazio (apertura con ?invita=1, «Invia l'invito» su un telefono vero e su desktop senza condivisione, «Copia», «Rimuovi» armato, zona «Elimina lo spazio»), Nota (zona in fondo, stacco da «Salva»), Ricorrente e piano (due zone impilate, testi informativi), Benvenuto (otto caratteri); scenario tastiera per ogni schermata. ui-critic è dovuto (tabella §7 riga 3). L'attivazione utente di navigator.share dopo il giro .NET→JS si vede solo su un telefono.
- La query della sezione 19 di verifica-rls.sql non è stata eseguita: la lancia l'utente, con lo script intero sul Supabase locale; elenca anche le chiavi esterne interne dello schema auth.
- Il giro 3 (correzioni) non ha conformity né backend-expert: il suo diff è sotto le 30 righe (tabella §3).

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il codice d'invito nella pagina dello spazio si vede solo aprendo «Invita una persona», non più sempre. Raccomandazione: tenerlo, è ciò che chiede la voce 3 («dentro»).
- «Ferma il piano» come etichetta del pulsante per i piani a rate (le ricorrenti tengono «Termina»). Raccomandazione: tenerlo, è la parola dell'analisi.
- Il messaggio d'invito: «Ti invito nello spazio «X» su Eton. 1. Apri <indirizzo> ed entra con Google. 2. Apri la pagina Spazi e tocca «Ho ricevuto un codice». 3. Scrivi questo codice: XXXXXXXX». Raccomandazione: tenerlo; si cambia in Pages/SpaceDetail.razor, MessaggioInvito, e nel suo test.
- «Invita una persona» primario solo a scheda chiusa. Raccomandazione: tenerlo (un primario per vista).

SEGNALAZIONI: nessuna

COMMIT: 11d071b99df01994bd97960599db7799c82cb657
