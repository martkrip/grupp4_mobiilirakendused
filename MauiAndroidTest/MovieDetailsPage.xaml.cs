using MauiAndroidTest.Models;
using MauiAndroidTest.Services;

namespace MauiAndroidTest;

public partial class MovieDetailsPage : ContentPage, IQueryAttributable
{
    // Teenus filmi andmete küsimiseks TMDB API-st.
    private readonly TmdbApiService api = new();

    // Hoiab kasutaja filmiga seotud andmeid:
    // TMDB ID, vaatamise staatus ja isiklik hinnang.
    private UserMovie userMovie = new();

    public MovieDetailsPage()
    {
        InitializeComponent();
    }

    // Võtab vastu lehele navigeerimisel edastatud parameetrid.
    // Filmi ID antakse kaasa avalehelt.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Kontrollib, kas MovieId on olemas ja täisarvu tüüpi.
        if (query.TryGetValue("MovieId", out var value)
            && value is int movieId)
        {
            // Käivitab filmi andmete laadimise asünkroonselt.
            _ = LoadMovieAsync(movieId);
        }
    }

    // Laeb TMDB API-st konkreetse filmi üksikasjad
    // ning kuvab need kasutajaliideses.
    private async Task LoadMovieAsync(int movieId)
    {
        // Kuvab laadimisindikaatori päringu ajaks.
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        try
        {
            TmdbMovieDetails movie =
                await api.GetMovieDetailsAsync(movieId);

            // Seob filmi andmed XAML-is defineeritud elementidega.
            // Bindingu kaudu täidetakse näiteks pealkiri,
            // kirjeldus, plakat ja väljalaskekuupäev.
            BindingContext = movie;

            // Loob kasutaja filmiandmete objekti,
            // mis seotakse konkreetse filmiga TMDB ID kaudu.
            userMovie = new UserMovie
            {
                TmdbId = movie.Id
            };

            // TODO: Küsida tulevikus ReqRes API-st kasutaja
            // salvestatud vaatamise staatust ja hinnangut TMDB ID järgi.
            // Kui vastavat kirjet ei eksisteeri, kasutada vaikeväärtusi.

            // Uuendab kasutajaliidest vastavalt kasutaja filmiandmetele.
            UpdateWatchedButton();
            UpdateStars();

            // Määrab navigeerimisriba pealkirjaks filmi nime.
            Title = movie.Title;
        }
        catch (Exception ex)
        {
            // Kuvab veateate, kui filmi andmete laadimine ebaõnnestub.
            await DisplayAlertAsync(
                "Error",
                $"Failed to load movie: {ex.Message}",
                "OK");
        }
        finally
        {
            // Peidab laadimisindikaatori sõltumata päringu tulemusest.
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    // Muudab filmi vaatamise staatust nupule vajutamisel.
    private void WatchedClicked(object sender, EventArgs e)
    {
        // Pöörab boolean-väärtuse vastupidiseks.
        // Vaadatud -> vaatamata, vaatamata -> vaadatud.
        userMovie.Completed = !userMovie.Completed;

        UpdateWatchedButton();

        // TODO: Salvestada muudetud vaatamise staatus ReqRes-i.
        // Kui filmi kohta on kirje juba olemas, uuendada seda
        // PATCH-päringuga. Vastasel juhul luua POST-päringuga uus kirje.
    }

    // Uuendab vaatamise staatuse nupu teksti ja värvi
    // vastavalt Completed väärtusele.
    private void UpdateWatchedButton()
    {
        WatchedButton.Text = userMovie.Completed
            ? "✓ Vaadatud"
            : "Vaatamata";

        WatchedButton.BackgroundColor = userMovie.Completed
            ? Colors.Green
            : Colors.Gray;
    }

    // Töötleb kasutaja vajutust ühele viiest hinnangutärnist.
    private void StarClicked(object sender, EventArgs e)
    {
        // Kontrollib, kas sündmuse käivitas nupp,
        // ning teisendab selle CommandParameter väärtuse täisarvuks.
        // CommandParameter määrab tärni väärtuse (1-5).
        if (sender is Button button &&
            int.TryParse(button.CommandParameter?.ToString(),
                out int rating))
        {
            // Kui kasutaja vajutab uuesti juba valitud hinnangule,
            // eemaldatakse hinnang (0). Vastasel juhul määratakse uus.
            userMovie.Rating = userMovie.Rating == rating
                ? 0
                : rating;

            UpdateStars();

            // TODO: Salvestada kasutaja hinnang ReqRes-i.
            // Kasutada sama kirjet, milles hoitakse vaatamise staatust.
            // Salvestamiseks võiks luua ühise asünkroonse meetodi,
            // mida kasutavad nii StarClicked kui ka WatchedClicked.
        }
    }

    // Uuendab tärnide välimust ja hinnangu teksti
    // vastavalt kasutaja valitud hinnangule.
    private void UpdateStars()
    {
        // Koondab kõik viis tärninuppu massiivi,
        // et neid saaks tsükliga korraga töödelda.
        Button[] stars =
        {
            Star1, Star2, Star3, Star4, Star5
        };

        // Täidab tärnid vastavalt hinnangule.
        // Näiteks hinnangu 3 korral on esimesed kolm tärni
        // täidetud ja ülejäänud kaks tühjad.
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].Text = i < userMovie.Rating
                ? "★"
                : "☆";
        }

        // Väärtus 0 tähistab hindamata filmi.
        RatingLabel.Text = userMovie.Rating == 0
            ? "Hindamata"
            : $"{userMovie.Rating}/5";
    }
}