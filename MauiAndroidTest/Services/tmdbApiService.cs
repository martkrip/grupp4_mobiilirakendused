
using MauiAndroidTest.Models;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MauiAndroidTest.Services;

public class TmdbApiService
{
    private static readonly HttpClient client = new()
    {
        BaseAddress = new Uri("https://api.themoviedb.org/3/") // base address ala only needs to write "(movie/550")
    };

    public TmdbApiService() // read the token from the embedded resource file and set the authorization header
    {
        string json;

        using (var stream = typeof(TmdbApiService)
            .Assembly.GetManifestResourceStream("MauiAndroidTest.token1.json"))
        {
            if (stream == null)
                throw new Exception("token1.json not found.");

            using var reader = new StreamReader(stream); // read entire file
            json = reader.ReadToEnd();
        }

        using var document = JsonDocument.Parse(json); // parse the JSON content of the file

        string accessToken = document.RootElement // get the access token from the parsed JSON
            .GetProperty("Tmdb")
            .GetProperty("ReadAccessToken")
            .GetString()!;

        client.DefaultRequestHeaders.Authorization = // authorization header
            new AuthenticationHeaderValue("Bearer", accessToken);
    }

    // GET
    public async Task<string> GetMovieAsync(int movieId)
    {
        using var response = await client.GetAsync($"movie/{movieId}"); // send GET request to TMDB

        response.EnsureSuccessStatusCode(); // throws exception if http response is not successful

        return await response.Content.ReadAsStringAsync(); // reads response content as string and returns it
    }



    // Küsib TMDB API-st filmide nimekirja, mis on järjestatud
    // väljalaskekuupäeva järgi uuemast vanemani.
    // Üks päring tagastab kuni 20 filmi ja lehekülgede informatsiooni.
    public async Task<TmdbMovieListResponse> GetLatestMoviesAsync(int page = 1)
    {
        // Kontrollib, et leheküljenumber oleks korrektne.
        // Kui argumenti ei anta, kasutatakse vaikimisi esimest lehekülge.
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        // Teisendab tänase kuupäeva API nõutud vormingusse.
        // InvariantCulture tagab ühesuguse vormingu sõltumata
        // seadme keele- ja piirkonnaseadetest.
        string today = DateTime.Today.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);

        // Koostab API päringu aadressi koos parameetritega:
        // sort_by - järjestab filmid uuemast vanemani.
        // primary_release_date.lte - välistab tulevikus ilmuvad filmid.
        // page - määrab soovitud lehekülje.
        // language - määrab tagastatavate filmiandmete keele.
        string endpoint =
            $"discover/movie?sort_by=primary_release_date.desc" +
            $"&primary_release_date.lte={today}" +
            $"&page={page}&language=en-US";

        // Saadab GET-päringu TMDB serverile.
        using var response = await client.GetAsync(endpoint);

        // Kontrollib päringu õnnestumist ja vea korral viskab erindi.
        response.EnsureSuccessStatusCode();

        // Deserialiseerib JSON-vastuse C# objektiks,
        // mis sisaldab filmide nimekirja, aktiivset lehekülge,
        // lehekülgede koguarvu ja filmide koguarvu.
        var result = await response.Content
            .ReadFromJsonAsync<TmdbMovieListResponse>();

        // Tagastab päringu tulemuse või viskab erindi,
        // kui deserialiseerimise tulemus on null.
        return result
            ?? throw new Exception("Empty TMDB response");

        // TODO: Vajadusel lisada meetodile sorteerimise ja
        // filtreerimise parameetrid, näiteks populaarsuse,
        // hinnangu, žanri või väljalaskeaasta järgi.
    }
    // Küsib TMDB API-st filme kasutaja sisestatud filmi nime järgi.
    // Üks päring tagastab kuni 20 filmi ja lehekülgede informatsiooni.
    public async Task<TmdbMovieListResponse> SearchMoviesAsync(
        string query, int page = 1)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Search query cannot be empty.");

        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        // Kodeerib otsingusõna URL-i jaoks sobivasse vormingusse,
        // et tühikud ja erimärgid ei rikuks API päringut.
        string encodedQuery = Uri.EscapeDataString(query.Trim());

        // Koostab otsingupäringu vastavalt kasutaja sisendile
        // ja aktiivsele leheküljenumbrile.
        string endpoint =
            $"search/movie?query={encodedQuery}" +
            $"&page={page}&language=en-US";

        using var response = await client.GetAsync(endpoint);

        response.EnsureSuccessStatusCode();

        // Teisendab API JSON-vastuse filmide nimekirja mudeliks.
        return await response.Content
            .ReadFromJsonAsync<TmdbMovieListResponse>()
            ?? throw new Exception("Empty TMDB response");
    }

    // Küsib konkreetse filmi üksikasjad TMDB ID alusel.
    // Kasutatakse filmi üksikasjade lehe avamisel.
    public async Task<TmdbMovieDetails> GetMovieDetailsAsync(int movieId)
    {
        // Kasutab olemasolevat GetMovieAsync meetodit,
        // mis tagastab serveri JSON-vastuse tekstina.
        string json = await GetMovieAsync(movieId);

        // Deserialiseerib JSON-teksti TmdbMovieDetails objektiks,
        // mis sisaldab lisaks põhiandmetele ka filmi üksikasju,
        // näiteks žanre, kestust ja tunnuslauset.
        var movie = JsonSerializer.Deserialize<TmdbMovieDetails>(json);

        // Tagastab filmi andmed või viskab erindi,
        // kui deserialiseerimise tulemus on null.
        return movie
            ?? throw new Exception("Movie details not found.");
    }
}
