# Analisi di semplicità dell'area spese — 2026-12-21

Parere di tech-advisor sul codice, senza browser e senza prove con persone: quanto pesa ogni attrito è deduzione.
Fonti `file:riga` allo stato del commit 40e8e60.

## In breve
Le funzioni non sono troppe. Pesano tre cose: il modulo non usa ciò che Eton sa già (la carta principale), la pagina
delle carte mette la configurazione davanti all'uso, e manca un modo dichiarato di usare Eton segnando poco.

## «Ho speso 12 € al bar», oggi
- Senza carte: 2 tocchi e 2 campi. Con una carta: 5-6 tocchi, 2 campi, 3 scelte (categoria, carta, spiccioli).
- La descrizione è obbligatoria (`Shared/PannelloSpesa.razor:291`, `supabase/migrations/20260824000000_spese.sql:26`).
- «Pagata con» riparte sempre da «Nessuna: i tuoi soldi» (`PannelloSpesa.razor:243`, `:575`): chi dimentica la carta ha
  un saldo che si allontana dal vero senza accorgersene.
- Dalla Home il fondo porta alla pagina della ricorrente, senza comando per segnare (`Pages/Home.razor:199`).

## Concetti
Un principiante ne incontra circa venti. Il più confuso è fondo contro carta: quasi uguali, con regole opposte (la
spesa dal fondo non conta nel mese, quella con la carta sì, `Shared/SegnaSpesa.cs:100-102`).

## Le carte nelle impostazioni del profilo: proposta, NON implementata
Le carte sono dello spazio, il Profilo è della persona; in uno spazio condiviso sarebbe il posto sbagliato, e la pagina
delle carte contiene anche cose che si usano spesso (saldo, trasferisci, allinea). Raccomandazione: dividere per
frequenza. Una pagina «Impostazioni delle spese», raggiunta da un ingranaggio nella testata di Spese e da una riga nel
Profilo, con creazione, tipo, spiccioli, passaggi automatici, categorie e archivio. «Carte e budget» resta con saldo,
«Segna una spesa», «Trasferisci», «Allinea». Le pillole passano da 5 a 4. Medio-grande, senza database.
Se l'utente entra in «Carte e budget» soprattutto per configurare, la sua idea del Profilo regge meglio di questa.

## Interventi
Stanotte, reversibili e da ratificare: carta principale già scelta; descrizione facoltativa; categorie più usate in
testa (unità 33); «Segna una spesa» principale su carte e fondi, tasto fisso ovunque, comandi rari dietro «Altro»
(unità 30); procedura «Primi passi» (unità 34).

Con il sì dell'utente:
1. Pagina «Impostazioni delle spese» (sopra).
2. Se il budget collegato a una carta (unità 32) deve sostituire il fondo. Grande, tocca il database.
3. Nell'allineamento, la scelta «erano spese non segnate»: oggi la differenza è un trasferimento verso fuori
   (`Services/CarteRepository.cs:162-166`), quindi chi segna poco ha il saldo giusto ma uscite del mese troppo basse.
4. La pagina di benvenuto non nomina le spese (`Pages/Benvenuto.razor:7`, `:20-24`).
