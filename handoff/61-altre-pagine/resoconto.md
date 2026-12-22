UNITÀ: 61 — ESITO: FATTO

Fatto per codice e test. **Nessuno ha ancora visto il risultato in un browser**: i passi sono in `SCOSTAMENTI`, «Prova nel browser».

TOCCATI: (dal `git diff --stat`, 49 files changed, 1701 insertions(+), 1033 deletions(-))
- Condivisi con la 60: `wwwroot/css/app.css` 237 righe (commit a763709); `Shared/TestataPagina.razor` 33, `ConfermaAzione.razor` 12 e `.css` −11, `Icona.razor` 14, `Disegno.razor` +23 e `.css` +22 (47db3a7)
- Navigazione, telefono, Home (11c1f87): `Shared/Navigazione.razor` 91 e `.css` 59, `StrisciaTelefono.razor` +13, `SelettoreSpazio.razor` 7, `InvitoPrimiPassi.razor.css` 4, `Layout/MainLayout.razor` +3, `Pages/Home.razor` 68 e `.css` 21
- Uscita (68ded3e): `Services/RicordiGuide.cs` +37, `AuthStateService.cs` 13, `Program.cs` +1, `Eton.Tests/RicordiGuideTests.cs` +81
- Note e collezioni (6ffcb11): `Pages/Notes.razor` 33 e `.css` +45, `NoteEdit.razor` 99 e `.css` +26, `Collections.razor` 43 e `.css` +51, `CollectionDetail.razor` 130 e `.css` +19, `CollectionEdit.razor` 155 e `.css` +8, `ItemEdit.razor` 145, `Shared/CampoInput.razor` 10, `RecensioniElemento.razor` 101, `Eton.Tests/PagineEditorTests.cs` 20
- Spazi, profilo, informativa (772012a): `Pages/Spaces.razor` 120 e `.css` 61, `SpaceDetail.razor` 204 e `.css` 40, `Profile.razor` 103 e `.css` 49, `Privacy.razor` 64 e `.css` 24, `Shared/SezioneAgenti.razor.css` 6, `NuovaChiaveAgente.razor.css` 2, `Eton.Tests/InformativaTests.cs` +32, `MessaggioInvitoTests.cs` 2
- Benvenuto (8a53210): `Pages/Benvenuto.razor` 17 e `.css` 242, `Shared/GrafoSpazio.razor` 4, `wwwroot/js/grafo-spazio.js` 129

REVIEW:

    review: 61 — brief 1-7 insieme
      bug-hunter      RILIEVI: 2
                      NON VERIFICABILE — per live-testing/ui-critic: in NoteEdit a tastiera aperta, scrivendo in fondo a una nota lunga, se il titolo resta a vista sotto la barra fissa di «Fatto» (`.corpo-nota` ha max-height alto-visibile − 190px in app.css) e se su iOS la barra resta dentro l'area visibile.
      conformity      RILIEVI: 7
                      NON VERIFICABILE — per live-testing/ui-critic: posizione della pastiglia «proprietario» nell'elenco membri; se il tasto «avanti» della tastiera Android sul titolo della nota fa qualcosa.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 5
                      NON VERIFICABILE — per live-testing: in `Shared/CampoInput.razor:31, 36, 45` il diff ha tolto lo spazio fra due attributi (`value="@Valore"@oninput="Cambia"`).
      test rosso      InformativaTests.L_informativa_nomina_cio_che_resta_nel_browser: Assert.Contains() Failure: Sub-string not found String:    "@page "/privacy" @layout VetrinaLayout In"··· Not found: "eton.profilo"
      test rosso      PagineEditorTests.Dopo_una_spunta_fallita_non_dice_che_non_c_e_niente_da_salvare: con un errore a schermo la frase non deve comparire
      test rosso      RicordiGuideTests: error CS0246: The type or namespace name 'RicordiGuide' could not be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
      checker         VERDETTI: fondati 9 (CF5 e CF6 con parti che non reggono) · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 3 · non confermati 0 · non verificabili 0
      checker         VERDETTI: risolti 8 · non risolti 0 · non verificabili 0

