using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace Eton.Services;

/// <summary>
/// Identità dell'utente autenticato, letta dalla sessione Gotrue. Ogni metodo passa da
/// <see cref="SupabaseService.GetClientAsync"/>, che garantisce il bootstrap già avvenuto: le
/// pagine non devono sapere nulla dell'ordine di inizializzazione.
/// </summary>
public class AuthStateService
{
    private readonly SupabaseService _supabase;
    private readonly NavigationManager _navigation;
    private readonly SpaceStateService _spazi;
    private readonly AllineatoreProfilo _profilo;
    private readonly UltimaCarta _ultimaCarta;
    private readonly RicordiGuide _guide;

    public AuthStateService(SupabaseService supabase, NavigationManager navigation, SpaceStateService spazi, AllineatoreProfilo profilo, UltimaCarta ultimaCarta, RicordiGuide guide)
    {
        _supabase = supabase;
        _navigation = navigation;
        _spazi = spazi;
        _profilo = profilo;
        _ultimaCarta = ultimaCarta;
        _guide = guide;
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var client = await _supabase.GetClientAsync();
        return client.Auth.CurrentSession?.User is not null;
    }

    /// <summary>Id Gotrue dell'utente (<c>auth.users.id</c>): è l'<c>owner_id</c> di ogni risorsa.</summary>
    public async Task<string?> GetUserIdAsync()
    {
        var client = await _supabase.GetClientAsync();
        return client.Auth.CurrentSession?.User?.Id;
    }

    public async Task<string?> GetEmailAsync()
    {
        var client = await _supabase.GetClientAsync();
        return client.Auth.CurrentSession?.User?.Email;
    }

    /// <summary>Nome visualizzato: nome completo Google, con ripiego sull'email.</summary>
    public async Task<string?> GetDisplayNameAsync()
    {
        var client = await _supabase.GetClientAsync();
        return IdentitaGoogle.NomeDa(client.Auth.CurrentSession?.User);
    }

    /// <summary>La foto dell'account Google, passata dallo stesso controllo di quelle degli altri (<see cref="SpaceRepository.AvatarAmmesso"/>).</summary>
    public async Task<string?> GetFotoAsync()
    {
        var client = await _supabase.GetClientAsync();
        return SpaceRepository.AvatarAmmesso(IdentitaGoogle.FotoDa(client.Auth.CurrentSession?.User));
    }

    /// <summary>
    /// <c>replace: true</c> come ogni altra navigazione del flusso d'accesso: senza, il tasto
    /// Indietro riporterebbe sulla Home, che rimonta, mostra "Caricamento…" e viene rimbalzata di
    /// nuovo al login — uno sfarfallio a ogni pressione.
    /// <c>forceLoad</c> solo quando l'uscita non è riuscita: ricaricare la pagina butta via tutto
    /// lo stato in memoria, ed è l'ultima carta quando la sessione non si è lasciata azzerare.
    /// <para>
    /// <c>Dimentica()</c> va DOPO <c>SignOutAsync()</c>, e l'ordine non è indifferente: quell'await
    /// è una chiamata di rete vera, e per tutta la sua durata la sessione è ancora valida. Se lo
    /// spazio venisse dimenticato prima, una navigazione dell'utente in quella finestra — l'app
    /// resta interattiva — ricaricherebbe l'elenco con una sessione che funziona ancora e
    /// riscriverebbe in localStorage lo spazio di chi sta uscendo, che è esattamente ciò che
    /// <c>Dimentica()</c> serve a impedire. Dopo, invece, non c'è più niente da cui ripopolarsi.
    /// <c>SignOutAsync()</c> non propaga eccezioni (ogni passo ha il proprio try e restituisce un
    /// bool), quindi metterlo prima non rischia di far saltare la pulizia.
    /// </para>
    /// Qui accanto si dimentica anche l'impronta del profilo (<see cref="AllineatoreProfilo.Dimentica"/>).
    /// Dentro questa scheda la corsa descritta sopra non si dà: l'impronta la scrive solo il bootstrap
    /// di <see cref="SupabaseService.GetClientAsync"/>, che avviene una volta sola e che
    /// <c>AuthRedirect</c> attende per intero prima di mostrare il pulsante «Esci».
    /// Un'altra scheda però sì, e il commento non lo tace: il suo bootstrap può concludere la propria
    /// scrittura dopo questo logout e rimettere l'impronta in <c>localStorage</c>. Vale identico per lo
    /// spazio, il cui contatore di generazione è un campo di istanza e non attraversa le schede: è una
    /// proprietà del modello a più schede, che l'ordine di queste righe non può chiudere.
    /// <para>Si dimentica anche l'ultima carta usata per spazio (<see cref="UltimaCarta.Dimentica"/>).</para>
    /// <para>E i segni delle guide (<see cref="RicordiGuide.Dimentica"/>); <c>eton.aspetto</c> resta apposta: è del dispositivo, non della persona.</para>
    /// </summary>
    /// <returns><c>true</c> se la sessione locale è sparita (lo legge <see cref="EliminaAccountAsync"/>).</returns>
    public async Task<bool> LogoutAsync()
    {
        var uscito = await _supabase.SignOutAsync();
        _spazi.Dimentica();
        _profilo.Dimentica();
        _ultimaCarta.Dimentica();
        _guide.Dimentica();
        _navigation.NavigateTo("benvenuto", forceLoad: !uscito, replace: true);
        return uscito;
    }

    /// <summary>
    /// Cancella l'account con <c>public.delete_my_account()</c> e poi esce come <see cref="LogoutAsync"/>.
    /// <c>true</c> = account cancellato e sessione locale chiusa; <c>false</c> = cancellato ma la
    /// sessione locale non si è lasciata azzerare (la navigazione allora ricarica la pagina, come in
    /// <see cref="LogoutAsync"/>); un'eccezione = account NON cancellato.
    /// La funzione SQL è dell'unità 01-inviti-sicuri e può rifiutare con un messaggio scritto per chi
    /// legge (per esempio: si è proprietari di uno spazio condiviso con altri membri): l'eccezione
    /// non si cattura qui, la pagina decide cosa mostrare, anche tramite <see cref="MessaggioRifiuto"/>.
    /// </summary>
    public async Task<bool> EliminaAccountAsync()
    {
        var client = await _supabase.GetClientAsync();
        await client.Rpc<object?>("delete_my_account", new Dictionary<string, object>());
        return await LogoutAsync();
    }

    /// <summary>
    /// Il testo di un rifiuto della funzione SQL, se è scritto per l'utente: solo <c>P0001</c>
    /// (<c>raise exception</c>) lo è. Gli altri codici portano testo tecnico (SQLSTATE, tabelle,
    /// GRANT) che non va mostrato — v. il commento di Pages/CollectionDetail.razor:245-249.
    /// </summary>
    public static string? MessaggioRifiuto(string? corpo)
    {
        if (string.IsNullOrWhiteSpace(corpo)) return null;
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            var radice = documento.RootElement;
            if (radice.ValueKind != JsonValueKind.Object) return null;
            if (Testo(radice, "code") != "P0001") return null;
            var testo = Testo(radice, "message");
            return string.IsNullOrWhiteSpace(testo) ? null : testo;
        }
        catch (JsonException)
        {
            return null;
        }

        static string? Testo(JsonElement oggetto, string nome)
            => oggetto.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    }
}
