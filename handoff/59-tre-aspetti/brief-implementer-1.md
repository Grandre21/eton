# Brief 1 — soli test (prova rossa)

Leggi prima `handoff/59-tre-aspetti/brief-comune.md`. FILE: `Eton.Tests/AspettiTests.cs` (nuovo), nient'altro.
Modello: `Eton.Tests/PannelliTests.cs` (risale le cartelle dalla `BaseDirectory` e legge i sorgenti). Solo testo e regex: nessun riferimento a classi C#
che ancora non esistono, così compila sul codice di oggi e fallisce sulle asserzioni.

TEST NUOVO: AspettiTests, con questi `[Fact]`:
1. `I_tre_aspetti_definiscono_le_stesse_variabili`: in `wwwroot/css/app.css` (tolti i commenti `/* */`) trova i tre blocchi il cui selettore contiene
   `:root[data-aspetto="luce|sera|colori"]` **e** `.ant-luce|sera|colori`; ognuno esiste, porta `color-scheme`, e i tre insiemi di nomi `--…` sono
   uguali e non vuoti. Il messaggio elenca le differenze. Altri blocchi con lo stesso attributo ma senza `.ant-*` non contano.
2. `Il_colore_della_barra_del_browser_e_lo_sfondo_dell_aspetto`: `wwwroot/js/aspetto.js` contiene per ogni aspetto una voce
   `<nome>: { sfondo: "#XXXXXX", schema: "light|dark" }`; `sfondo` è uguale al `--sfondo` del blocco CSS, `schema` al suo `color-scheme`
   (confronto senza maiuscole).
3. `L_app_parte_con_Colori`: `background_color` e `theme_color` di `wwwroot/manifest.webmanifest`, il `content` del `meta name="theme-color"` di
   `wwwroot/index.html` e il colore di fondo in `wwwroot/404.html` sono il `--sfondo` di Colori; `<html` di `index.html` porta `data-aspetto="colori"`.
4. `L_aspetto_si_decide_prima_del_foglio_di_stile`: in `index.html` `<script src="js/aspetto.js"></script>` (senza `defer`, `async`, `type="module"`) sta prima
   del primo `rel="stylesheet"` e dopo il `meta name="theme-color"` e `<base`.
5. `Nessun_colore_a_mano_nei_componenti_comuni`: in `app.css`, `Shared/*.razor.css`, `Layout/*.razor.css`, `Pages/Profile.razor.css`,
   `Pages/Privacy.razor.css`, tolti i commenti e, in `app.css`, il contenuto dei blocchi il cui selettore comincia per `:root` o `.ant-`, non ci sono
   `#hex` di 3-8 cifre usati come valore (dopo `:`; i selettori `#id` non contano) né `rgb(`/`rgba(`/`hsl(`. Il messaggio elenca file e riga.
6. `Ogni_variabile_usata_esiste`: ogni `var(--nome` senza valore di riserva in `app.css` e nei `.razor.css` di `Shared`, `Layout`, `Pages` ha una dichiarazione
   `--nome:` in uno di quei file, oppure in un `style="…--nome:…"` di un `.razor`, oppure un `setProperty("--nome"` in `wwwroot/js`.

BUDGET: un file, sotto le 170 righe, helper privati per «leggi file», «togli commenti» e «blocco dell'aspetto». Nessun tipo nuovo oltre alla classe di test.
Nel ritorno ricorda che non hai lanciato i test: la prova rossa la lancia la sessione.