Un giro solo di revisori e una sola verifica delle correzioni, come chiesto. Le tre righe «NON VERIFICABILE» sono nei passi della prova; quella su `CampoInput` è anche corretta nel codice.

CONTRATTI:
- `Shared/TestataPagina.razor`: parametri nuovi facoltativi `Frase`, `Indietro`, `IndietroTesto`.
- `Shared/Disegno.razor`: `<Disegno Nome="nota" />`, `<Disegno Nome="collezione" />`; colori `--dis-a --dis-c --dis-d --dis-e --dis-l --dis-m --dis-tratto` nei tre aspetti.
- `wwwroot/css/app.css`: `.griglia-schede`, `.colonne`, `.dolce`; `.app-layout` largo 1120px.
- `Shared/StrisciaTelefono.razor`, montata da `Layout/MainLayout.razor`: selettore di spazio e Profilo su ogni pagina sotto 900px. Nessuna pagina li ripete.
- `Services/RicordiGuide.cs`: `public void Dimentica()`, chiamata da `AuthStateService.LogoutAsync()`.
- Dalla 59, senza modifiche: `body.con-tastiera`, `--alto-visibile`, `--tastiera`, `eton.aspetto`.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — il messaggio d'invito nominava una scheda che non c'è più — `+ "2. Apri la pagina Spazi e tocca «Entra con un codice».\n"`
  verificato: risolto — Pages/SpaceDetail.razor:472
- conformity CF1: fondato → corretto — lo stesso di BH1 — `<h2>Entra con un codice</h2>`
  verificato: risolto — Pages/SpaceDetail.razor:472
- bug-hunter BH2: fondato → corretto — con «Solo da provare» non si leggeva quanti elementi restano — `@if (mostrati.Count < elementi.Count)`
  verificato: risolto — Pages/CollectionDetail.razor:127
- conformity CF2: fondato → corretto — due pulsanti principali a elenco vuoto — `note.Count == 0 ? "" : "primario"`
  verificato: risolto — Pages/Notes.razor:16
- conformity CF3: fondato → corretto — «avanti» sul titolo non portava al testo — `if (!CampoInput.EInvio(e) || anteprima) return;`
  verificato: risolto — Pages/NoteEdit.razor:523
- conformity CF4: fondato → corretto — la voce corrente di «Altro» senza fondo — `background: var(--premi-tenue);`
  verificato: risolto — Shared/Navigazione.razor.css:43
- conformity CF6: fondato → corretto nella parte visibile (pastiglia «proprietario» spinta a destra); le regole senza usi in FUORI SCOPE — `.chi .nome { flex: 0 1 auto; }`
  verificato: risolto — Pages/SpaceDetail.razor.css:25
- conformity CF5: fondato → non corretto (sola pulizia) — `.dolce p { margin: 0; }`
- conformity CF7: fondato → non corretto (soli commenti), salvo quello di `CollectionDetail`, riscritto — `NoteEdit e RicorrenteEdit non hanno un foglio di stile proprio`
- backend-expert BE1: fondato → non corretto (sola leggibilità) — `private static readonly Voce[] VociTelefono = [Voci[0], Voci[3], Voci[1], Voci[2]];`
- backend-expert BE2: fondato → non corretto (sola pulizia dei test) — `private static string Radice()`
- backend-expert BE3: fondato → non corretto (sola leggibilità) — `private bool creando, entrando;`
- backend-expert BE4: fondato → non corretto (sola leggibilità) — `<TestataPagina Titolo="@(collezione is null ? TitoloSchermata : …`
- backend-expert BE5: fuori scope — `TIPO: progetto`, per l'utente: registrare una volta sola l'interfaccia JS in `Program.cs` invece di cinque conversioni uguali
Nessun rilievo infondato, quindi nessuna riprova a campione. Tre correzioni sono partite da me: «Fatto» secondario, spazio in `CampoInput`, altezza del testo con la tastiera aperta (tutte «risolto» nella verifica).

