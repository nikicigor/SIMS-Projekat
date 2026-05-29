using System.Windows;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;

namespace CommunityHub.Ui.Views;

public partial class HomeWindow : Window
{
    private readonly Korisnik _korisnik;

    public HomeWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
        UserInfoTextBlock.Text = $"{_korisnik.Ime} {_korisnik.Prezime} ({_korisnik.Tip})";

        switch (_korisnik.Tip)
        {
            case TipKorisnika.Stanar:
                StanarPanel.Visibility = Visibility.Visible;
                break;
            case TipKorisnika.Upravnik:
                UpravnikPanel.Visibility = Visibility.Visible;
                break;
            case TipKorisnika.Administrator:
                AdminPanel.Visibility = Visibility.Visible;
                break;
        }
    }

    private void PrikazZgradaButton_Click(object sender, RoutedEventArgs e)
    {
        new PrikazZgradaWindow(_korisnik, pretragaMode: false).Show();
        Close();
    }

    private void PretragaZgradaButton_Click(object sender, RoutedEventArgs e)
    {
        new PrikazZgradaWindow(_korisnik, pretragaMode: true).Show();
        Close();
    }

    private void PodnosenjeZahtevaButton_Click(object sender, RoutedEventArgs e)
    {
        new PodnosenjeZahtevaWindow(_korisnik).Show();
        Close();
    }

    private void StanarZahteviButton_Click(object sender, RoutedEventArgs e)
    {
        new StanarZahteviWindow(_korisnik).Show();
        Close();
    }

    private void UpravnikZahteviButton_Click(object sender, RoutedEventArgs e)
    {
        new UpravnikZahteviWindow(_korisnik).Show();
        Close();
    }

    private void UpravnikZgradeButton_Click(object sender, RoutedEventArgs e)
    {
        new UpravnikZgradeWindow(_korisnik).Show();
        Close();
    }

    private void RegistrujUpravnikaButton_Click(object sender, RoutedEventArgs e)
    {
        new RegistracijaUpravnikaWindow(_korisnik).Show();
        Close();
    }

    private void UnosZgradeButton_Click(object sender, RoutedEventArgs e)
    {
        new UnosZgradeWindow(_korisnik).Show();
        Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        new LogInForm().Show();
        Close();
    }
}
