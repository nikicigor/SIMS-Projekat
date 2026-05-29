using System.Windows;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class LogInForm : Window
{
    private readonly KorisnikService _korisnikService = new();

    public LogInForm()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string email = EmailTextBox.Text;
        string lozinka = PasswordBox.Password;

        var korisnik = _korisnikService.PrijavaKorisnika(email, lozinka);

        if (korisnik != null)
        {
            HomeWindow homeWindow = new HomeWindow(korisnik);
            homeWindow.Show();
            Close();
        }
        else
        {
            ErrorMessageTextBlock.Text = "Neispravan email ili lozinka.";
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }
    }

    private void RegistracijaButton_Click(object sender, RoutedEventArgs e)
    {
        RegistracijaForm registracija = new RegistracijaForm();
        registracija.Show();
        Close();
    }
}
