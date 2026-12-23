# Brief 1 — solo test (giro rosso)
Leggi prima `brief-comune.md` (vincoli). Tocchi solo `Eton.Tests/`. **Nessun file di produzione.**

TEST NUOVO: `PagineEditorTests.Dopo_una_spunta_fallita_non_dice_che_non_c_e_niente_da_salvare`
In `Eton.Tests/PagineEditorTests.cs`, con gli aiuti già presenti (`Imposta`, `Rendi`, `HaTesto`; modello: il test alle righe ~245-275 su `FraseNotaVuota`). Una `NoteEdit` di una nota esistente caricata, mia, non cambiata, con `errore` valorizzato: la pagina non contiene «Non c'è niente da salvare: non hai ancora cambiato niente.». Nello stesso test, prima, senza `errore` la frase c'è (così il test prova che la pagina è davvero resa in quello stato). Il difetto sta in `Pages/NoteEdit.razor`, ramo `else if (conflitto is null && avviso is null && !Cambiata && persa is null)`.

TEST NUOVO: `InformativaTests.L_informativa_nomina_cio_che_resta_nel_browser` (file nuovo `Eton.Tests/InformativaTests.cs`)
Legge `Pages/Privacy.razor` da disco (radice trovata come `Radice()` in `Eton.Tests/AspettiTests.cs`), toglie i commenti `@* *@`, e controlla che il testo VISIBILE contenga: `eton.profilo`, `eton.rotta-richiesta`, `eton.aspetto`; e che non contenga più «il segno delle guide che hai già visto o chiuso» fra ciò che resta dopo «Esci».

TEST NUOVO: `RicordiGuideTests` — scrivilo, ma in `C:\Users\Andre!\AppData\Local\Temp\claude\3146c3f61e070b9c\3d3a4f88-c614-402d-bdec-65da017b1d13\scratchpad\RicordiGuideTests.cs`, NON nel progetto: usa una classe che non esiste ancora e fermerebbe gli altri due. Lo sposta la sessione.
Contratto: `public class RicordiGuide(IJSInProcessRuntime js)` in `Eton.Services` con `public void Dimentica()`, che scorre `localStorage.key(i)` (via `js.Invoke<string?>("localStorage.key", i)`) da 0 fino a null, raccoglie `eton.primi-passi` e tutte le chiavi che cominciano per `eton.tutorial.`, poi le toglie con `localStorage.removeItem`; un'eccezione di JS non esce mai. Test, con un `IJSInProcessRuntime` finto appoggiato a una lista ordinata di chiavi:
- `All_uscita_spariscono_i_segni_delle_guide`: con `eton.tutorial.spese-tabella`, `eton.tutorial.altra`, `eton.primi-passi`, `eton.aspetto`, `eton.spazio`, `altro` restano solo `eton.aspetto`, `eton.spazio`, `altro` (le due chiavi tutorial sono vicine: prova che togliere durante lo scorrimento non ne salta una).
- `Se_il_browser_rifiuta_l_uscita_prosegue`: il finto lancia `JSException`, `Dimentica()` non lancia.
- `L_uscita_dimentica_le_guide`: test sul sorgente di `Services/AuthStateService.cs`: dentro `LogoutAsync` c'è la chiamata a `_guide.Dimentica()` dopo `SignOutAsync`.

Verifica: `mcp__synapse__diagnostics` sui due file del progetto. I test li lancia la sessione, quindi in VERIFICA scrivi solo che cosa ti aspetti fallisca e perché.
