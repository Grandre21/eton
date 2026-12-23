using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using Eton;
using Eton.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<SupabaseService>();
builder.Services.AddSingleton<AuthStateService>();
builder.Services.AddSingleton<SpaceRepository>();
builder.Services.AddSingleton<SpaceStateService>();
builder.Services.AddSingleton<MarkdownRenderer>();
builder.Services.AddSingleton<NoteRepository>();
builder.Services.AddSingleton<CollectionRepository>();
builder.Services.AddSingleton<CollectionItemRepository>();
builder.Services.AddSingleton<ReviewRepository>();
builder.Services.AddSingleton<RecurringExpenseRepository>();
builder.Services.AddSingleton<ExpenseRepository>();
builder.Services.AddSingleton<BudgetRepository>();
builder.Services.AddSingleton<ExpenseCategoryRepository>();
builder.Services.AddSingleton<ChiaviAgenteRepository>();
builder.Services.AddSingleton<PassaggiRepository>();
builder.Services.AddSingleton<CarteRepository>();
builder.Services.AddSingleton(sp => new RottaRichiesta((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton(sp => new AllineatoreProfilo((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton(sp => new UltimaCarta((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton(sp => new RicordoIntervista((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton<IArchivioIntervista, ArchivioIntervista>();
builder.Services.AddSingleton<IArchivioProcedure, ArchivioProcedure>();
builder.Services.AddSingleton(sp => new RicordiGuide((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton(sp => new Aspetto((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));

await builder.Build().RunAsync();
