# Eton · Direzione visiva approvata (variante D, «combinata»)

Approvata il 2026-12-06 — utente (chat): «Sì, va bene D».

> **In revisione dal 2026-12-22:** l'utente vuole un aspetto più morbido e accogliente. Questa guida vale ancora per le correzioni
> all'app di oggi, non per schermate nuove, finché non sceglie l'aspetto (`handoff/direzione-visiva/proposta-giro-3.md`).

**Area spese, approvata il 2026-12-17:** schede e blocchi richiudibili, registro per giorno, «Budget e fondi», filtri a
chip, dettaglio laterale. Per quell'area vale `docs/direzione-visiva-area-spese.md`, che prevale su questo file dove i
due si toccano. La guida di prima resta in `storico/docs/direzione-visiva-2026-12-06.md` e `.html`.

- **Pagina di riferimento:** `docs/direzione-visiva.html` (dal 2026-12-17 è la pagina con l'area spese nuova; i numeri
  di riga `:N` di questo file si riferiscono a `handoff/direzione-visiva/prototipo-app.html`, non a questa pagina).
- **Fonti:** `handoff/direzione-visiva/prototipo-app.html` (ogni valore qui sotto porta la sua riga, nella forma `:N` = `prototipo-app.html:N`); `handoff/analisi-2026-12-06/semplificazione.md` (le dieci semplificazioni d'uso); `handoff/consenso-2026-12-06/esito.md`, voce 02 «Direzione grafica».
- **Cos'è D:** la base B (libro mastro: titoli serif, cifre in mono, sezioni ad angoli vivi separate da un filetto) con elementi di A, più tre correzioni prese da C: confronto col mese scorso in forma corta su una riga con la freccia e la nota sotto; etichette in prosa minuscola a 14px; un'etichetta sola per blocco.
- **Come leggere i valori:** il file ha le variabili di base in `:root` (`:14-50`) e le sovrascritture di D in `:root[data-variante="d"]` (`:123-140`), più regole `:root[data-variante="d"] …` sparse. Qui c'è sempre il **valore finale** per D; dove D rimanda a un'altra variabile è scritto anche il nome. Le regole di A, B e C nel file sono residuo del prototipo e non fanno parte della guida.

Questa guida è la SPECIFICA-UI che i brief di implementazione portano. Il contenuto (quali parole, quali voci, cosa si toglie) sta in `semplificazione.md`, non qui.

---

## 1. Colori

| Ruolo | Variabile | Valore | Riga |
|---|---|---|---|
| Fondo della pagina (nero pieno) | `--sfondo` | `#000000` | `:15` (anche `html{background:#000}` `:144`) |
| Fondo alternativo | `--sfondo-alt` | `#0a0a0a` | `:16` |
| Superficie (pannello «Segna una spesa», avviso a scomparsa) | `--superficie` | `#121212` | `:17` |
| Superficie in evidenza (avatar, leva dell'interruttore) | `--superficie-alta` | `#1b1b1b` | `:18` |
| Bordo leggero (divisori fra righe) | `--bordo` | `#242424` | `:19` (D non lo sovrascrive) |
| Bordo forte (filetto sopra le sezioni, campi, pulsante secondario) | `--bordo-forte` | `#333333` | `:20` (D non lo sovrascrive) |
| Testo principale | `--testo` | `#f2f2f2` | `:21` |
| Testo tenue (secondario, etichette di sezione) | `--testo-tenue` | `#a1a1a1` | `:22` |
| Testo fioco (meta, note, segnaposto) | `--testo-fioco` | `#8a8a8a` | `:23` |
| **Blu = premere** (azioni, navigazione attiva, fuoco, scelta selezionata) | `--accento` | `#4c8dff` | `:24` |
| Blu tenue (fondo di scelta attiva, alone di hover/fuoco) | `--accento-tenue` | `rgba(76,141,255,.14)` | `:25` |
| Testo sopra il blu pieno | `--su-accento` | `#04122e` | `:26` |
| **Verde = constatare** (valori, cifre in calo, restante del budget, entrate, filo) | `--secondario` | `#b6f36a` | `:27` |
| Verde tenue (riga appena aggiunta) | `--secondario-tenue` | `rgba(182,243,106,.12)` | `:28` |
| Errore / sforamento / azione distruttiva | `--errore` | `#ff9b9b` | `:29` |
| Bordo del pulsante distruttivo | — | `rgba(255,155,155,.45)` | `:272` |
| Riquadro di conferma distruttiva | — | bordo `rgba(255,155,155,.35)`, fondo `rgba(255,155,155,.05)` | `:577` |
| Velo dietro il pannello | — | `rgba(0,0,0,.72)` | `:583` |
| Hover di righe e voci | — | `rgba(255,255,255,.03)` righe (`:419`), `.04` voci (`:193`), `.06` voce attiva (`:194`) | |
| Colore di stato «successo» separato dal verde | — | non definito nel prototipo (si usa `--secondario`) | |
| Colore di stato «attenzione» | — | non definito nel prototipo | |
| Fondo e bordo dei messaggi d'errore | — | non definito nel prototipo (l'errore è solo testo `--errore`, `:530-532`) | |
| Blu scuro (premuto) | — | non definito nel prototipo | |

Il browser è dichiarato scuro (`color-scheme:dark`, `accent-color:#4c8dff`, `:48-49`).

## 2. Caratteri

| Famiglia | Variabile | Pila | Riga |
|---|---|---|---|
| Prosa | `--prosa` | `"Inter",system-ui,-apple-system,"Segoe UI",Roboto,sans-serif` | `:30` |
| Mono | `--mono` | `"Plex Mono","IBM Plex Mono",ui-monospace,"Cascadia Code",Consolas,monospace` | `:31` |
| Serif | `--serif` | `ui-serif,Georgia,"Times New Roman",serif` | `:32` |

Il prototipo non carica nessun file di carattere (nessun `@font-face`, nessun `<link>`): nel browser si vedono i ripieghi di sistema. **I caratteri veri si giudicano nell'app avviata**, dove Inter e Plex Mono sono serviti.

| Ruolo | Famiglia | Peso | Spaziatura | Maiuscole | Riga |
|---|---|---|---|---|---|
| Titoli (pagina, sezione, pannello, mese, nomi in evidenza) | serif (`--f-titolo`) | 400 (`--p-titolo`) | `-.02em` (`--sp-titolo`) | no | `:124` |
| Prosa (corpo) | prosa | 400, interlinea 1.5 | — | no | `:145` |
| Cifra grande del mese | mono (`--f-cifra`) | 400 (`--p-cifra`) | `-.03em` (`--sp-cifra`) | — | `:126`, `:295` |
| Numeri in riga e importi (`.num`, importi del registro) | mono (`--f-num`), cifre tabellari | 400 (`--p-importo`) | — | — | `:127`, `:148`, `:433` |
| Colore della cifra | `--testo` `#f2f2f2`, senza ombra (`--ombra-cifra:none`) | | | | `:126` |
| Etichetta (sopra il titolo di pagina e del pannello) | prosa (`--f-etichetta`) | 500 (`--p-etichetta`) | `0` (`--sp-etichetta`) | no (`--maiuscolo:none`) | `:125`, `:237` |
| Colore dell'etichetta | `--testo-tenue` `#a1a1a1` (`--col-etichetta`) | | | | `:125` |
| Meta (accanto al titolo di sezione, sotto le voci) | mono | 500, interlinea 1.3 | `.04em` | no (segue `--maiuscolo`) | `:238` |
| Intestazione di colonna del registro e della tabella | mono | 500 | `.06em` | **sì** (scritto fisso) | `:435`, `:691` |
| Pulsanti | prosa | 600 | — | no | `:266` |

## 3. Scale

### Testi (`--t-*`, D non sovrascrive la scala: valgono i valori di base)

| Variabile | Valore | In px | Uso in D | Riga |
|---|---|---|---|---|
| `--t-xs` | `.6875rem` | 11px | meta, nota del confronto, etichette dei campi, barra in basso, intestazioni di colonna | `:35` |
| `--t-sm` | `.8125rem` | 13px | dati secondari, confronto col mese, pillole | `:35` |
| `--t-md` | `.9375rem` | 15px | pulsanti, voci di navigazione, righe del registro | `:35` |
| `--t-base` | `1rem` | 16px | prosa, campi | `:35` |
| `--t-lg` | `1.25rem` | 20px | mese in corso, nomi di nota | `:35` |
| `--t-xl` | `1.625rem` | 26px | **titolo di sezione** (`--t-titolo-sezione`), importo nel pannello | `:35`, `:124` |
| `--t-2xl` | `2.25rem` | 36px | **titolo di pagina** (`--t-titolo-pagina`), interlinea 1.08 | `:35`, `:124`, `:229` |
| `--t-3xl` | `3.25rem` | 52px | cifra grande del mese, interlinea 1 | `:35`, `:295` |
| `--t-etichetta` | `14px` | 14px | etichetta in prosa | `:125` |

**Deroga al prototipo (decisa 2026-12-06, da ratificare):** nel prototipo `--t-xs` vale 11px e ci sono corpi fissi sotto i 12px (`11px` a `:214`, `:370`, `:735`; `9px` a `:661`). **Nella guida `--t-xs` vale 12px**, e ogni testo da leggere fissato sotto i 12px sale a 12px (regola 1 della sezione 7, dalla prova con utenti inesperti, `handoff/analisi-2026-12-06/semplificazione.md` voce 9). Annullare: `--t-xs` torna 11px.

### Spazi (`--s*`)

| `--s1` | `--s2` | `--s3` | `--s4` | `--s5` | `--s6` | `--s7` | `--s8` |
|---|---|---|---|---|---|---|---|
| `.25rem` (4px) | `.5rem` (8px) | `.75rem` (12px) | `1rem` (16px) | `1.5rem` (24px) | `2rem` (32px) | `3rem` (48px) | `4.5rem` (72px) |

Riga `:34`. Bersaglio toccabile `--tocco:48px` (`:36`); barra laterale `--barra:248px` (`:37`).

### Raggi

| Variabile | Valore | Uso in D | Riga |
|---|---|---|---|
| `--raggio-l` | 16px | pannello dal basso (`--drw-raggio:16px`) | `:33`, `:136` |
| `--raggio` | 12px | tasto «+» | `:33`, `:224` |
| `--raggio-s` | 8px | pulsanti (`--btn-raggio`), campi (`--campo-raggio`), leva dell'interruttore | `:33`, `:130-131`, `:575` |
| `--raggio-pieno` | 999px | pillole e pastiglie (`--pill-raggio:999px`) | `:33`, `:132` |
| Sezioni, righe, barre del budget, spunte, segni «rata», gettoni di voto | 0 | angoli vivi | `:128-129`, `:133-134`, `:467`, `:662` |

### Bordi, ombre e filtri delle sezioni (`--sch-*`)

| Variabile | Valore in D | Riga |
|---|---|---|
| `--sch-sfondo` | `#000` (copre lo sfondo 3D: le cifre non stanno mai sopra la rete, `:244`) | `:128` |
| `--sch-bordo` | `0 solid transparent` (nessun bordo laterale) | `:128` |
| `--sch-bordo-alto` | `1px solid #333333` (`var(--bordo-forte)`) | `:128` |
| `--sch-raggio` | `0` | `:128` |
| `--sch-ombra` | `none` | `:128` |
| `--sch-filtro` | `none` (niente vetro) | `:128` |
| `--sch-pad` | `16px 0 8px` (`var(--s4) 0 var(--s2)`) | `:128` |
| `--sch-gap` | `48px` (`var(--s7)`) fra sezioni impilate | `:128` |
| Colonne da 1024px | `5fr / 7fr`, spazio `72px` (`var(--s8)`) | `:256`, `:258` |

Ombre definite altrove: tasto «+» `0 8px 24px rgba(0,0,0,.6)` (`:220`); avviso a scomparsa `0 12px 40px rgba(0,0,0,.7)` (`:717`); pannello in D nessuna (`--drw-ombra:none`, `:136`).

## 4. Componenti

### Testata di pagina
Etichetta 14px in prosa tenue, poi il titolo serif 400 da 36px, interlinea 1.08 (`:229`, markup `:1154`); frase sotto in `--t-md` tenue, larga al massimo 60 caratteri (`:230`). In D la testata chiude con `padding-bottom:16px` e un filetto `1px solid #333333` (`:233`).

### Blocco / sezione
- Forma: vedi `--sch-*` sopra (`:245`).
- **Etichetta unica:** in D l'etichetta sopra il titolo di sezione è nascosta (`:252`); il blocco ha solo il titolo serif 400 da 26px, interlinea 1.15 (`:250`) e, a destra sulla stessa linea di base, il meta in mono 11px fioco (`:238`, markup `:1159`).
- Spazio fra testata e contenuto: 16px (`:248`).
- Stato vuoto: titolo serif `--t-lg`, testo `--t-md` tenue, pulsante sotto a 12px (`:261-263`).

### Confronto col mese scorso (forma corta)
- Una riga sola, senza andare a capo (`:307`): freccia 14px + percentuale in grassetto + «·» + differenza in euro + «su <mese>» (markup `:1280`; il testo lungo è nascosto, `:308-309`).
- Carattere: 400 `--t-sm` (13px) interlinea 1.5, mono, cifre tabellari (`:297`).
- Colore: **verde** `#b6f36a` se la spesa è scesa; **tenue** `#a1a1a1` con la freccia ruotata di 180° se è salita (`:297-301`). I separatori sono fiochi (`:299`).
- Nota sotto: «Confronto con <mese> allo stesso giorno del mese», blocco a capo, 8px sopra, `--t-xs` fioco (`:310`, markup `:1281`).
- Senza dati del mese prima: frase tenue che può andare a capo, senza freccia (`:311`, `:1282`).

### Cifra del mese
Mono 400, 52px, interlinea 1, `-.03em`, `#f2f2f2`, nessuna ombra; il «€» accanto a `.42em`, tenue, peso 500 (`:295-296`). Righe di dettaglio sotto: `--t-sm` tenue, valori in `--testo` peso 500, verdi dove sono valori (`:313-315`).

### Righe del registro
- Colonne in D: `22px 3.6rem minmax(0,1fr) auto` (filo, data, voce, importo) (`:457`); da 600px `22px 4rem minmax(0,1fr) minmax(0,8rem) 6.5rem` con la categoria in colonna propria (`:461-463`).
- Altezza minima 48px (`--riga-alt`), angoli vivi, divisorio `1px solid #242424` (`:129`, `:418`); il registro apre con un filetto `#333333` (`:458`).
- Data in mono `--t-sm` tenue (`:422`); voce fino a due righe, poi puntini (`:425`); sotto-riga `--t-xs` fioco (`:428`); importo mono 400 `--t-md`, allineato a destra, verde se è un'entrata (`:433-434`).
- Intestazione di colonna: alta 36px, mono 500 `--t-xs`, `.06em`, maiuscole, fioca, filetto `#333333` (`:435`).
- Riga appena aggiunta: fondo verde tenue che sfuma in 1400ms con una discesa di 8px (`:439-440`).
- Piede con i totali: filetto `#333333`, mono `--t-xs`, numeri in `--t-sm` (`:441-443`).
- Valuta nascosta in riga (`:465`); segno «rata» ad angoli vivi, bordo verde `rgba(182,243,106,.35)` (`:431`, `:467`).

### Il filo (lega le spese di uno stesso budget)
Sta nella colonna vuota di 22px a sinistra, mai dietro le cifre (`:483`). Tratto verde `#b6f36a` (`:485-486`). In D: tutti i gruppi visibili a opacità .32, tratto 1.6, nodi di raggio 2.5px (`:493-495`); il gruppo scelto a .9 con `drop-shadow(0 0 2px rgba(182,243,106,.7))` (`:496`); al passaggio quello puntato a 1 con doppio alone (`:498`) e gli altri a .12 (`:497`). Transizioni di 200ms (`:484`).

### Budget
Voce con divisorio `#242424`, nome peso 500, quota `--t-sm` mono tenue con il restante in verde (rosso se sforato) (`:375-380`). Barra alta 2px, angoli vivi, fondo `#333333`, riempimento verde, rosso se oltre (`:133`, `:387-389`); cresce da sinistra in 900ms (`:388`, `:390`). Budget legato al filo: nome verde e barra con `--luce-secondario` `0 0 20px -6px rgba(182,243,106,.4)` (`:38`, `:385-386`).

### Avvisi in home
Lista con filetto `#242424` (`:329`); voce alta almeno 48px, `--t-md` (`:319`); icona tenue, verde se «nuovo» (`:339`); pallino «nuovo» 10px verde che respira (2400ms) (`:326-328`, `:342`).

### Pillole (categorie) e pastiglie (filtri)
Alte 48px, `0 16px`, `--t-sm`, raggio pieno, tenui (`:539`, `:554`). In D senza bordo, con contorno `0 0 0 .5px rgba(255,255,255,.18)` e peso 500 (`:546`, `:562`); scelta: fondo `--accento-tenue`, contorno interno `1px #4c8dff` (`:547`, `:563`). Fuoco sulla pillola: come il fuoco generale (`:542`).

### Segmenti (spesa/entrata)
Bordo `#333333`, raggio 8px, voci alte 48px `--t-sm` tenui; scelta: fondo blu tenue e riga blu di 2px sotto (`:285-288`).

### Pulsanti
| Tipo | Aspetto | Riga |
|---|---|---|
| Primario | fondo `#4c8dff`, testo `#04122e`, peso 600, `--t-md`, alto 48px, `0 24px`, raggio 8px, icona 18px | `:266-267`, `:130` |
| Primario al passaggio | alone `0 0 0 4px rgba(76,141,255,.14)` | `:268` |
| Secondario | trasparente, testo `#f2f2f2`, bordo `#333333`; al passaggio bordo blu | `:270-271` |
| Distruttivo | trasparente, testo `#ff9b9b`, bordo `rgba(255,155,155,.45)`; al passaggio bordo `#ff9b9b` | `:272-273` |
| Collegamento | blu, sottolineato a 3px, peso 500, alto 48px | `:274` |
| Solo icona | 48×48 | `:275` |
| Disabilitato | `aria-disabled` o secondario disabilitato: opacità .55, cursore vietato; primario disabilitato durante il salvataggio: cursore d'attesa | `:269`, `:277` |
| Fuoco (tutti) | `outline:2px solid #4c8dff` (`--contorno-fuoco`), scostato di 2px, nessun anello (`--anello-fuoco:none`) | `:135`, `:150` |
| Premuto | non definito nel prototipo per D (lo `scale(.97)` è solo di C, `:278`) | |

### Campi
Etichetta del campo: 500 `--t-xs` interlinea 1.2, prosa (`--f-etichetta`), tenue, senza maiuscole (`:517`). Campo: alto 48px, `0 12px`, fondo `#000`, bordo `1px #333333`, raggio 8px, `--t-base` (`:131`, `:520`); fuoco: bordo blu e alone `0 0 0 3px rgba(76,141,255,.14)` (`:522`); errato: bordo `#ff9b9b` (`:524`), messaggio sotto `--t-sm` rosso (`:530`). Importo nel pannello: alto 64px, mono 400 26px, allineato a destra (`:528`). Interruttore 44×26, raggio 8px (pomello 4px), acceso blu (`:565-575`). Spunte 18px, angoli vivi, spuntate in blu (`:134`, `:633-636`).

### Pannello «Segna una spesa»
- **Sotto 900px, dal basso:** largo quanto lo schermo, alto al massimo 92vh, fondo `#121212` (`--drw-sfondo:var(--superficie)`), filetto alto `#333333`, raggio 16px sui due angoli alti, nessuna ombra, `12px 16px` di margine interno (`:136`, `:586`). Maniglia 44×5px `rgba(255,255,255,.22)` (`:136`, `:588`, `:597`).
- **Da 900px, da destra:** largo `min(440px, 100vw - 48px)`, a tutta altezza, filetto sinistro `#333333`, angoli vivi (`--drw-raggio-lato:0`), margine interno `64px 24px 32px`, nessuna maniglia (`:589-591`).
- Entra e esce in 560ms con la curva di moto (`:586-587`); velo `rgba(0,0,0,.72)` in dissolvenza (`:583`).
- Testata: etichetta 14px + titolo serif 26px (`:600`, markup `:766`).
- **Attesa al salvataggio:** «Salva» si disabilita, mostra la rotella (16px, bordo 1.5px, giro in 900ms) e la scritta «Salvo…»; tutti gli altri campi si disabilitano; dopo 1200ms il pannello si chiude e compare l'avviso a scomparsa; un secondo click non crea una seconda voce (`:280-282`, `:1741-1757`).
- Avviso a scomparsa: fondo `#1b1b1b`, bordo `#333`, raggio 8px, `--t-sm`, parola chiave in verde; sale di 12px; resta 2800ms; sotto 900px a 128px dal fondo, sopra centrato sull'area del contenuto a 24px dal fondo (`:717-720`, `:1670`).
- Eliminazione: in una zona separata con filetto e 24px sopra (`:580`); conferma in un riquadro rosato a parte (`:577-579`).

### Navigazione
- **Sotto 900px:** barra in basso a cinque voci, fondo `#000`, filetto alto `#242424`, voci alte 60px, icone 22px, nome `--t-xs` tenue; voce attiva in `#f2f2f2` con riga blu di 2px in alto (`:137`, `:199-204`). In testa una striscia alta 60px col selettore dello spazio e l'avatar (`:180`).
- **Da 900px:** barra laterale larga 248px, fondo `#000`, filetto destro `#242424` (`:187`); marchio serif `--t-xl` (`:189`); voci alte 48px, `--t-md`, tenui; attiva: testo pieno, fondo `rgba(255,255,255,.06)`, riga blu di 2px a sinistra (`:191-194`); sottovoci `--t-sm` rientrate (`:195`).
- Nessun vetro: `--nav-filtro:none` (`:137`).

### Tasto «+»
Solo sotto 900px, in Home e Spese: 56×56, fondo `#4c8dff`, icona 24px `#04122e`, raggio 12px in D, a 16px dal bordo destro e 76px dal fondo (sopra la barra), ombra `0 8px 24px rgba(0,0,0,.6)` (`:220-224`, markup `:759`). Da 900px il suo posto lo prende il pulsante «Segna una spesa» in testata (`:1150`).

## 5. Sfondo neurale 3D

| Parametro | Valore | Riga |
|---|---|---|
| Superficie | un `<canvas id="neurale">` fisso dietro tutto, `z-index:0`, non cliccabile | `:153`, `:744` |
| Nodi | 160, in un ellissoide di semiassi 2.0 × 1.2 × 1.5; in Eton 320 (telefono ×.6), semiassi 3.2 × 1.8 × 3.2 | `:1000`, `:1010`; Eton `wwwroot/js/sfondo-neurale.js:31-32` |
| Collegamenti | distanza massima .5, al massimo 4 per nodo, cercati una volta con una griglia spaziale; in Eton distanza massima .65 | `:1000`, `:1012-1028`; Eton `wwwroot/js/sfondo-neurale.js:34-35` |
| Camera | distanza 3.5, rotazione lentissima (`t * .03`), inclinazione .24; in Eton distanza 2.6, `t * .04`, inclinazione `.20 + .08 sin(t * .07)` | `:1000`, `:1046-1047`; Eton `wwwroot/js/sfondo-neurale.js:33`, `:192-193` |
| Nebbia | lontano = tenue (fattore da .06 a 1); in Eton nebbia esponenziale con i lontani, `exp(-.35 × max(0, prof − 1.5))`; dissolvenza (smoothstep fra .3 e .8) dei vicinissimi sull'alpha di nodi, alone, fili e viaggiatori; nodi con prof < .3 saltati | `:1057`; Eton `wwwroot/js/sfondo-neurale.js:196-215` |
| Fotogrammi | 30 al secondo (scarta i fotogrammi a meno di 32ms) | `:1042` |
| Densità dei pixel massima | 1.5 | `:1032` |
| Intensità (opacità del canvas) in D | `.24` (`--neurale-intensita`) | `:139`, `:991`; Eton `wwwroot/css/app.css:287-289` |
| Tinta di nodi e fili in D | `#4c8dff` (`--neurale-tinta`) | `:139` |
| Colore degli impulsi in D | `#729842` (`--neurale-impulso`) | `:139`; Eton `wwwroot/css/app.css:287-289` |
| Impulsi | al massimo 3 insieme, uno ogni 1.8–4.6 s (primo dopo 1.4 s), in luce additiva (`lighter`); in Eton non ci sono: li sostituiscono i viaggiatori, sul 6% dei fili, al massimo 40 (telefono 16), dischi pieni `luce` in source-over | `:996`, `:1084-1088`; Eton `wwwroot/js/sfondo-neurale.js:37`, `:116-123`, `:262-275` |
| Fili | quattro fasce di profondità, opacità `.3 + fascia × .23`, spessore 1.25; in Eton otto fasce di k, opacità `.08 + .34 × k`, spessore `CAM / prof` fra .5 e 3, curvi (Bézier) | `:1064-1076`; Eton `wwwroot/js/sfondo-neurale.js:216-245` |
| Parallasse | col puntatore del mouse; su telefono con l'inclinazione e lo scorrimento; in Eton lo scorrimento è smorzato (`sc += (scrollY − sc) × .06`) | `:1046`, `:1109-1116`; Eton `wwwroot/js/sfondo-neurale.js:188`, `:192` |
| Fermo | a scheda nascosta | `:1105-1107` |
| Cambio d'intensità | dissolvenza 600ms | `:153` |
| Seme | `20261206` (rete sempre uguale) | `:1001` |

**Deroga al prototipo (decisa 2026-12-07, unità 09, da ratificare):** su richiesta dell'utente, che sull'app pubblicata vedeva appena lo sfondo e lo voleva più tridimensionale, come nei riferimenti (SLY: `handoff/09-sfondo-visibile/specifica-ui-sly.md`), il disegno di Eton non è quello del prototipo; l'utente ha scelto il disegno B fra quattro varianti. Prototipo: intensità .12 con tetto .18; impulso `#b6f36a` in luce additiva (`lighter`); 160 nodi, fili retti in quattro fasce `.1 + fascia × .18`, spessore 1; nodi con alpha `.2 + .8k` e raggio `.5 + 1.7k`; bagliore dell'impulso con r `4 + 9k` e stop .4/.3; scia dell'impulso spessa 1.2; nessun campo di particelle, nessuna vignetta. Eton, disegno B «dentro la rete» (`wwwroot/js/sfondo-neurale.js`): 320 nodi (telefono ×.6) in un ellissoide 3.2 × 1.8 × 3.2, camera a 2.6, collegamenti a distanza .65 (al massimo 4 per nodo); nodi con alpha `(.5 + .5k) × h` (h = dissolvenza smoothstep dei vicinissimi) e raggio `1.4 × CAM / prof` più un respiro di .35 px (`wwwroot/js/sfondo-neurale.js:246-261`), e un alone (disco largo e fioco, senza sfocatura) per quelli a prof < 1.3 sul desktop (`wwwroot/js/sfondo-neurale.js:251-256`); fili curvi, Bézier con curvatura ±`.16 + .03 sin(t × .4 + φ)` della lunghezza, in otto fasce, opacità `.08 + .34k`; viaggiatori verdi (`luce`) sul 6% dei fili, al massimo 40 (telefono 16) (`wwwroot/js/sfondo-neurale.js:262-275`); campo di particelle davanti alla rete (fino a 200, `tinta`, alpha .15–.5, deriva 2,7 px/s, parallasse opposta) (`wwwroot/js/sfondo-neurale.js:127-138`, `:276-287`); vignetta nera, trasparente fino al 52% del raggio e poi fino ad alpha .42 (`wwwroot/js/sfondo-neurale.js:154-158`, `:288-290`); scroll smorzato. Il tetto di luminanza è invariato: solo source-over, solo `tinta`, `luce` e nero, alpha in [0, 1], intensità .24 (commento del blocco «sfondo neurale» di `wwwroot/css/app.css`): il tetto è la luminanza del fondo per il testo fioco, che deve restare a 4,5:1. Annullare: ripristinare `wwwroot/js/sfondo-neurale.js` dal commit 8b0fb49 (disegno di prima) o rimettere i valori del prototipo, sapendo che con intensità sopra .24 o con la luce additiva il testo fioco sul fondo scende sotto 4,5:1.

Le superfici delle sezioni sono nere piene (`--sch-sfondo:#000`): la rete si vede solo nei margini, mai sotto le cifre (`:244`).

## 6. Movimento

| Variabile / effetto | Valore | Riga |
|---|---|---|
| `--curva-dissolvenza` (opacità, colori) | `cubic-bezier(.25,1,.5,1)` | `:40` |
| `--curva-moto` (spostamenti) | `cubic-bezier(.16,1,.3,1)` | `:41` |
| `--durata-passaggio` (hover, cambi di stato) | 200ms | `:42` |
| `--durata-ingresso` in D | 380ms | `:138` (base `:43`) |
| `--passo-ingresso` (scalino fra voci che entrano, fermo alla sesta) | 80ms | `:44`, `:157` |
| `--durata-disegno` (barre, grafici) | 900ms | `:45` |
| `--durata-pannello` | 560ms | `:46` |
| `--salita` (quanto sale una voce che entra) | 8px | `:47` |
| Ingresso | opacità con la curva di dissolvenza + salita con la curva di moto | `:157-159` |
| Riga appena aggiunta | 1400ms | `:439` |
| Pallino «nuovo» | respiro 2400ms, ciclico | `:327-328` |
| Rotella | 900ms lineare, ciclica | `:280` |
| Avviso a scomparsa | 2800ms visibile | `:1670` |
| Attesa del salvataggio | 1200ms | `:1741-1757` |

**L'app non rispetta `prefers-reduced-motion`, per scelta del proprietario: non si aggiunge quel blocco.** Il prototipo spegne gli ingressi solo con la sua classe interna `.no-ingresso` (`:160`).

## 7. Divieti e regole d'uso

1. **Nessun testo da leggere sotto i 12px.** (Nel prototipo `--t-xs` è 11px; nella guida 12px: vedi la deroga nella sezione 3.)
2. **Un'etichetta sola per blocco:** la sezione ha il titolo e, se serve, il meta; l'etichetta sopra il titolo di sezione non c'è (`:252`).
3. **Le azioni distruttive stanno staccate da «Salva»**, in una zona propria con filetto e 24px sopra, e chiedono conferma in un riquadro a parte (`:577-580`).
4. **Niente neon né bagliori colorati.** Il riferimento SLY ottiene la luce con la luce additiva su nero pieno, non con aloni. Le sole luci colorate ammesse sono quelle che D già definisce: il filo scelto o puntato (`:496-498`), la barra del budget legato (`:386`), il pallino «nuovo» (`:328`), gli impulsi dello sfondo (`:1088`; in Eton dal 2026-12-07 sono «viaggiatori» verdi sui fili, dischi pieni in source-over, non luce additiva: vedi la deroga nella sezione 5). Non se ne aggiungono altre; niente vetro (`--sch-filtro`, `--drw-filtro`, `--nav-filtro` tutti `none`).
5. **Contrasto del testo almeno 4,5:1.** Il grigio più tenue, `#8a8a8a`, misura 6,08:1 su nero (`wwwroot/css/app.css:108`).
6. **Bersagli toccabili almeno 44px**; il prototipo usa 48px (`--tocco`, `:36`).
7. **Blu = premere, verde = constatare.** Il blu non segna valori, il verde non segna azioni (`:24-28`).
8. Le dieci semplificazioni d'uso (parole, voci tolte, ordine) sono **contenuto, non stile**: stanno in `handoff/analisi-2026-12-06/semplificazione.md`.

## 8. Com'è oggi l'app

Confronto con `wwwroot/css/app.css`, blocco `:root` (righe 84-241).

| Voce | Guida (prototipo) | app.css | Esito |
|---|---|---|---|
| Fondo `--sfondo` | `#000000` (`:15`) | `#000000` (`app.css:94`) | combacia |
| Superfici e bordi (`--sfondo-alt`, `--superficie`, `--superficie-alta`, `--bordo`, `--bordo-forte`) | `#0a0a0a`, `#121212`, `#1b1b1b`, `#242424`, `#333333` (`:16-20`) | stessi valori (`app.css:95-99`) | combacia |
| Tre livelli di testo | `#f2f2f2`, `#a1a1a1`, `#8a8a8a` (`:21-23`) | stessi (`app.css:102-115`) | combacia |
| Accento blu e derivati | `#4c8dff`, `rgba(76,141,255,.14)`, `#04122e` (`:24-26`) | stessi (`app.css:118-123`) | combacia |
| Accento verde e tenue | `#b6f36a`, `rgba(182,243,106,.12)` (`:27-28`) | stessi (`app.css:126-127`) | combacia |
| Errore | `#ff9b9b` (`:29`) | `#ff9b9b` (`app.css:130`) | combacia |
| Carattere di prosa | `"Inter",system-ui,…` (`:30`) | stesso (`app.css:138`) | combacia |
| Carattere mono | `"Plex Mono","IBM Plex Mono",ui-monospace,…` (`:31`) | `"Plex Mono",ui-monospace,…` (`app.css:139`) | da portare (manca `"IBM Plex Mono"`) |
| Carattere serif dei titoli | `--serif: ui-serif,Georgia,"Times New Roman",serif` (`:32`) | non c'è | da portare |
| Ruoli tipografici di D (`--f-titolo` serif 400, `--f-cifra`/`--f-num` mono 400, `--f-etichetta` prosa 500 14px, `--t-titolo-pagina` 36px, `--t-titolo-sezione` 26px) | `:124-127` | non ci sono | da portare |
| Scala dei testi `--t-xs`…`--t-3xl` | 11/13/15/16/20/26/36/52px (`:35`) | stessa (`app.css:179-186`) | combacia da `--t-sm` in su; `--t-xs` da portare: 11px → 12px (deroga, sezione 3) |
| Etichetta a 14px | `--t-etichetta:14px` (`:125`) | non c'è; il commento di `app.css:179` dice micro-etichette a 11px maiuscole in mono | da portare |
