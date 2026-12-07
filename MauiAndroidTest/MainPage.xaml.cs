using MauiAndroidTest.Models;
using MauiAndroidTest.Services;

namespace MauiAndroidTest;

public partial class MainPage : ContentPage
{
    // Teenus filmide andmete küsimiseks TMDB API-st.
    private readonly TmdbApiService api = new();

    // Lehekülgede haldamiseks vajalikud muutujad.
    private int currentPage = 1;
    private int totalPages = 1;

    // Takistab mitme laadimispäringu samaaegset käivitamist.
    private bool isLoading = false;

    public MainPage()
    {
        InitializeComponent();
    }

    // Käivitub iga kord, kui avaleht muutub nähtavaks.
    // Laeb aktiivse lehekülje filmid TMDB API-st.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadMoviesAsync();

        // TODO: Vältida filmide tarbetut uuesti laadimist,
        // kui kasutaja naaseb filmi üksikasjade lehelt.
        // Selleks võib kasutada eraldi boolean-muutujat,
        // mis näitab, kas filmide nimekiri on juba laaditud.
    }

    // Küsib TMDB API-st aktiivse lehekülje filmid,
    // kuvab need CollectionView elemendis ning
    // uuendab lehekülgede navigeerimise elemente.
    private async Task LoadMoviesAsync()
    {
        // Kui laadimine juba toimub, katkestatakse meetod.
        if (isLoading)
            return;

        isLoading = true;

        // Keelab lehekülgede vahetamise päringu ajaks.
        PreviousButton.IsEnabled = false;
        NextButton.IsEnabled = false;

        try
        {
            // Küsib serverist aktiivse lehekülje filmid.
            // Üks lehekülg sisaldab kuni 20 filmi.
            var result = await api.GetLatestMoviesAsync(currentPage);

            // Määrab CollectionView andmeallikaks saadud filmide
            // nimekirja. XAML-is defineeritud Bindingute kaudu
            // kuvatakse iga filmi plakat, pealkiri ja kuupäev.
            MoviesCollection.ItemsSource = result.Results;

            // Salvestab serveri tagastatud lehekülgede koguarvu
            // ning uuendab aktiivse lehekülje teksti.
            totalPages = result.TotalPages;
            PageLabel.Text = $"Page {currentPage} / {totalPages}";

            // TODO: Vajadusel küsida ReqRes-ist kasutaja filmide
            // vaatamise staatust ja hinnanguid ning kuvada
            // need ka avalehel filmide nimekirjas.
            // Andmed saab omavahel siduda TMDB ID alusel.
        }
        catch (Exception ex)
        {
            // Kuvab veateate, kui filmide laadimine ebaõnnestub.
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
        finally
        {
            // Käivitub sõltumata sellest, kas päring õnnestus
            // või tekkis selle käigus viga.
            isLoading = false;

            // Lubab lehekülgede vahetamise ainult juhul,
            // kui vastavas suunas on veel lehekülgi.
            PreviousButton.IsEnabled = currentPage > 1;
            NextButton.IsEnabled = currentPage < totalPages;
        }
    }

    // Liigub järgmisele leheküljele ja laeb järgmised filmid.
    private async void NextClicked(object sender, EventArgs e)
    {
        // Ei luba lehekülge vahetada laadimise ajal
        // ega viimasest leheküljest edasi liikuda.
        if (isLoading || currentPage >= totalPages)
            return;

        currentPage++;
        await LoadMoviesAsync();
    }

    // Liigub eelmisele leheküljele ja laeb selle filmid.
    private async void PreviousClicked(object sender, EventArgs e)
    {
        // Ei luba lehekülge vahetada laadimise ajal
        // ega esimesest leheküljest tagasi liikuda.
        if (isLoading || currentPage <= 1)
            return;

        currentPage--;
        await LoadMoviesAsync();
    }

    // Käivitub, kui kasutaja valib filmide nimekirjast filmi.
    // Avab valitud filmi üksikasjade lehe ja edastab sellele filmi ID.
    private async void MoviesSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        // Võtab valitud elementide seast esimese objekti.
        // Kui valik puudub või objekt ei ole TmdbMovie tüüpi,
        // katkestatakse meetod.
        if (e.CurrentSelection.FirstOrDefault() is not TmdbMovie movie)
            return;

        // Eemaldab valiku, et avalehele tagasi tulles
        // oleks võimalik sama filmi uuesti valida.
        MoviesCollection.SelectedItem = null;

        // Koostab navigeerimisega kaasnevad parameetrid.
        // Filmi ID edastatakse võtmega "MovieId",
        // mille MovieDetailsPage võtab vastu
        // ApplyQueryAttributes meetodi kaudu.
        var parameters = new ShellNavigationQueryParameters
        {
            { "MovieId", movie.Id }
        };

        // Avab AppShellis registreeritud filmi üksikasjade lehe.
        await Shell.Current.GoToAsync(
            nameof(MovieDetailsPage),
            parameters);
    }
}