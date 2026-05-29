using System.Windows;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class RegistracijaForm : Window
{
    private readonly KorisnikService _korisnikService = new();

    public RegistracijaForm()
    {
        InitializeComponent();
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

        string? greska = _korisnikService.RegistrujStanara(jmbg, email, lozinka,
                                                             ime, prezime, telefon);
        if (greska != null)
        {
            ShowError(greska);
            return;
        }

        MessageBox.Show("Registracija uspesna! Mozete se prijaviti.", "Uspeh",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        Close();
    }

    private void NazadButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        Close();
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }
}
