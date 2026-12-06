# Misura di https://www.copilot.money/ — 2026-12-06

Ricognitore `ui-recon`, browser integrato, home a 1024 px, `getComputedStyle` e `getAnimations`. Dato di riferimento:
non entra in un brief come `SPECIFICA-UI` (`regole/direzione-visiva.md`).

**Il sito è chiaro** (`color-scheme: light only`), non nero.

## Tavolozza
- Fondo #fff con gradiente orizzontale tenue (rgb 236,243,254 al centro), body #f1f7fe; card rgba(255,255,255,.9).
- Testo primario #143352 (navy, non nero); secondario 70% del primario, terziario 50% (color-mix); attenuato #8b95ac.
- Accento azioni #437cef; anello di fuoco 2px solid #437cefb3, offset 2px.
- Positivo #008a33 (entrate), #0f9a42 (+%), #00c14a (badge pieno, testo bianco). Negativo #d9431f / #d23a3c, **solo per sforamenti e avvisi**: l'uscita ordinaria resta nel colore del testo.
- Bordo rgba(10,14,20,.10), spesso come anello in box-shadow invece di border.
- Categorie: tinte sature (#ff0f5f, #02afac, #6d45d9, #f58000, #e5a11a) solo su chip e barre, con alone della stessa tinta.

## Caratteri
- Matter variabile (430-790), ripiego ui-sans-serif/system-ui; monospazio Geist Mono / JetBrains Mono 500 per dettagli.
- H1 64/80 peso 600, -0.5px; H2-H3 48/55 600 -0.5px; sottotitolo 24/30 e 20/30 peso 500; corpo 16 peso 430;
  pulsanti 16/20 500; didascalie 14/20 550 (+0.1-0.14px), etichette 13/18 500, badge 10.5/17 600 (+0.45px).
- Pesi 430, 500, 550, 600; mai 700+.
- Cifre: `tabular-nums` e `lnum` sugli importi, set stilistico ss07.

## Spazi
- Griglia 12 colonne, margine 64, gutter 32, max 1312; sezioni 80px in verticale.
- Raggi 40/32/24/16/12, pill 999 per chip e pulsanti; pulsante 44px di altezza, padding 8×20.
- Ombre a strati tinte del contenuto: anello .5px + 0 1px 2px + 0 4px 12px, alpha .05-.07. Pulsante primario con
  luce interna rgba(255,255,255,.22) 0 1px 0 inset e alone dell'accento 0 4px 14px a .2.

## Denaro
- Elenco 14px peso 500; entrata in verde col segno, uscita col «-» nel colore del testo.
- Cifra grande 33.6px peso 600; aggregati senza decimali, singoli con 2; assi 13.2px 600 attenuati, abbreviati ($750k).
- Badge di stato «$8 under» 10.5px su verde pieno, raggio 3 3 3 0.

## Grafici
- Barre larghe ~12px, raggio superiore 4.8px, colori pieni per categoria; linee SVG 1.5px, estremi arrotondati,
  disegnate con `stroke-dashoffset` (1.1-1.7s).

## Movimento
- Due curve sole: cubic-bezier(.25,1,.5,1) (quart) e cubic-bezier(.16,1,.3,1) (expo).
- Hover colore 0.16s; righe di lista sfondo 0.24s quart; pulsanti transform 0.36s expo, pressione scale(.98).
- Ingresso: opacity + translateY(6-10px), 0.5-0.9s, scalini di 0.08s fra elementi fratelli.

## Tre cose da prendere senza copiare
1. Il bordo come anello d'ombra a 0.5px più ombre tinte; su nero pieno: linea sottile rgba(255,255,255,.08) e alone
   tinto solo sugli elementi attivi.
2. Importi con pesi 500-600 e cifre tabulari; il colore dice lo stato (entrata, sforamento), non l'uscita.
3. Una famiglia sola di curve, ingresso che sale di 6-10px con scalini di 0.08s, linee dei grafici disegnate.
