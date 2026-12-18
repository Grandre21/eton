BRIEF implementer 1 — unità 21, giro di soli test (prova rossa prima del codice)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni: test xUnit in Eton.Tests, nomi dei test in italiano con underscore
(vedi Eton.Tests/SegnaSpesaTests.cs:9, Eton.Tests/LimitiCampiTests.cs:18-28). Root del worktree:
G:\Sviluppo\Eton\.unita\21-schermo-carte

COSA: scrivere SOLO test nuovi, in due file esistenti. NON toccare nessun file fuori da Eton.Tests. NON scrivere il
codice di produzione: i test devono fallire (anche per errore di compilazione) sul codice di oggi.

TEST NUOVO: Eton.Tests/SegnaSpesaTests.cs — test per SegnaSpesa.Apri con la carta e per PagataCon
TEST NUOVO: Eton.Tests/LimitiCampiTests.cs — test per i vincoli cards_name_lunghezza, cards_name_forma, card_transfers_note_lunghezza

1. Eton.Tests/SegnaSpesaTests.cs — aggiungi in fondo alla classe SegnaSpesaTests (stesso stile dei test esistenti):
   a. `Apri_dalla_carta_porta_la_carta_e_una_riapertura_senza_la_toglie`: `stato.Apri(null, carta: idCarta)` →
      `stato.Carta == idCarta`, `stato.Fondo == null`; poi `stato.Chiudi(); stato.Apri(null);` → `stato.Carta == null`.
      (Firma che verrà scritta dopo: `public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null, Guid? carta = null)`
      e `public Guid? Carta { get; private set; }` in Shared/SegnaSpesa.cs.)
   b. Una nuova classe di test `PagataConTests` nello stesso file, per la classe statica che verrà scritta in
      Shared/SegnaSpesa.cs, namespace Eton.Shared, con questa API esatta:
          public static class PagataCon
          {
              public const string Nessuna = "";
              // "fondo:<guid>" con un fondo, "carta:<guid>" con una carta, Nessuna con nessuno dei due;
              // ArgumentException se sono non null tutti e due.
              public static string Valore(Guid? fondo, Guid? carta);
              // L'inverso di Valore. Un testo vuoto, null, con un prefisso sconosciuto o un guid non valido dà (null, null).
              public static (Guid? Fondo, Guid? Carta) Leggi(string? valore);
          }
      Test (Fact o Theory, a tua scelta, al più 7 metodi):
      - Valore(null, null) == PagataCon.Nessuna; Valore(f, null) == "fondo:" + f; Valore(null, c) == "carta:" + c
        (Guid.ToString() di default, formato "D");
      - Valore(f, c) con entrambi lancia ArgumentException (Assert.Throws<ArgumentException>);
      - Leggi(Valore(f, null)) == (f, null) e Leggi(Valore(null, c)) == (null, c) (andata e ritorno);
      - Leggi("") , Leggi(null), Leggi("banca:" + guid), Leggi("carta:non-un-guid"), Leggi(guid.ToString()) senza
        prefisso → (null, null).

2. Eton.Tests/LimitiCampiTests.cs — un Theory come `I_vincoli_delle_categorie_hanno_una_frase` (riga 30-35), nome
   `I_vincoli_delle_carte_hanno_una_frase`, InlineData con la coppia tabella/vincolo:
   ("cards", "cards_name_lunghezza"), ("cards", "cards_name_forma"), ("card_transfers", "card_transfers_note_lunghezza");
   asserisci `Assert.NotNull(LimitiCampi.Messaggio(Corpo("23514", tabella, vincolo)))`. In più un Fact
   `La_forma_del_nome_della_carta_dice_cosa_manca` che asserisce che il messaggio di "cards_name_forma" contiene
   la parola "nome" (StringComparison.OrdinalIgnoreCase).

Budget di complessità: nessun helper nuovo nei test, nessun tipo nuovo oltre PagataConTests.

ORDINE e verifica (due corse, sul codice di produzione di oggi):
  1) scrivi PRIMA solo il punto 2 (LimitiCampiTests) e lancia
     `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\21-schermo-carte filter=FullyQualifiedName~LimitiCampiTests`:
     compila, e i casi nuovi devono fallire su un'asserzione (Assert.NotNull / Contains).
  2) poi scrivi il punto 1 (SegnaSpesaTests) e lancia `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\21-schermo-carte`:
     deve fallire per errore del compilatore (CS1061/CS0103/CS0117/CS1739…).
Ricopia nel VERIFICA una riga per test nuovo (per un Theory basta una riga col suo nome; per SegnaSpesaTests una riga per
il file), nella forma fissa:
    test rosso  <nome del test o del file>: <riga di errore o di fallimento ricopiata dall'output del comando>
`dotnet build|test` in shell lo nega hooks/build-via-synapse.ps1; solo se il tool synapse fallisce si rilancia con
`$env:SYNAPSE_DOWN=1;` davanti, detto nel resoconto. Non lanciare altre build dopo quella.

Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
