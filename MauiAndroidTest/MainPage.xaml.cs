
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

    // Hoiab aktiivset otsingusõna, et lehekülgede vahetamisel
    // kuvataks sama otsingu järgmised või eelmised tulemused.
    // Tühi väärtus tähendab, et kuvatakse uusimaid filme.
    private string currentSearchQuery = "";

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
    }

    // Küsib TMDB API-st uusimad filmid või otsingutulemused,
    // sõltuvalt aktiivsest otsingusõnast.
    private async Task LoadMoviesAsync(
        int? requestedPage = null,
        string? requestedQuery = null)
    {
        if (isLoading)
            return;

        isLoading = true;

        // Kasutab uusi päringuparameetreid, kui need on antud.
        // Vastasel juhul kasutatakse aktiivse lehekülje andmeid.
        int page = requestedPage ?? currentPage;
        string query = requestedQuery ?? currentSearchQuery;

        // Keelab otsimise ja lehekülgede vahetamise päringu ajaks.
        PreviousButton.IsEnabled = false;
        NextButton.IsEnabled = false;
        MovieSearchBar.IsEnabled = false;

        try
        {
            TmdbMovieListResponse result;

            // Kui otsingusõna puudub, küsitakse uusimaid filme.
            // Vastasel juhul kasutatakse TMDB otsingu endpointi.
            if (string.IsNullOrWhiteSpace(query))
            {
                result = await api.GetLatestMoviesAsync(page);
            }
            else
            {
                result = await api.SearchMoviesAsync(query, page);
            }

            // Kuvab saadud filmid olemasolevas CollectionView's.
            MoviesCollection.ItemsSource = result.Results;

            // Uuendab aktiivse otsingu ja lehekülje andmeid
            // alles pärast edukat päringut.
            currentSearchQuery = query;
            currentPage = page;
            totalPages = Math.Min(result.TotalPages, 500);

            // Kui otsing ei leidnud ühtegi filmi,
            // kuvatakse leheküljenumbri asemel vastav teade.
            PageLabel.Text = totalPages == 0
                ? "Tulemusi pole"
                : $"Page {currentPage} / {totalPages}";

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
            // Taastab kasutajaliidese sõltumata sellest,
            // kas päring õnnestus või tekkis viga.
            isLoading = false;

            MovieSearchBar.IsEnabled = true;

            PreviousButton.IsEnabled =
                totalPages > 0 && currentPage > 1;

            NextButton.IsEnabled =
                currentPage < totalPages;
        }
    }

    // Käivitub, kui kasutaja vajutab otsingunuppu.
    private async void OnSearchPressed(object sender, EventArgs e)
    {
        if (isLoading)
            return;

        // Eemaldab sisestatud teksti algusest ja lõpust tühikud.
        string query = MovieSearchBar.Text?.Trim() ?? "";

        // Peidab ekraaniklaviatuuri pärast otsingu käivitamist.
        MovieSearchBar.Unfocus();

        // Uue otsingu korral alustatakse alati esimeselt leheküljelt.
        await LoadMoviesAsync(1, query);
    }

    // Taastab uusimate filmide nimekirja,
    // kui kasutaja tühjendab otsingukasti.
    private async void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        if (isLoading)
            return;

        // Päring tehakse ainult siis, kui aktiivne otsing
        // on olemas ja otsingukast tühjendatakse.
        // Nii välditakse API päringu tegemist iga tähe sisestamisel.
        if (string.IsNullOrWhiteSpace(e.NewTextValue)
            && !string.IsNullOrEmpty(currentSearchQuery))
        {
            await LoadMoviesAsync(1, "");
        }
    }

    // Liigub järgmisele leheküljele ja laeb järgmised filmid.
    private async void NextClicked(object sender, EventArgs e)
    {
        if (isLoading || currentPage >= totalPages)
            return;

        await LoadMoviesAsync(currentPage + 1);
    }

    // Liigub eelmisele leheküljele ja laeb selle filmid.
    private async void PreviousClicked(object sender, EventArgs e)
    {
        if (isLoading || currentPage <= 1)
            return;

        await LoadMoviesAsync(currentPage - 1);
    }

    // Käivitub, kui kasutaja valib filmide nimekirjast filmi.
    // Avab valitud filmi üksikasjade lehe ja edastab sellele filmi ID.
    private async void MoviesSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not TmdbMovie movie)
            return;

        // Eemaldab valiku, et avalehele tagasi tulles
        // oleks võimalik sama filmi uuesti valida.
        MoviesCollection.SelectedItem = null;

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
