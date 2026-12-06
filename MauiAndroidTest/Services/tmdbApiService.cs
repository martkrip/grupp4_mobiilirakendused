
using System.Net.Http.Headers;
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
            .Assembly.GetManifestResourceStream("MauiAndroidTest.token.json"))
        {
            if (stream == null)
                throw new Exception("token.json not found.");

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
}