FUORI SCOPE:
- Pulizie: CF5, le regole senza usi di CF6 (`app.css`: `.vetrina-layout .etichetta-piccola`, `.intestazione h1`, `.riga-spazio .nome`, e `.riga-nota` segnalata dall'autore), CF7, BE1-BE4.
- `Microsoft.Extensions.Validation` 10.0.10 ha una vulnerabilità nota di gravità alta (avviso NU1903 della build, GHSA-rqwp-67g9-2w53). L'unità non tocca dipendenze: serve una decisione sull'aggiornamento.
- Le pagine spese mostrano ancora «In <spazio>» sotto il titolo, ora doppione della striscia sul telefono: file della 60.
- Dopo «Passa a questo» nella pagina di uno spazio il pulsante sparisce e il fuoco della tastiera si perde.
- Alla scadenza della sessione (non con «Esci») il browser tiene spazio, carta, profilo e segni delle guide: già in FUORI SCOPE della 58, passa da `SupabaseService` e non da `LogoutAsync`.
- La pagina approvata dà a ogni collezione anche la media nell'elenco: servirebbero dati nuovi. Dà al benvenuto un disegno proprio per aspetto: non fatto, c'è il grafo.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\mystifying-greider-839fab → test: 0 failed, 1193 passed, 0 skipped — 15.4s — root: G:/Sviluppo/Eton/.claude/worktrees/mystifying-greider-839fab

SCOSTAMENTI:
- `Program.cs` è fuori perimetro: una riga, la registrazione di `RicordiGuide`, che serve ad `AuthStateService`.
- Una riga di `Eton.Tests/MessaggioInvitoTests.cs` cambia ciò che il test pretende, perché è cambiato il nome della scheda. `Il_titolo_della_collezione_c_e_anche_durante_il_caricamento` ora cerca la testata comune, che rende l'h1.
- Gli 11 px della casella nel titolo: il mandato li dice di lato, il resoconto della 58 li misura in altezza. La casella ora sta nella colonna delle altre e fuori dal flusso: copre le due letture, da vedere.
- Sul telefono lo spazio si può cambiare da ogni pagina, anche mentre si scrive una nota nuova: la nota finisce nello spazio attivo al momento di salvare, quello mostrato in cima. Sul computer era già così.
- Altezza del testo di una nota con la tastiera aperta: 236 px in meno dell'area visibile, sommati dal CSS e non misurati.
- L'Invio nel titolo aspetta un attimo prima di spostare il fuoco, perché l'a capo non finisca nel testo: non provato in un browser.
- `mcp__synapse__diagnostics` dà «workspace error» per l'avviso NU1903: per la compilazione fa fede il test.
- Le note di memoria sono solo su questo PC e non entrano nel commit.
- Un primo commit «unita 61: esito» (9e5a89c) contiene il resoconto ancora «in corso», per una scrittura fallita: vale quello successivo.
- Nessun lavoro nuovo arrivato durante l'unità, nessuna domanda al capo.

**Prova nel browser** (con l'account di sviluppo). Ogni passo a 390 px e a 1280 px, prima in Colori; poi i passi 1, 3, 5, 8, 10, 12 e 14 anche in Luce e in Sera (Profilo, «Aspetto»). Sempre: niente scorrimento di lato, testi leggibili, nessuna riga fra le voci.
1. Home. A 390: in cima pillola con lo spazio in uso e tondo del Profilo, una volta sola; in basso Home, Spese, Note, Collezioni, Altro. A 1280: colonna a sinistra con Home, Note, Collezioni, Spese, Spazi, e niente striscia in cima.
2. A 390, «Altro»: si apre un foglio dal basso con Spazi, Profilo, Informativa sulla privacy, Segnala un problema. Tocca Spazi: la pagina cambia e il foglio si chiude. Riaprilo e ritocca Spazi: si chiude di nuovo, e Spazi ha il fondo colorato. «Segnala un problema» apre la posta. Esc e un tocco fuori lo chiudono.
3. Note. Schede colorate, una colonna a 390 e due a 1280; con meno di 6 note, sotto, disegno e frase. In uno spazio senza note: disegno, «Nessuna nota in questo spazio» e un solo pulsante pieno.
4. Apri una nota, non cambiare niente: «Non c'è niente da salvare». Metti il browser fuori rete, «Vedi la nota», tocca una casella: compare l'errore e **non** «Non c'è niente da salvare».
5. Nota con la riga `- # [ ] titolo` e la riga `- [ ] voce`: in «Vedi la nota» le due caselle sono in colonna, e i due testi partono alla stessa distanza dal bordo.
6. Su un telefono vero, nota lunga: tocca il testo. Barra in basso, striscia e «Scrivi / Vedi la nota» spariscono; in cima resta «Fatto»; titolo e testo si vedono insieme. Invio nel titolo porta al testo senza aggiungere una riga vuota, e la tastiera resta aperta. «Fatto» chiude la tastiera e dice «Salvata.».
7. Su un telefono vero, nome di uno spazio, nome di una collezione, un elemento e una recensione: col campo attivo, scorrendo, si raggiungono tutti i campi e il pulsante per salvare.
8. Collezioni: frase sotto il titolo, schede con l'emoji nel riquadro. Apri una collezione: «Collezioni» sopra il titolo riporta indietro; «Solo da provare» filtra e dice quanti elementi restano. Con voto al buio, i voti degli altri restano coperti finché non dai il tuo.
9. Modifica una collezione: nome, icona, voti e campi in schede; le frecce spostano i campi; «Elimina la collezione» sta in fondo e chiede conferma. In un elemento scrivi in un campo testo, uno numero e uno indirizzo, salva, riapri: i valori ci sono.
10. Spazi: a 1280 due colonne. «lo vedi ora» sullo spazio in uso, «Passa a questo» sugli altri: toccalo, e la scritta si sposta e cambia anche il selettore. Apri uno spazio condiviso: «Lo vedete in N.», la pastiglia «proprietario» è accanto al nome.
11. «Invita una persona»: il messaggio dice di toccare «Entra con un codice», e nella pagina Spazi la scheda si chiama così.
12. Profilo: foto o iniziale, nome ed email; «Esci» non è rosso, «Elimina l'account» sta sotto e chiede conferma (**non confermare**). Informativa: a schede, e in «Sul tuo dispositivo» si leggono `eton.profilo`, `eton.rotta-richiesta`, `eton.aspetto`.
13. Scegli Sera, chiudi la guida delle spese e i primi passi, poi «Esci». Strumenti del browser, memoria locale: `eton.aspetto` c'è, `eton.primi-passi` ed `eton.tutorial.…` no. La pagina di benvenuto resta in Sera.
14. Benvenuto, da fuori: archi, nodi e nomi del grafo si vedono anche in Luce e Colori; a 390 i nomi restano leggibili sopra gli archi; nessuna etichetta sopra i titoli; il pulsante a 390 è a tutta larghezza.
15. Da tastiera, a 1280: Tab e Maiusc+Tab su Spazi, Profilo e una nota: il fuoco si vede sempre e segue l'ordine sullo schermo. A 390 lo stesso, con «Altro» aperto.
16. Pagine spese, una conferma di eliminazione aperta: si presenta come prima (il foglio comune è cambiato).

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- La scheda per chi riceve un codice si chiama «Entra con un codice», come nella pagina approvata; prima era «Ho ricevuto un codice», scelto dall'unità 06 perché l'altro nome confondeva. Raccomandazione: tenere il nome approvato. Si annulla cambiando la frase in `Spaces.razor`, `SpaceDetail.razor` e nel test.
- Con la tastiera aperta la scelta «Scrivi / Vedi la nota» sparisce, per lasciare posto al testo. Raccomandazione: tenerla così. Si annulla togliendo una riga in `NoteEdit.razor.css`.
- «Elimina» nelle collezioni e negli elementi dice che cosa elimina («Elimina la collezione», «Elimina l'elemento»). Raccomandazione: tenere.

SEGNALAZIONI: nessuna nuova

NOTE: il-messaggio-d-invito-cita-per-nome-la-s-3081528a, lo-spazio-attivo-cambia-a-pagina-aperta--89ac8bce

COMMIT: a763709, 47db3a7, 11c1f87, 68ded3e, 6ffcb11, 772012a, 8a53210, 2451aa1 su `SYS/mystifying-greider-839fab`

COMPLETATO 8a53210
