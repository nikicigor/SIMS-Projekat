using System.Windows;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class PodnosenjeZahtevaWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly ZgradaService _zgradaService = new();
    private readonly ZahtevService _zahtevService = new();

    public PodnosenjeZahtevaWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
        ZgradeDataGrid.ItemsSource = _zgradaService.GetSveOdobrene();
    }

    private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
    {
        var zgrada = ZgradeDataGrid.SelectedItem as Zgrada;
        if (zgrada == null)
        {
            ShowError("Izaberite zgradu.");
            return;
        }

        if (!int.TryParse(BrojStanaTextBox.Text.Trim(), out int brojStana))
        {
            ShowError("Unesite ispravan broj stana.");
            return;
        }

        if (_zahtevService.ImaStanaraUStanu(zgrada.Sifra, brojStana))
        {
            WarningTextBlock.Text = "Upozorenje: Za ovaj stan vec postoji odobren stanar. " +
                                     "Proverite da niste pogresili broj stana.";
            WarningTextBlock.Visibility = Visibility.Visible;

            var result = MessageBox.Show(
                "Za ovaj stan vec postoji odobren stanar. Da li zelite da nastavite?",
                "Upozorenje", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.No)
                return;
        }

        _zahtevService.PodnosenjeZahteva(_korisnik.Jmbg, zgrada.Sifra, brojStana);
        MessageBox.Show("Zahtev uspesno podnet!", "Uspeh",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        new HomeWindow(_korisnik).Show();
        Close();
    }

    private void NazadButton_Click(object sender, RoutedEventArgs e)
    {
        new HomeWindow(_korisnik).Show();
        Close();
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }
}
