BRIEF 1 — zona delle azioni che cancellano: ConfermaAzione, NoteEdit, RicorrenteEdit

Worktree: G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni (path assoluti, tutto qui dentro).
PROGETTO: nessuno (nessun CLAUDE.md di progetto). Convenzioni da rispecchiare: commenti in italiano che dicono il PERCHÉ,
come in Shared/ConfermaAzione.razor:1-30 e Pages/Profile.razor.css; testi a schermo in italiano semplice.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — valori usati qui:
  - §7 regola 3: «Le azioni distruttive stanno staccate da «Salva», in una zona propria con filetto e 24px sopra, e
    chiedono conferma in un riquadro a parte».
  - §1 «Riquadro di conferma distruttiva»: bordo rgba(255,155,155,.35), fondo rgba(255,155,155,.05).
  - filetto: var(--bordo-forte) (#333333); 24px = var(--s5).
  - Modello già esistente da ricopiare: Pages/Profile.razor:48-66 (markup) e Pages/Profile.razor.css:19-52 (stile).
WCAG: 2.1 AA.

## 1. Shared/ConfermaAzione.razor — tre parametri facoltativi, comportamento invariato senza

Aggiungi tre parametri, tutti `string?`, default null:
  [Parameter] public string? Titolo { get; set; }
  [Parameter] public string? Spiegazione { get; set; }
  [Parameter] public string? Perdita { get; set; }

VINCOLO DURO: se nessuno dei tre è passato, l'HTML reso deve essere IDENTICO a oggi, carattere per carattere
(stessi elementi, stesse classi, stesso ordine): lo usano SpesaEdit (un'altra unità ci lavora in parallelo),
BudgetEdit, CollectionEdit, ItemEdit, Profile, SpeseTabella, RecensioniElemento. Non toccare nessuno di quei file.

- `Perdita` (indipendente da Titolo): nel ramo armato (`confermando`), PRIMA di `@Avvertenza`, rendi
  `<p class="conferma-perdita" role="alert">@Perdita</p>`. Nel ramo non armato nulla.
- `Titolo` non null: tutto ciò che il componente rende oggi (ramo armato o no) finisce dentro
      <section class="zona-distruttiva" aria-labelledby="@idTitolo">
          <h2 id="@idTitolo">@Titolo</h2>
          @if (Spiegazione is not null) { <p class="testo-tenue">@Spiegazione</p> }
          <div class="azioni"> …i pulsanti di oggi (e Perdita/Avvertenza se armato)… </div>
      </section>
  `idTitolo` è un campo privato readonly generato una volta per istanza, es.
  `"zona-" + Guid.NewGuid().ToString("N")[..8]`.
- Titolo null: nessun contenitore (come oggi). Spiegazione senza Titolo viene ignorata.
- Niente duplicazione del markup dei pulsanti: un `RenderFragment` privato (o equivalente) usato nei due rami.
- Aggiorna il commento in testa: il «Nessun contenitore attorno ai pulsanti» resta vero senza Titolo; con Titolo il
  componente rende la zona propria della guida §7 regola 3 (perché: NoteEdit e RicorrenteEdit non hanno un foglio di
  stile proprio, e la zona del Profilo era scritta solo lì).

## 2. Shared/ConfermaAzione.razor.css — FILE NUOVO (perimetro allargato dal capo)

Valori copiati da Pages/Profile.razor.css:19-52, rinominati:
  .zona-distruttiva { margin-top: var(--s5); padding-top: var(--s5); border-top: 1px solid var(--bordo-forte); }
  .zona-distruttiva h2 { font-size: var(--t-lg); font-weight: 600; margin: 0 0 var(--s2); color: var(--testo); }
  .zona-distruttiva .azione-distruttiva { margin-left: 0; }   /* la regola globale di app.css:1001 la spinge a destra per
        allontanarla da «Salva»: nella zona propria «Salva» non c'è, e il pulsante solo in fondo a destra si perde */
  .conferma-perdita { flex-basis: 100%; margin: 0 0 var(--s2); padding: var(--s3) var(--s4);
        border: 1px solid rgba(255, 155, 155, .35); background: rgba(255, 155, 155, .05);
        color: var(--testo); font-size: var(--t-md); border-radius: 0; }
Commento breve in testa col rimando alla guida §7 regola 3 e §1. NON toccare wwwroot/css/app.css.

## 3. Pages/NoteEdit.razor

Oggi (righe 116-133) il ConfermaAzione sta dentro la stessa `<div class="azioni">` di «Salva» e «Chiudi».
- Toglilo da lì (con il suo commento :126-128, che sposti con lui).
- Subito DOPO quella `</div>` (resta dentro il ramo `else` della pagina), con la stessa condizione `!Nuova && PuoIntervenire`:
      <ConfermaAzione Chiave="@Id" Occupato="@occupato" OnConferma="Elimina"
                      Titolo="Elimina la nota"
                      Spiegazione="Sparisce per tutti i membri dello spazio."
                      Etichetta="Elimina la nota" EtichettaConferma="Sì, elimina la nota"
                      Perdita="@($"Eliminando «{TitoloSchermata}» perdi tutto il suo testo, anche per gli altri membri dello spazio. Non si può annullare.")" />
Nessun'altra modifica alla pagina.

## 4. Pages/RicorrenteEdit.razor — righe 268-313

Oggi la `<section class="scheda">` sotto «Salva» contiene «Termina» ed «Elimina». Sostituiscila, mantenendo IDENTICHE le
condizioni (`!Nuova && PuoIntervenire`; `!Piano || Bloccato`; `attiva`; `(conflitto ?? regola)?.MaterializedThrough is null`)
e i due commenti Razor :294-300, con:
- se `attiva`:
      <ConfermaAzione Chiave="@Id" Occupato="@(occupato || conflitto is not null)" OnConferma="Termina"
          Titolo="@(Piano ? "Ferma il piano" : $"Termina questa {NomeTipo} ricorrente")"
          Spiegazione="@($"Da domani non segna più {NomeTipoPlurale}. Le {NomeTipoPlurale} già segnate restano.")"
          Etichetta="@(Piano ? "Ferma il piano" : "Termina")"
          EtichettaConferma="@(Piano ? "Sì, ferma il piano" : "Sì, termina")"
          Perdita="@(Piano
              ? "Fermando il piano, le rate che mancano non verranno più segnate. Non si può riavviare: servirebbe un piano nuovo."
              : $"Terminandola, da domani non segna più {NomeTipoPlurale}. Non si può riattivare: per riprendere dovrai crearne una nuova.")" />
- i due rami informativi di oggi («Concluso il …», «Terminata il …») restano `<p class="testo-tenue">` identici, ora fuori
  da qualunque section;
- se il watermark è nullo:
      <ConfermaAzione Chiave="@Id" Occupato="@(occupato || conflitto is not null)" OnConferma="Elimina"
          Titolo="@(Piano ? "Elimina il piano" : $"Elimina questa {NomeTipo} ricorrente")"
          Spiegazione="@($"Non ha ancora segnato nessuna {NomeTipo}, quindi si può anche eliminare.")"
          Perdita="Eliminandola sparisce dall'elenco con tutte le sue impostazioni. Non si può annullare." />
  (Etichetta/EtichettaConferma di default: «Elimina» / «Sì, elimina».)
- altrimenti il `<p class="testo-tenue">Non si può eliminare: …</p>` di oggi, identico.
Il titolo `<h2>Fermare questa … ricorrente</h2>` di oggi sparisce: lo sostituiscono i titoli delle zone. Non cambiare
@code né i metodi Termina/Elimina.

## Budget di complessità
Nessuna astrazione nuova oltre ai tre parametri e al RenderFragment privato; nessun tipo nuovo; un file nuovo solo
(ConfermaAzione.razor.css). NON toccare: Pages/SpesaEdit.razor, Pages/Profile.razor(.css), Layout/, Pages/Home.razor,
Pages/Spese.razor, wwwroot/css/app.css, ogni altro call-site di ConfermaAzione, Pages/SpaceDetail.razor (lo fa un
secondo brief dopo questo, usando gli stessi tre parametri).

## Verifica
NON compilare e NON lanciare test: compila la sessione a fine giro (le build parallele si corrompono a vicenda).
Usa solo `mcp__synapse__diagnostics` sui file toccati. Riporta FATTO / DEVIAZIONI / VERIFICA / NOTE.
