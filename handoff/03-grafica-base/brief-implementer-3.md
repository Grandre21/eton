Brief C — correzioni allo sfondo neurale (implementer, giro 3)

FILE: Shared/SfondoNeurale.razor · wwwroot/js/sfondo-neurale.js. Nient'altro.
1. (bug-hunter BH1, fondato) Corsa allo smontaggio: campo `private bool eliminato;` impostato a true come prima istruzione di DisposeAsync. In OnAfterRenderAsync: dopo l'await dell'import, se eliminato → modulo.DisposeAsync() e return (avvia non parte); dopo l'await di avvia, se eliminato → istanza.InvokeVoidAsync("ferma"), istanza.DisposeAsync(), modulo.DisposeAsync() e return. Tutto dentro il try/catch esistente. Commento breve sul perché (il componente sta nel layout, un redirect lo smonta mentre l'import è in volo).
2. (conformity CF1, fondato) Intestazione del modulo come banner `// ====` alla maniera di wwwroot/js/grafo-spazio.js:1-18, e JSDoc su avvia come grafo-spazio.js:20-26 (@param {HTMLCanvasElement} tela, @returns un oggetto con ferma(), da chiamare quando il componente si smonta). Il contenuto del commento resta lo stesso.
3. (backend-expert BE4, fondato) Togli il flag `finito` e il suo controllo: removeEventListener in ferma() basta, un ascoltatore tolto non viene più invocato.
4. (backend-expert BE5, fondato) I colori di ripiego scritti una volta sola: colori() passa come ripiego il valore corrente (tinta, luce) invece di riscrivere le terne.
NON TOCCARE la logica di disegno.
verifica: mcp__synapse__diagnostics su Shared/SfondoNeurale.razor; build e test li lancia l'orchestratore.
