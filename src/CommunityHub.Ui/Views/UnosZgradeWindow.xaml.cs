using System.Windows;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Repositories;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class UnosZgradeWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly ZgradaService _zgradaService = new();
    private readonly KorisnikRepository _korisnikRepository = new();

    public UnosZgradeWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
    }

    private void KreirajButton_Click(object sender, RoutedEventArgs e)
    {
        string sifra = SifraTextBox.Text.Trim();
        string ulica = UlicaTextBox.Text.Trim();
        string broj = BrojTextBox.Text.Trim();
        string naselje = NaseljeTextBox.Text.Trim();
        string grad = GradTextBox.Text.Trim();
        string drzava = DrzavaTextBox.Text.Trim();
        string jmbgUpravnika = JmbgUpravnikaTextBox.Text.Trim();

        if (string.IsNullOrEmpty(sifra) || string.IsNullOrEmpty(ulica) ||
            string.IsNullOrEmpty(broj) || string.IsNullOrEmpty(naselje) ||
            string.IsNullOrEmpty(grad) || string.IsNullOrEmpty(drzava) ||
            string.IsNullOrEmpty(jmbgUpravnika))
        {
            ShowError("Sva polja su obavezna.");
            return;
        }

        if (!int.TryParse(BrojSpratovaTextBox.Text.Trim(), out int brojSpratova))
        {
            ShowError("Unesite ispravan broj spratova.");
            return;
        }

        var upravnik = _korisnikRepository.GetByJmbg(jmbgUpravnika);
        if (upravnik == null || upravnik.Tip != TipKorisnika.Upravnik)
        {
            ShowError("Upravnik sa datim JMBG-om ne postoji.");
            return;
        }

        string? greska = _zgradaService.DodajZgradu(sifra, ulica, broj, naselje,
                                                      grad, drzava, brojSpratova, jmbgUpravnika);
        if (greska != null)
        {
            ShowError(greska);
            return;
        }

        MessageBox.Show("Zgrada kreirana! Ceka odobrenje upravnika.", "Uspeh",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        SifraTextBox.Clear(); UlicaTextBox.Clear(); BrojTextBox.Clear();
        NaseljeTextBox.Clear(); GradTextBox.Clear(); DrzavaTextBox.Clear();
        BrojSpratovaTextBox.Clear(); JmbgUpravnikaTextBox.Clear();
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
