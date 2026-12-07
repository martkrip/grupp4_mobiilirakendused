using System.Text.Json.Serialization;

namespace MauiAndroidTest.Models;

public class TmdbMovieDetails : TmdbMovie
{
    [JsonPropertyName("runtime")]
    public int? Runtime { get; set; }

    [JsonPropertyName("tagline")]
    public string? Tagline { get; set; }

    [JsonPropertyName("genres")]
    public List<TmdbGenre> Genres { get; set; } = new();

    public string GenresText =>
        string.Join(", ", Genres.Select(g => g.Name));
}

public class TmdbGenre
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
}