// BL0006: RenderTreeFrame è un tipo «riservato al framework» per i componenti, ma qui serve proprio a
// leggere ciò che la scheda emette: è l'unico modo di provare il clic su un pulsante senza un browser.
#pragma warning disable BL0006

using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Eton.Models;
using Eton.Services;
using Eton.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Eton.Tests;

public class SchedaCartaTests
{
    private static readonly Guid Spazio = Guid.NewGuid();

    private static Card Carta(string nome)
        => new() { Id = Guid.NewGuid(), SpaceId = Spazio, Name = nome, OpeningBalanceOn = new DateTime(2026, 1, 1) };

    private static CardTransferRule Mensile(Card da, Card a, DateTime inizio)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = da.Id, ToCardId = a.Id, Mode = ModoPassaggio.Fisso, Amount = 40,
            Cadence = CadenzaPassaggio.Mensile, DayOfMonth = 13, StartsOn = inizio
        };

    private static Dictionary<string, object?> Parametri(Card carta, DatiCarte dati, EventCallback<(CardTransferRule? Regola, ElementReference Riferimento)> passaggio)
        => new()
        {
            [nameof(SchedaCarta.Voce)] = new VoceCarta(carta, null, 0),
            [nameof(SchedaCarta.Dati)] = dati,
            [nameof(SchedaCarta.NomeDi)] = new Func<Guid?, string?>(_ => null),
            [nameof(SchedaCarta.OnPassaggio)] = passaggio
        };

    // Il ciclo dei passaggi non aveva @key: con una regola nuova davanti a quella già a schermo, Blazor riusava il primo
    // pulsante per la nuova, il suo riferimento non entrava nel dizionario e il clic lanciava KeyNotFoundException.
    [Fact]
    public async Task Un_passaggio_aggiunto_davanti_a_quello_che_c_era_si_apre_dal_suo_pulsante()
    {
        var conto = Carta("Conto"); var casa = Carta("Casa");
        var vecchia = Mensile(conto, casa, new DateTime(2026, 8, 1));
        var nuova = Mensile(conto, casa, new DateTime(2026, 9, 1));
        var passati = new List<(CardTransferRule? Regola, ElementReference Riferimento)>();
        var passaggio = EventCallback.Factory.Create<(CardTransferRule? Regola, ElementReference Riferimento)>(this, x => passati.Add(x));
        var servizi = new ServiceCollection()
            .AddSingleton((CarteRepository)RuntimeHelpers.GetUninitializedObject(typeof(CarteRepository)))
            .BuildServiceProvider();
        using var banco = new Banco(servizi);

        await banco.Rendi(Parametri(conto, new DatiCarte([conto, casa], [], [], []) { Passaggi = [vecchia] }, passaggio));
        // I passaggi stanno sotto «Altro».
        await banco.Clic(await banco.ClicAltro());
        await banco.Rendi(Parametri(conto, new DatiCarte([conto, casa], [], [], []) { Passaggi = [nuova, vecchia] }, passaggio));

        await banco.Clic((await banco.ClicPassaggi())[0]);
        await banco.Clic((await banco.ClicPassaggi())[1]);

        Assert.Equal(2, passati.Count);
        Assert.Same(nuova, passati[0].Regola);
        Assert.False(string.IsNullOrEmpty(passati[0].Riferimento.Id));
        Assert.Same(vecchia, passati[1].Regola);
        Assert.NotEqual(passati[0].Riferimento.Id, passati[1].Riferimento.Id);
    }

    // Un renderer minimo di Blazor: niente schermo, gli errori risalgono al test con il loro stack.
    private sealed class Banco : Renderer
    {
        private int radice = -1;

        public Banco(IServiceProvider servizi) : base(servizi, NullLoggerFactory.Instance) { }

        public override Dispatcher Dispatcher { get; } = Dispatcher.CreateDefault();

        protected override void HandleException(Exception exception) => ExceptionDispatchInfo.Capture(exception).Throw();

        protected override Task UpdateDisplayAsync(in RenderBatch renderBatch) => Task.CompletedTask;

        public Task Rendi(Dictionary<string, object?> parametri) => Dispatcher.InvokeAsync(async () =>
        {
            if (radice < 0) radice = AssignRootComponentId(InstantiateComponent(typeof(SchedaCarta)));
            await RenderRootComponentAsync(radice, ParameterView.FromDictionary(parametri));
        });

        public Task Clic(ulong gestore) => Dispatcher.InvokeAsync(() => DispatchEventAsync(gestore, null, new MouseEventArgs()));

        // I gestori del clic dei pulsanti dei passaggi, nell'ordine a schermo: i soli button con classe «riga-s» e senza aria-expanded.
        public Task<List<ulong>> ClicPassaggi() => Gestori("riga-s", conEspansione: false);

        // «Altro»: il solo button «btn» con aria-expanded.
        public async Task<ulong> ClicAltro() => Assert.Single(await Gestori("btn compatto", conEspansione: true));

        private Task<List<ulong>> Gestori(string cercata, bool conEspansione) => Dispatcher.InvokeAsync(() =>
        {
            var frame = GetCurrentRenderTreeFrames(radice);
            var gestori = new List<ulong>();
            for (var i = 0; i < frame.Count; i++)
            {
                if (frame.Array[i].FrameType != RenderTreeFrameType.Element || frame.Array[i].ElementName != "button") continue;
                string? classe = null; ulong clic = 0; var espanso = false;
                for (var j = i + 1; j < frame.Count && frame.Array[j].FrameType == RenderTreeFrameType.Attribute; j++)
                {
                    var nome = frame.Array[j].AttributeName;
                    if (nome == "class") classe = frame.Array[j].AttributeValue as string;
                    else if (nome == "aria-expanded") espanso = true;
                    else if (nome == "onclick") clic = frame.Array[j].AttributeEventHandlerId;
                }
                if (classe == cercata && espanso == conEspansione && clic != 0) gestori.Add(clic);
            }
            return gestori;
        });
    }
}
