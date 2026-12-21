# Brief 3 — correzioni dopo la review

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\33-segna-veloce
SPECIFICA-UI: guida approvata il 2026-12-06 (area spese 2026-12-17) | docs/direzione-visiva.md, docs/direzione-visiva-area-spese.md
  valori usati: nessuno nuovo; il messaggio usa `.errore` nel piede, già presente (`Shared/PannelloSpesa.razor:213-216`). Nessun CSS.
WCAG: 2.1 AA
FILE DA TOCCARE: `Shared/PannelloSpesa.razor`, `Pages/SpesaEdit.razor`, `Services/SegnaVeloce.cs`, `Shared/SegnaSpesa.cs`.
NON TOCCARE: ogni altro file, test compresi.
VERIFICA: non lanciare build né test (li lancia la sessione). Rileggi il tuo diff. Nessun commit.

## 1. `Shared/PannelloSpesa.razor`: la carta proposta si vede prima di salvare (BH1), e un metodo a parte (BE2)
Oggi, se la lettura era fallita e il nuovo tentativo in `Salva` riesce, la spesa va subito sulla carta proposta, mai mostrata.
Estrai il blocco di `Salva` (:632-648) in `private async Task<bool> PagateConPronteAsync(Guid spazio)`, subito prima di `Salva`; in `Salva` resta
`if (SpesaUnaVolta && !senzaCarta && !await PagateConPronteAsync(attivo.Id)) return;`. Il metodo:
1. aspetta `letturaPagataCon`; se `pagateConLette == true && spazioPagataCon == spazio` → `true`;
2. altrimenti `letturaPagataCon = LeggiPagateConAsync()` e la aspetta;
3. se `pagateConLette != true` → `errore` = il testo di oggi, `false`;
4. se `PagataConCorrente == PagataCon.Nessuna` → `true` (non c'è una carta da far vedere);
5. altrimenti `errore = "La spesa non è ancora segnata: ora le tue carte si leggono. Controlla «Pagata con» e premi di nuovo «Salva»."`, `false`.
Il commento che c'è si sposta sul metodo e dice anche il perché del punto 5: durante il guasto il campo era sostituito dall'avviso.
L'avviso nel corpo (:115) diventa `Non sono riuscito a leggere le tue carte e i tuoi fondi. «Salva» prova a rileggerli.`

## 2. `Pages/SpesaEdit.razor`: `Cambiata` leggibile (BE3)
Il pezzo sulla descrizione diventa `private bool DescrizioneCambiata(Expense s) => descrizione != s.Description && SegnaVeloce.Descrizione(descrizione, categoria) != s.Description;`
subito prima del commento di `Cambiata`, con un commento breve sul perché: svuotare una descrizione che è già il nome della categoria non cambia niente.
`Cambiata` lo chiama con `DescrizioneCambiata(spesa)`. Stesso comportamento.

## 3. `Services/SegnaVeloce.cs`: `Categorie` senza dizionario (BE4)
Le due liste sono corte (200 e una quindicina): un `usate.Count(u => u == c)` per categoria basta. `==` fra stringhe è ordinale.
Se `elenco.Count <= MassimoInTesta + 1` o `usate.Count(u => elenco.Contains(u)) < SpeseMinime` → l'elenco com'è; poi
`testa = elenco.OrderByDescending(c => usate.Count(u => u == c)).Take(MassimoInTesta).ToList()` e `Altre` come oggi. Stesso comportamento.

## 4. `Shared/SegnaSpesa.cs`: `PagataCon.Corrente` come catena di `??` (BE5)
Resta `if (aMano == Nessuna) return Nessuna;`, poi un solo `return` coi gradini in ordine, uno per riga: a mano, chi apre, budget, principale, `Nessuna`.
`Valore(null, dalBudget?.Id)` con `dalBudget` null dà `Nessuna`, che `TraLeVoci` già trasforma in null. Stesso comportamento; il summary non cambia.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo; due soli metodi nuovi, quelli nominati. Commenti in italiano con gli accenti giusti, brevi, sul perché.
