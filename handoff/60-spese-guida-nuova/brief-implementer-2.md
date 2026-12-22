# Brief 2 — Movimenti
Leggi prima `brief-comune.md` in questa cartella.
FILE: `Pages/Spese.razor`, `Pages/Spese.razor.css`, `Shared/NavigazioneSpese.razor(.css)`, `Shared/RiepilogoPeriodo.razor` (e `.css`), `Shared/ChipFiltro.razor(.css)`,
`Shared/DettaglioSpesa.razor(.css)`, `Shared/Richiudibile.razor.css`.
PAGINA: CSS 147-389; testata e riga 1032-1059; giorni 1062-1074; Movimenti 1251-1330 (l'interruttore 1286-1306); dettaglio 1850-1866.

1. **NavigazioneSpese**: tre voci (vedi comune), stile `.sottonav` della pagina: flex, gap 4, padding 4, margine sotto `--s4`, raggio 99, `--scheda`, `--ombra`, max 440px;
   pillola `flex:1`, min 48px, attiva `--premi-tenue`/`--premi-testo`/600. A 390px le tre voci stanno su una riga. Il record `Voce` perde `SoloLargo`. Il parametro `Attiva` resta;
   la tabella passerà `"expenses"`.
2. **Ordine**: testata «Spese», sottonav, avvisi di oggi e `InvitoPrimiPassi` (restano fuori dal ramo dei dati letti), `<BloccoLimiti />` (creato dal brief 3: solo il tag, nessun parametro),
   riepilogo, filtri, «In arrivo», giorni. `BloccoLimiti` va fuori dal ramo dati letti/non letti, perché legge da sé.
3. **RiepilogoPeriodo**: un blocco solo su `--tinta-spese` (`flex; wrap; gap var(--s2) var(--s6); margin-bottom var(--s4); padding 18px 22px; raggio --raggio; ombra`), dt `--t-sm` tenue,
   dd `--t-xl` 700: «Speso», «Entrato» solo se maggiore di zero. Il saldo del periodo, che oggi c'è, resta come terza voce più discreta solo se c'è un'entrata. `EtichettaUscite` resta.
   Le note `.riepilogo-nota` (Spese.razor 105-115 circa): quella dei budget sparisce perché i limiti sono appena sopra, SOLO se la stessa cifra si legge nel blocco; altrimenti resta con
   «limiti». Quelle che restano hanno TUTTE lo stesso margine, e lo spazio fra blocco limiti, riepilogo e filtri è sempre `--s4` (difetto misurato: 24px diversi a 1280 e margini diversi).
4. **Filtri**: chip «Periodo» e un unico chip «Cerca o filtra» («Cerca o filtra: N» con N filtri accesi, `ConValore`), il cui popover contiene select Categoria, Chi ha pagato (solo in uno spazio
   condiviso), Pagata con, il campo Cerca, la riga «N movimenti, X € spesi», «Togli i filtri», «Chiudi». Tutto ciò che si filtra oggi si filtra ancora; `?categoria=X` nell'indirizzo resta.
   Popover come `.popover.filtri` della pagina: 340px; sotto 900px foglio fisso dal basso con raggio 28 in alto e altezza massima da `--alto-visibile`, così con la tastiera aperta «Cerca» e «Chiudi»
   restano raggiungibili (`body.con-tastiera`, `--tastiera`, già scritti su `<html>` dalla 59). Escape e tocco fuori chiudono, il fuoco torna al chip. Una select non chiude il popover.
5. **Interruttore «Elenco / Tabella»** solo da 640px: «Tabella» porta a `expenses/table`, con lo stesso stato attivo della pagina.
6. **Righe e giorni**: `rigaSpesa`: un'unica riga secondaria, voci separate da virgole («Con Conto, Anna, dal fondo»); una scheda richiudibile per giorno, aperti solo Oggi e Ieri (oggi com'è? allinealo);
   titoli «Oggi», «Ieri», «Lunedì 5 dicembre». Conserva `@key`, la riga appena segnata evidenziata (`.fresca`, 1.8s da `--bene-tenue`), le previste e «In arrivo» («N voci attese entro fine mese»).
   Vuoti: «Nessun movimento con questi filtri.», «In questo periodo non c'è niente.», «Qui non c'è ancora niente. Per segnare una spesa bastano l'importo e la categoria.»
7. **DettaglioSpesa**: 392px (`--dettaglio-largo`, usata anche in Spese.razor.css: cambiala nei due punti insieme), importo 2.75rem, righe Categoria, Data, Pagata con, Chi ha pagato, Si ripete. Azioni di oggi tutte.
8. **Richiudibile.razor.css**: testa 12px 20px, corpo `0 20px 16px`, sezione: testa `10px 0`, corpo `0 8px 16px`, valori dalla pagina. `.rich-sezione` riceve la fascia di sfondo dal brief 5: togli qui un fondo che la contrasti.
9. Nomi vecchi in `Spese.razor.css`: via.
TEST: se un test esistente fissa un testo o una struttura che qui cambia, aggiorna solo quello (e dillo). Nessun test nuovo richiesto.
Budget: nessun tipo nuovo, nessun file nuovo salvo un `.razor.css` mancante.
