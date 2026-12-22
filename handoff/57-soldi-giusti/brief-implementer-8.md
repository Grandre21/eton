# Brief 8 — due test sul pannello «Allinea tutto» (giro di soli test)

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
FILE: `Eton.Tests/PagineEditorTests.cs`. NON TOCCARE: ogni altro file, il codice di produzione compreso.
TEST NUOVO: `In_Allinea_tutto_un_saldo_iniziale_futuro_dice_di_saltare_il_passo`
TEST NUOVO: `In_Allinea_tutto_il_saldo_vero_viene_prima_della_scelta`

Oggi devono FALLIRE tutti e due: il fix è nel brief 9. Non adattarli al codice di oggi.

Il pannello `Shared/PannelloAllineaTutto.razor` si rende con gli aiuti che il file ha già: `Imposta`, `Rendi`, `HaTesto` (`Eton.Tests/PagineEditorTests.cs:54-125`).
Un solo helper privato nuovo, usato dai due test, che costruisce il pannello sul passo di una carta:
- parametri: le carte (`Card[]`) e la carta del passo;
- `dati = new DatiCarte([.. carte], [], [], [])` (`Services/CalcoliCarte.cs:9`), `voci = CalcoliCarte.Elenco(spazio, dati)`;
- imposta `Dati`, `Voci`, `Aperto` = true, e il campo privato `passi` (`Shared/PannelloAllineaTutto.razor:225`) = `new List<(Guid Chiave, string Nome, bool Investimento)> { (carta.Id, carta.Name, false) }`.
Le carte si costruiscono come in `Eton.Tests/CalcoliCarteTests.cs:15-22` (stesso `SpaceId`; `Kind` = `TipoCarta.Pagamento` per la carta, `TipoCarta.Risparmio` con `ParentId` per il salvadanaio).

1. Saldo iniziale futuro: carta di pagamento con un salvadanaio il cui `OpeningBalanceOn` è `DateTime.Today.AddDays(10)`; passo = il salvadanaio. Asserzioni: c'è il testo
   «potrai farlo da quel giorno», c'è «salta questo passo», NON c'è «scegli quel giorno».
2. Ordine: carta di pagamento con un salvadanaio (tutti e due con `OpeningBalanceOn` passato); passo = la carta. Asserzione: l'indice del primo frame che porta il testo «Saldo vero» (Text o
   Markup) è minore dell'indice del frame `Component` con `ComponentType == typeof(BancaComprende)`; tutti e due devono esistere.

Budget: nessun tipo nuovo, un helper privato.

verifica: `mcp__synapse__diagnostics` sul file. Build e test NON li lanci: li lancia la sessione. Nessun git che scriva.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
