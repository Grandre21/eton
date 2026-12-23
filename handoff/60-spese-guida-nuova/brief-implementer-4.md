# Brief 4 — Ogni mese, impostazioni delle spese, categorie
Leggi prima `brief-comune.md` in questa cartella.
FILE: `Pages/Ricorrenti.razor(.css)`, `Pages/RicorrenteEdit.razor` (e `.css` se c'è), `Pages/Categorie.razor` (e `.css`), NUOVI `Pages/SpeseImpostazioni.razor(.css)`, `Shared/Icona.razor` (solo casi nuovi),
test legati a questi file.
PAGINA: CSS 147-389; Ogni mese 1381-1400; impostazioni 1403-1450; categorie 2561-2578; modulo di una voce da 2585 (fino alla fine di quel modulo).

1. **Ricorrenti** → testata «Ogni mese» con le due azioni del comune, `<NavigazioneSpese Attiva="expenses/recurring" />`, frase «Lo scrivi una volta, e nel giorno giusto lo segna Eton.», «Come funziona» (richiudibile), «Aggiungi una voce».
   Voci raggruppate come nella pagina: il giorno fa da titolo («Da segnare», «Oggi», «Il 1 gennaio», «Finite»). Righe con icona di categoria, nome, una riga secondaria con virgole («Con Conto, rata 2 di 5», «Ogni 3 mesi, …»), importo.
   Totale mensile, quota da mettere da parte, fondi e tutto ciò che c'è oggi restano. `SezioneDiRicorrenti` e i raggruppamenti di `Services/` non cambiano: se i test (`SezioniRicorrentiTests`, `GruppiRicorrentiTests`) fissano
   i calcoli, il raggruppamento per giorno è solo di presentazione, nella pagina. Vuoto: «Ancora nessuna. Affitto, abbonamenti e stipendio li scrivi una volta sola.» Via `--f-num` e gli altri nomi vecchi.
2. **RicorrenteEdit**: testi e campi della pagina, tutti i campi e le guardie di oggi restano; la classe `campi-ricorrente` resta sul modulo figlio diretto di `.pagina-entra` (il brief 5 ci nasconde il tasto fisso).
   Ritorno a `expenses/recurring`. «Salvo…» in attesa.
3. **Categorie**: r. 109 «Salva» → «Salvo…» mentre `occupato`; «budget» → «limite»; niente `NavigazioneSpese` (non è più una voce): in cima il ritorno «Impostazioni delle spese» → `expenses/settings`.
4. **SpeseImpostazioni.razor** (`/expenses/settings` e `/expenses/settings/limits`), titolo «Impostazioni delle spese», ritorno a `expenses`. Elenco a righe come `.elenco-imp`/`rigaImp`: icona, titolo, spiegazione, freccia:
   Carte (`expenses/budgets`, «Conti, carte, salvadanai e investimenti»), Limiti (`expenses/settings/limits`), Spostamenti automatici e Arrotonda (portano a `expenses/budgets`; la spiegazione dice dove si trovano davvero oggi:
   verificalo in `Shared/SchedaCarta.razor` e `Shared/PannelloCarta.razor:112`), Categorie (`expenses/categories`). Niente «Ti aiuto io».
   `/limits`: titolo «Limiti», ritorno alle impostazioni, «Nuovo limite» → `expenses/budgets/new`, una riga per ogni limite non eliminato (categoria, importo, «da gennaio 2027» se parte dopo, «finito» se chiuso) → `expenses/budgets/{id}`.
   Lettura: lo stesso repository usato da `Pages/Budget.razor` in `Leggi` (`Repository.ElencaAsync`), eredita da `PaginaRegistro` come fanno le pagine omologhe (`NomePlurale` «i limiti»), con «Riprova» se fallisce. Una pagina sola, due rami.
   `TestataPagina` richiede `Aiuto`: scrivilo breve e vero.
5. **Icona.razor**: aggiungi `ingranaggio` e, solo se li usi e mancano, `avanti` e `indietro`, coi tracciati della pagina (cerca `ingranaggio:` nella definizione delle icone, fuori dalla riga 15).
Budget: una pagina nuova, nessun altro tipo.
