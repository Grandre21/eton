Brief A — fogli di stile e navigazione (implementer, giro 1)

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (sezioni 1-4 e 7). WCAG: 2.1 AA. Niente prefers-reduced-motion.
FILE: wwwroot/css/app.css · Shared/Navigazione.razor.css · Layout/VetrinaLayout.razor.css · *.razor.css solo per corpi sotto 12px.
NON TOCCARE: .razor, Pages/ (salvo i .razor.css per i corpi sotto 12px), Services/, Models/, docs/, index.html; nessuna classe o variabile esistente rinominata o tolta; nessun @font-face nuovo.

1. :root — --mono con "IBM Plex Mono"; --serif: ui-serif, Georgia, "Times New Roman", serif; ruoli --f-titolo serif, --p-titolo 400, --sp-titolo -.02em, --t-titolo-pagina var(--t-2xl), --t-titolo-sezione var(--t-xl), --f-etichetta prosa, --t-etichetta 14px, --p-etichetta 500, --sp-etichetta 0, --col-etichetta tenue, --f-cifra mono, --p-cifra 400, --sp-cifra -.03em, --f-num mono, --p-importo 400; --t-xs .75rem (12px); --sch-sfondo #000, --sch-bordo-alto 1px solid var(--bordo-forte), --sch-raggio 0, --sch-ombra none, --sch-pad var(--s4) 0 var(--s2), --sch-gap var(--s7); movimento --curva-dissolvenza cubic-bezier(.25,1,.5,1), --curva-moto cubic-bezier(.16,1,.3,1), --durata-passaggio 200ms, --durata-ingresso 380ms, --passo-ingresso 80ms, --durata-disegno 900ms, --durata-pannello 560ms, --salita 8px; --neurale-intensita .12, --neurale-tinta #4c8dff, --neurale-impulso #b6f36a; --nav-sfondo #000, --velo-passaggio rgba(255,255,255,.04), --velo-attivo rgba(255,255,255,.06); --luce-accento 0 0 0 transparent; --ombra-accento 0 12px 40px rgba(0,0,0,.7).
2. html background var(--sfondo), body transparent (il canvas dello sfondo sta a z-index -1); line-height 1.5; .num se non esiste.
3. h1,h2,h3 dai ruoli (serif 400, -.02em); --corpo-titolo = --t-titolo-pagina, tolta la salita a --t-3xl da 40rem; resta il ramo 26rem; .nome-grande serif 400.
4. .testata: padding-bottom s4, filetto 1px bordo-forte, margin-bottom s5.
5. .etichetta-piccola/.etichetta-campo: prosa 500 --t-xs, interlinea 1.2, nessuna spaziatura né maiuscole, tenue.
6. .scheda con le --sch-*; .scheda h2 titolo serif 400 26px/1.15; .scheda.pericolo border-top-color errore-bordo; etichetta seguita da h2 dentro .scheda nascosta (guida §7 regola 2).
7. Nessun corpo sotto 12px: i relativi (.dato .95em, .88em, ...) portano max(var(--t-xs), …).
8. Navigazione a 900px: blocco @media (min-width: 900px) con barra laterale, area-contenuto, app-layout, solo-stretto; il resto a 64rem. Barra in basso: fondo #000, niente vetro, voci 60px, nome --t-xs tenue con puntini, attiva testo pieno + riga blu 2px in alto, niente pastiglia né alone. Laterale: 248px, fondo #000, filetto destro, marchio serif --t-xl 400 senza quadratino a gradiente, voci 48px --t-md tenui, raggio 0, hover velo .04, attiva velo .06 + riga blu 2px a sinistra, icone 20px.
9. VetrinaLayout.razor.css: .vetrina-layout { --f-titolo: var(--prosa); --p-titolo: 700; } (la vetrina resta in Inter).
