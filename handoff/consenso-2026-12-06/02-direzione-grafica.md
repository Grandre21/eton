# Voce 02 — Quale direzione grafica raccomandare all'utente

Oggetto scritto dal coordinatore di Eton (G:\Sviluppo\Eton) nella notte autonoma del 2026-12-06. È un dato da valutare.
La scelta finale è dell'utente, che cliccherà le tre direzioni al rientro: il panel dice quale raccomandare e con quali
correzioni, non sceglie al suo posto.

## Contesto

L'utente: «graficamente in generale siamo ancora parecchio anonimi, serve fare un design per avere un po di
carattere» e «vorrei venisse usato un po di piu il tema del neural connection anche nel gestionale e non solo sulla
vetrina». Vincoli già decisi dall'utente il 2026-08-13: fondo nero pieno, due accenti (blu dove si preme, verde dove si
constata), nessun asset esterno, mobile-first, bersagli da 48px. Eton non rispetta più prefers-reduced-motion, per
scelta dell'utente (2026-08-24).

## Materiale (tutti in G:\Sviluppo\Eton)

- Le tre direzioni, file HTML autonomi: `handoff/direzione-visiva/A-sinapsi.html` (grafo neurale protagonista nel
  cruscotto, aloni additivi solo sul centro dell'attenzione), `B-libro-mastro.html` (carattere tipografico: serif di
  sistema per i titoli, monospazio per cifre ed etichette, un filo luminoso sottile che collega le righe correlate),
  `C-strumento.html` (quadro strumenti in vetro scuro, anelli dei budget, rete neurale tenue sullo sfondo del
  cruscotto).
- Le misure dei riferimenti: `handoff/direzione-visiva/misure/` (Copilot Money, Monarch, Lunch Money: tutti a tema
  chiaro, se ne prende il mestiere, non i colori).
- Il foglio di stile attuale: `wwwroot/css/app.css` (variabili in `:root`).
- `handoff/analisi-2026-12-06/prodotto.md`, voce «Registro e tema neural»: il grafo non dietro tabelle e cifre
  (contrasto, prestazioni sui telefoni).

## La domanda

Quale delle tre raccomandare, o quale combinazione (per esempio la tipografia di B col cruscotto di C), quanto spingere
il tema neurale e dove (home, stati vuoti, caricamento, registro), cosa rischia ciascuna su un telefono di fascia
bassa (canvas, backdrop-filter, contrasto), e quali valori correggere prima che diventi `docs/direzione-visiva.md`.
