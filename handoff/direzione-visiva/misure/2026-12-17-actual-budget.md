# Misura: Actual Budget (demo.actualbudget.org) — 2026-12-17, ui-recon col plugin Chrome, demo senza login

Limite: desktop misurato a 1946px (viewport bloccata); mobile a 390 in un iframe stessa origine. Elenco movimenti mobile,
inserimento mobile e stato vuoto non misurati. Tema scuro, interfaccia in italiano.

## Base
- Inter Variable, 13px/400 quasi ovunque (scala piatta); testo #D9E2EC, secondario #9FB3C8.
- Superfici #102A43, #243B53, #334E68; bordi riga .8px #486581. Accento viola #C5A3FF, fuoco #A45AFF.
  Positivo #65D6AD, negativo #FF9B9B, riga selezionata #44427C.

## Budget a buste
- Tabella 700px centrata, senza riquadro. Riga categoria 32px: nome 200px + tre colonne da ~160px
  (Preventivato, Spesa, Saldo), cifre a destra, NON tabulari, meno ASCII.
- Residuo: positivo testo normale; zero attenuato #9FB3C8; negativo #FF9B9B. Nessuna pillola su desktop.
- Gruppi: banda piena #334E68, peso 600, triangolo per comprimere, totale del gruppo sulla stessa riga.
- Riepilogo del mese a parte (raggio 6, #102A43): disponibili, eccesso di spesa, preventivato, per il mese dopo.
  «Per il budget» 30px #65D6AD. Selettore dei mesi in fila, mese attivo a pillola.
- Hover riga: due pulsantini 20×20 (nota, menu) dentro la cella.
- Mobile 390: riga 50px; saldo in pillola #102A43, raggio 16, 12px, alta 25px, rossa se negativa. Banner in alto
  «Hai 4 categorie in eccesso» con pulsante «Copri».

## Movimenti
- Titolo: saldo del conto 22px #65D6AD, nome conto 13px/600 sopra. Barra: «+ Aggiungi nuovo», «Filtro», «Cerca» 28px.
- Riga 32px; colonne Data 110, Conto, Beneficiario, Note, Categoria, Pagamento 100, Versamento 100, Verificato.
- Note con #etichette a pillola colorate 22px.
- Ricorrenti programmate DENTRO lo stesso elenco: riga attenuata in corsivo, icona di ricorrenza, pillola di stato
  («In arrivo», «In scadenza», «Saldato») nella colonna Categoria.
- Inserimento in linea in cima alla tabella (32px + barra 37px con «Annulla» / «Aggiungi»), nessuna modale su desktop.
- Filtro in popover (10 campi), ombra 0 15px 30px rgba(0,0,0,.11) + 0 5px 15px rgba(0,0,0,.08), raggio 4.
- Selezione multipla con caselle; in alto compare «Saldo selezionato: −14,11» e il menu azioni.

## Navigazione
- Barra laterale 240px: 4 voci da 38px (15px/500), attiva viola con bordo sinistro 4px; poi conti raggruppati
  «In budget» / «Fuori budget», 24px a riga, saldo a destra.
- Sotto 768: barra a schede in basso (voci 70px); i conti diventano una pagina di schede da 60px.

## Movimento
- Hover della barra laterale senza transizione. box-shadow e opacity .25s ease; transform .1-.3s ease.
- Fuoco degli input: box-shadow viola, outline none.

## Idee trasferibili (dell'agente)
1. Tabella budget senza riquadri, righe 32px, gruppi a banda piena con totale sulla stessa riga.
2. Residuo detto dal colore, zero attenuato; su mobile in pillola.
3. Cifre a destra in colonne fisse; Eton può fare meglio con tabular-nums.
4. Ricorrenti dentro l'elenco delle spese come righe attenuate con stato; inserimento in linea.
5. Navigazione a due livelli con i conti (per Eton: i fondi) raggruppati e il saldo a destra.
