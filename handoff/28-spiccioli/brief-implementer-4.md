# Brief 4 — correzioni al codice C# degli spiccioli (unità 28)

PROGETTO: come brief-implementer-1.md (leggilo per il contesto: stesse regole, stessa SPECIFICA-UI, WCAG 2.1 AA). File da toccare, solo questi: `Shared/PannelloCarta.razor`, `Shared/PannelloSpesa.razor`, `Services/CalcoliCarte.cs`, `Eton.Tests/CalcoliCarteTests.cs`. Nessun altro file.

## 1. PannelloCarta: «Spiccioli verso» si scrive solo se la persona l'ha cambiato (bug-hunter BH1)
Oggi dopo un Conflitto `spiccioli = SpiccioliDi(nuova)` cerca fra le `Sezioni` ancora vecchie, mostra «Nessuna» e il salvataggio successivo azzera la scelta di un'altra persona. Stesso effetto, più in piccolo, per un collegamento a una sezione archiviata: oggi qualunque salvataggio (anche una rinomina) lo azzera.
- campo nuovo `private string spiccioliCaricato = "";` assegnato **insieme** a `spiccioli` in `OnParametersSet` e nel ramo Conflitto (stesso valore).
- in `Aggiorna`: `var spiccioliToccato = spiccioli != spiccioliCaricato;` e il valore da scrivere è `Guid? spiccioliScelti = IsSezione ? null : spiccioliToccato ? (Guid.TryParse(spiccioli, out var g) ? g : null) : corrente.SpiccioliVerso;`. La condizione di scrittura usa `spiccioliScelti != corrente.SpiccioliVerso` com'è (con la persona che non tocca il select diventa falsa, salvo la conversione a sezione, che azzera come oggi).
- commento di una riga sul perché (il select mostra «Nessuna» anche per un valore che non riconosce: scriverlo senza che la persona l'abbia scelto cancellerebbe una scelta altrui o una sezione solo archiviata).
- dopo una scrittura riuscita `corrente` cambia: se il pannello resta aperto (non succede: `Esegui` chiude), nessun ritocco necessario.

## 2. PannelloSpesa: semplificazioni (backend-expert BE1, BE2, BE4; conformity CF3, CF4)
- **Un solo indicatore di fuoco**: togli `mettiFuocoSi`; tieni un solo `mettiFuoco` (rinomina `mettiFuocoImporto`) e in `OnAfterRenderAsync` `await (domanda is null ? campoImporto : pulsanteSi).FocusAsync();`. In `Salva`: nel ramo default resta solo `domanda = new(...)`; il `finally` torna `if (Stato.Aperto) mettiFuoco = true;`. In `MettiSpiccioli`, `finally`: `if (domanda is not null) mettiFuoco = true;`.
- **Via `NoSpiccioli`**: il pulsante «No» chiama `ChiudiSeLibero` (che con la domanda aperta fa già `ChiudiDomanda(d.Spesa)`).
- **Via il ramo di `SuCambiato`** «chiuso da fuori con la domanda aperta»: nessun chiamante lo raggiunge (Stato.Chiudi è chiamato solo da questo componente, sempre dopo aver azzerato `domanda`). `SuCambiato` torna com'era prima del diff (`AllApertura(); StateHasChanged();`).
- **Messaggio del rifiuto delle regole** (ramo `CalcoliCarte.RifiutoDelleRegole`): `"La spesa è segnata, gli spiccioli no: la carta o la sezione non si possono più usare (archiviata o spostata). Scegli «No», poi controlla «Spiccioli verso» da «Gestisci» della carta."`

## 3. CalcoliCarte: la regola dell'importo scritta una volta (conformity CF2, backend-expert BE3)
`private static bool InCentesimi(decimal importo) => importo > 0 && importo * 100m == decimal.Truncate(importo * 100m);` usato da `Spiccioli` (`if (!InCentesimi(importo)) throw …`) e da `DomandaSpiccioli` (`if (!InCentesimi(importo)) return null;`). Contratti invariati.

## 4. Test con importi come stringhe (conformity CF1)
Nei due Theory di `Spiccioli` gli importi passano come stringhe (`[InlineData("1.10", "0.90")]`…) letti con `decimal.Parse(x, CultureInfo.InvariantCulture)`, come la convenzione di `Eton.Tests/DenaroTests.cs:32-45` (stringhe). Stessi casi.

## Verifica
`mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__test` (oggi 712 verdi; devono restare 712). `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`; solo se il tool synapse fallisce, `SYNAPSE_DOWN=1`, detto nel resoconto. Budget: nessun tipo nuovo, un solo metodo privato nuovo (`InCentesimi`), un campo nuovo (`spiccioliCaricato`), uno in meno (`mettiFuocoSi`).
