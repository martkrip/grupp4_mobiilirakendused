using MauiAndroidTest.Models;
using MauiAndroidTest.Services;

namespace MauiAndroidTest;

public partial class ServerPage : ContentPage
{
    private readonly ReqResApiService apiService = new(); // makes an instance of ReqResApiService to use in this page;
    public ServerPage()
    {
        InitializeComponent();
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        string title = TextBox.Text?.Trim() ?? "";

        // if title empty, show alert
        if (string.IsNullOrEmpty(title))
        {
            await DisplayAlertAsync("Error", "Please enter a movie title.", "OK");
            return;
        }

        Movie movie = new Movie
        {
            Title = title,
            CoverImage = "https://example.com/cover.jpg",
            ReleaseDate = "2026-01-01",
            Completed = false
        };

        try
        {
            // sends object to ReqRes server
            MovieRecord result = await apiService.AddMovieAsync(movie, "pro_ee51e8f9cc071269ab88fff6449f8363592dea1df72100d6b4783fa1115cac14");

            //success alert with movie title
            await DisplayAlertAsync("Success", $"Movie '{result.Data.Title}' added successfully!", "OK");

            TextBox.Text = ""; // Clear the input field after successful submission
        }
        catch (Exception ex)
        {
            // if error, tell why
            await DisplayAlertAsync("Error", $"Failed to add movie: {ex.Message}", "OK");
        }
    }
    private async void OnLoadMoviesClicked(object sender, EventArgs e)
    {
        try
        {
            // Request movies from server
            List<MovieRecord> movies = await apiService.GetMoviesAsync();

            // display amount of movies
            await DisplayAlertAsync(
                "Success",
                $"Received {movies.Count} movies",
                "OK"
                );
        }
        catch (Exception ex)
        {
            // error message
            await DisplayAlertAsync(
                "Error",
                $"Failed to retrieve movies: {ex.Message}",
                "OK"
                );
        }
    }
}