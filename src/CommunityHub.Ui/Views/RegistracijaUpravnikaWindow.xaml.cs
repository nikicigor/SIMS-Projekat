using System.Windows;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class RegistracijaUpravnikaWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly KorisnikService _korisnikService = new();

    public RegistracijaUpravnikaWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
    }

    private void RegistrujButton_Click(object sender, RoutedEventArgs e)
    {
        string jmbg = JmbgTextBox.Text.Trim();
        string email = EmailTextBox.Text.Trim();
        string lozinka = LozinkaBox.Password;
        string ime = ImeTextBox.Text.Trim();
        string prezime = PrezimeTextBox.Text.Trim();
        string telefon = TelefonTextBox.Text.Trim();

        if (string.IsNullOrEmpty(jmbg) || string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(lozinka) || string.IsNullOrEmpty(ime) ||
            string.IsNullOrEmpty(prezime) || string.IsNullOrEmpty(telefon))
        {
            ShowError("Sva polja su obavezna.");
            return;
        }

        string? greska = _korisnikService.RegistrujUpravnika(jmbg, email, lozinka,
                                                               ime, prezime, telefon);
        if (greska != null)
        {
            ShowError(greska);
            return;
        }

        MessageBox.Show("Upravnik uspesno registrovan!", "Uspeh",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        JmbgTextBox.Clear(); EmailTextBox.Clear(); LozinkaBox.Clear();
        ImeTextBox.Clear(); PrezimeTextBox.Clear(); TelefonTextBox.Clear();
        ErrorTextBlock.Visibility = Visibility.Collapsed;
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
