# Brief 1 — solo test che compilano già (prova rossa)

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate

FILE DA TOCCARE: soltanto `Eton.Tests/CalcoliCarteTests.cs`. Nessun file di produzione.

TEST NUOVO: CalcoliCarteTests.Le_archiviate_stanno_in_fondo_all_elenco_e_alle_sezioni
TEST NUOVO: CalcoliCarteTests.GiorniDallUltimoAllineamento_non_conta_le_archiviate

1. Dopo `Una_carta_archiviata_compare_solo_se_richiesta` (`Eton.Tests/CalcoliCarteTests.cs:118`) aggiungi
   `Le_archiviate_stanno_in_fondo_all_elenco_e_alle_sezioni`: carte «Zeta» principale, «Beta», «Alfa» archiviata; sotto
   Zeta i salvadanai «Vacanze» e «Auto» archiviato, più l'investimento «Titoli». `Elenco(Spazio, dati, conArchiviate: true)`
   dà i nomi Zeta, Beta, Alfa; le sezioni di Zeta danno Vacanze, Auto, Titoli (prima il tipo, poi le attive, poi il nome).
2. `GiorniDallUltimoAllineamento_prende_il_piu_recente_dello_spazio` (riga 675): togli da lì la carta archiviata e
   sostituiscila con una seconda carta attiva allineata 12 giorni fa; l'atteso resta 12.
3. Subito dopo aggiungi `GiorniDallUltimoAllineamento_non_conta_le_archiviate`: una carta attiva allineata 40 giorni fa
   e una archiviata allineata 12 giorni fa danno 40; la sola archiviata dà null.

Usa gli helper che ci sono (`Carta`, `Dati`, `Oggi`, `Spazio`).

BUDGET DI COMPLESSITÀ: nessun helper, nessun tipo nuovo.

VERIFICA: non compilare e non lanciare test (build parallele corrompono `obj/`): il giro rosso lo lancia la sessione.
Al posto della riga `test rosso` scrivi «lo esegue la sessione».
