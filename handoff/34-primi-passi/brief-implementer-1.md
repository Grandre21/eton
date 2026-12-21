# Brief 1 — soli test: i calcoli puri di «Primi passi»

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\34-primi-passi
FILE DA TOCCARE: solo il nuovo `Eton.Tests/PrimiPassiTests.cs`.
Nessun file di produzione: le firme qui sotto non esistono ancora e il progetto di test non deve compilare. Non lanciare
build né test: li lancia la sessione, che ricopia la riga rossa. Nessun commit.

FIRME ATTESE (le scriverà il brief 2, in `Services/PrimiPassi.cs`, namespace `Eton.Services`):

    /// Ciò che la procedura legge dello spazio.
    public sealed record DatiPrimiPassi(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole, IReadOnlyList<CategoryBudget> Budget);

    /// Una riga del passo «ogni mese», legata ai campi: Importo è il testo scritto, Giorno 0 = non scelto.
    public sealed class RigaMensile
    {
        public string Nome { get; set; } = "";
        public string Tipo { get; set; } = TipoMovimento.Spesa;
        public string Categoria { get; init; } = "Altro";
        public bool Libera { get; init; }
        public string Importo { get; set; } = "";
        public int Giorno { get; set; }
    }

    public static class PrimiPassi
    {
        public static bool SiOffre(IReadOnlyList<Card>? carte, IReadOnlyList<RecurringExpense>? regole, IReadOnlyList<string>? categorieUsate);
        public static Card? Principale(IReadOnlyList<Card> carte);
        public static bool SiCreaLaCarta(Guid spazioId, IReadOnlyList<Card> carte);
        public static IReadOnlyList<RecurringExpense> OgniMese(IReadOnlyList<RecurringExpense> regole, DateTime oggi);
        public static IReadOnlyList<RigaMensile> RigheNuove();
        public static bool GiaSegnata(RigaMensile riga, IReadOnlyList<RecurringExpense> regole, DateTime oggi);
        public static string? Errore(IReadOnlyList<RigaMensile> righe, IReadOnlyList<RecurringExpense> regole, DateTime oggi);
        public static IReadOnlyList<DatiRegola> DaCreare(IReadOnlyList<RigaMensile> righe, IReadOnlyList<RecurringExpense> regole, Guid? carta, DateTime oggi);
        public static IReadOnlyList<(string Nome, string Testo)> Riepilogo(DatiPrimiPassi dati, DateTime oggi);
    }

COMPORTAMENTO:
- `SiOffre`: vero solo se le tre letture ci sono (null = non letta) e sono tutte vuote. Una carta archiviata o eliminata conta: lo spazio non è nuovo.
- `Principale`: la carta con `IsPrimary`, non archiviata e con `EliminataIl` null; altrimenti null.
- `SiCreaLaCarta`: vero solo se non c'è una principale e `CalcoliRicorrenti.CarteSceglibili` è vuota.
- `OgniMese`: le regole che hanno ancora una prossima data (`CalcoliRicorrenti.Prossima`), nell'ordine in cui arrivano.
- `RigheNuove`: Affitto (Casa), Bollette (Casa), Abbonamenti (Svago), Stipendio (tipo entrata, categoria Stipendio), poi una riga con
  `Libera` vera, nome vuoto, categoria Altro. Tutte senza importo e senza giorno. Oggetti nuovi a ogni chiamata.
- `GiaSegnata`: fra `OgniMese` c'è una regola dello stesso tipo il cui nome ha la stessa `SchemaCampi.ChiaveConfronto` (nome senza spazi ai bordi).
- Una riga conta solo se `Importo` non è vuoto né di soli spazi. Una riga pronta (non `Libera`) già segnata non conta mai: né per gli errori né per la creazione.
- `Errore`: null se va tutto bene (anche con tutte le righe vuote). Altrimenti la frase del primo problema: importo non valido, giorno non scelto,
  riga libera con importo ma senza nome, due righe compilate con lo stesso nome e lo stesso tipo, riga libera già segnata ma con importo o giorno
  diversi da quelli scritti. La stessa riga libera con importo e giorno uguali alla regola che c'è già NON è un errore (è una ripetizione).
- `DaCreare`: una `DatiRegola` per riga compilata e non già segnata: importo letto con `Denaro.Prova`, nome senza spazi ai bordi, `OgniMesi` 1, il
  giorno, `Inizio` = oggi, il tipo, e la carta solo per le spese (un'entrata non ha carta).
- `Riepilogo`: sempre tre voci, nell'ordine «Carta», «Ogni mese», «Tetti»: il nome della principale; i nomi di `OgniMese` separati da «, »; le categorie dei
  budget aperti (`EndsOn` null) separate da «, ». Ciò che manca dice «per ora niente».

TEST NUOVO:
- Si_offre_solo_a_uno_spazio_senza_niente
- Non_si_offre_con_una_carta_una_spesa_o_una_ricorrente (Theory o tre assert; anche carta archiviata e carta eliminata)
- Non_si_offre_se_una_lettura_e_mancata (una per volta null)
- La_carta_si_crea_solo_se_non_ce_n_e_una (vuoto: sì; principale: no; carta usabile senza principale, cioè la scelta della principale non riuscita: no)
- Le_righe_lasciate_vuote_non_creano_niente (RigheNuove() intatte: Errore null, DaCreare vuoto)
- Una_riga_compilata_crea_la_ricorrente_da_oggi (importo, nome, categoria, OgniMesi, giorno, inizio, tipo, carta)
- Un_entrata_non_prende_la_carta (Stipendio)
- Tornando_indietro_non_si_crea_due_volte (regole nate dal primo DaCreare, stesse righe: Errore null e DaCreare vuoto; con la riga libera compresa)
- Dopo_un_errore_a_meta_si_crea_solo_cio_che_manca (due righe compilate, una sola già fra le regole)
- Una_ricorrente_finita_si_puo_rifare (regola con EndsOn passato, stesso nome: si crea)
- Una_riga_incompleta_si_dice (Theory: importo «abc»; giorno mancante; libera senza nome)
- Due_righe_con_lo_stesso_nome_si_fermano (Affitto e libera « affitto »)
- Un_nome_gia_usato_con_un_altra_cifra_si_dice (riga libera)
- Un_passo_saltato_resta_scritto_nel_riepilogo («per ora niente» per ciascuno; e coi dati, i nomi)

PATTERN: `Eton.Tests/SegnaVeloceTests.cs:1` per stile e nomi; helper privati per carta e regola come `Eton.Tests/CalcoliCarteTests.cs:14`, solo coi
parametri che usi. `Oggi` è una data fissa. Un errore si controlla con `Assert.NotNull`, non con la frase esatta.
BUDGET DI COMPLESSITÀ: nessun tipo nuovo oltre alla classe di test; circa 200 righe in tutto. Commenti in italiano con gli accenti giusti; i nomi dei test esattamente quelli qui sopra.
