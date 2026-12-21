# Brief 4 — correzioni ai rilievi

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\34-primi-passi
FILE DA MODIFICARE: `Shared/PannelloPrimiPassi.razor` e `.razor.css`, `Shared/InvitoPrimiPassi.razor.css`, `Services/PrimiPassi.cs`, `Pages/Spese.razor`.
NON TOCCARE altro, compresi i test. Nessuna build, nessun test, nessun commit: li fa la sessione.
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun cambio d'aspetto oltre a CC1.
WCAG: 2.1 AA

`Shared/PannelloPrimiPassi.razor`
- **BH1** Un doppio tocco su «Salta», «Avanti» o «Indietro» non deve saltare due passi: i pulsanti passano il passo in cui sono stati disegnati
  (nel markup `var qui = indice;` e `@onclick="() => Avanti(qui)"`), e il metodo ignora la chiamata se `indice` non è più quello. Lo stesso vale per `Conferma`: chiama
  `Avanti(indice)` alla fine, dopo che `occupato` è tornato false. Un commento breve dice perché.
- **BH3** In `Conferma`, prima della rilettura si ricorda la carta scelta che il passo mostra (`cartaScelta` nel caso «scegli» del passo 1, `cartaTetto` nel passo 3). Se dopo la
  rilettura non è più quella (Leggi l'ha sostituita perché non è più sceglibile), non si scrive: «Quella carta non c'è più: controlla la scelta e conferma di nuovo.»
- **BE1** `Conferma` si divide: `Controlla()` (rilettura e tutti i controlli di oggi, nello stesso ordine, più BH3; scrive `errore` e torna null, oppure torna l'autore `Guid?`) e lo
  switch delle scritture. Niente `try` dentro un `finally`:

      occupato = true; errore = null;
      bool tentata = false, riuscita = false;
      try { if (await Controlla() is { } autore) { tentata = true; riuscita = await <switch>; } }
      catch … (i due di oggi)
      try { if (tentata) { await Leggi(); await OnSalvato.InvokeAsync(); } }
      finally { occupato = false; if (Aperto) mettiFuoco = true; }
      if (riuscita) Avanti(indice);

- **BE2** I tre casi del passo 1 diventano `private enum CasoCarta { GiaScelta, DaCreare, DaScegliere }` al posto di 0/1/2, in tutti gli usi (deroga a «nessun tipo nuovo»).
- **BE4** La riga libera si rinnova con `righe = [.. righe.Where(r => !r.Libera), new RigaMensile { Libera = true }];`.
- **CC2** `@inject BudgetRepository Budget` al posto di `Tetti`, coi suoi usi.

`Services/PrimiPassi.cs`
- **BE3** Via `Etichetta`: in `Errore` `var nome = riga.Nome.Trim();`, il primo controllo è `if (nome.Length == 0) return "Un'altra: scrivi il nome.";` (solo la libera può non averlo).
  Per l'importo la frase diventa `$"{nome}. {messaggio}"` (i messaggi iniziano con la maiuscola).
- **BH4** Il comportamento di `SiOffre` resta: il `<summary>` dice in una riga il limite (le categorie usate vengono dalle sole uscite: chi ha segnato solo entrate, o solo un tetto, può
  ancora vedere l'invito nei mesi vuoti).

`Pages/Spese.razor`
- **BH2** `<InvitoPrimiPassi>` esce dal ramo `else` di `datiNonLetti` e sta subito dopo la sua `}`, ancora dentro il ramo con lo spazio attivo, con
  `Vuoto="@(!datiNonLetti && !rileggendo && …)"`: una rilettura fallita non deve distruggere la procedura aperta. Aggiorna il commento.

CSS
- **CC1** Via le due regole `min-height: 44px` (`.gruppo-mensile input/select` e `.invito-comandi .btn`): il minimo di app.css è `--tocco`, più alto.

BUDGET DI COMPLESSITÀ: un solo tipo nuovo (l'enum privato), un solo metodo nuovo (`Controlla`).
