Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 24 — Passaggi ricorrenti automatici fra carte, compreso il rabbocco
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: i soldi che si spostano sempre allo stesso modo si spostano da soli. Si imposta una volta un «passaggio
ricorrente» da una carta a un'altra (o a una sua sezione), e l'app genera i trasferimenti quando sono dovuti, come fa
già con le spese ricorrenti. Due modi d'importo: fisso (175 € a Hype; 30 € su un investimento) oppure «rabbocco fino a
N €» (Satispay: se il giorno della ricarica la carta di arrivo ha 3,50 €, passano 196,50; se ha già N o più, non passa
niente). Due cadenze: mensile in un giorno del mese, e settimanale in un giorno della settimana (10 € a settimana nel
salvadanaio).

I CASI VERI DA SAPER FARE (fonte: `handoff/PIANO.md`, DECISIONI del 2026-12-19, e `handoff/CODA.md`):
Mediolanum → Satispay rabbocco fino a 200 il 13; Mediolanum → Hype 175 € due volte al mese (due passaggi, giorni
diversi); Satispay → sezione Balanced 30 € e → sezione Global Equity 30 € il 16; Satispay → sezione Salvadanaio
10 € ogni settimana.

DECISIONI GIÀ PRESE:
- i passaggi generano righe di `card_transfers` (non contano nel mese, come oggi), legate alla regola che le ha
  generate con un vincolo che impedisce di generare due volte lo stesso periodo (come per le spese ricorrenti).
- il rabbocco calcola l'importo dal saldo della carta di arrivo al giorno dovuto, con i calcoli che già danno il saldo
  di una carta; un importo che risulta zero o negativo non genera niente.
- un passaggio non parte da una sezione verso fuori e non va verso un fondo; carte archiviate: la regola smette di
  generare, e lo dice, invece di fallire in silenzio.
- dove si impostano (pagina «Ricorrenti», scheda della carta in «Carte e budget», o entrambe) e i testi li scegli tu
  seguendo `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.md`, e li scrivi in `DA RATIFICARE`.
- nessun cambio a come si conta il mese o il budget; le carte-fondo di oggi restano come sono (le converte una
  unità successiva).

PERIMETRO: modelli e servizi delle carte e dei trasferimenti (`Models/`, `Services/CalcoliCarte.cs`,
`Services/CarteRepository.cs`, un servizio nuovo per i passaggi ricorrenti se serve) · le pagine e i componenti dove
si impostano e si vedono · test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` ·
`docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql` (copia della migration, prima riga: database di
produzione, SQL Editor di Supabase; va lanciato dopo `2026-12-19_sezioni-carte`) · `handoff/24-passaggi-ricorrenti/`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database
di produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: `mcp__synapse__test` verde (oggi 649, più i nuovi, fra cui il rabbocco a 3,50 → 196,50, a 200 → niente, a 250 →
niente, il settimanale su un mese di cinque settimane, la rigenerazione che non duplica); la migration applicata due
volte al Supabase locale (Docker si accende con `docker desktop start` e si spegne a fine prova con
`docker desktop stop`; contenitore `supabase_db_Eton`; se Docker torna l'errore «dockerInference», chiudi Docker,
cancella `%LOCALAPPDATA%\Docker\run\dockerInference` e riprova) e uno script di verifica in
`handoff/24-passaggi-ricorrenti/` coi rifiuti attesi, anche col ruolo dell'utente, tutte le righe «ok». §7 alla
sessione con l'utente: l'app locale punta al Supabase di produzione, quindi niente prova nel browser che scriva dati;
scrivi i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\24-passaggi-ricorrenti\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
