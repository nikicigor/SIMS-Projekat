using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class StanarZahteviWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly ZahtevService _zahtevService = new();

    public StanarZahteviWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
        LoadZahtevi();
    }

    private void LoadZahtevi()
    {
        int filterIndex = FilterComboBox.SelectedIndex;

        var zahtevi = filterIndex switch
        {
            1 => _zahtevService.GetZahteviZaStanara(_korisnik.Jmbg, StatusZahteva.CekaOdobrenje),
            2 => _zahtevService.GetZahteviZaStanara(_korisnik.Jmbg, StatusZahteva.Odobren),
            3 => _zahtevService.GetZahteviZaStanara(_korisnik.Jmbg, StatusZahteva.Odbijen),
            _ => _zahtevService.GetZahteviZaStanara(_korisnik.Jmbg)
        };

        ZahteviDataGrid.ItemsSource = zahtevi;
    }

    private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ZahteviDataGrid != null)
            LoadZahtevi();
    }

    private void PovuciButton_Click(object sender, RoutedEventArgs e)
    {
        var zahtev = ZahteviDataGrid.SelectedItem as Zahtev;
        if (zahtev == null)
        {
            MessageBox.Show("Izaberite zahtev.", "Greska");
            return;
        }

        if (zahtev.Status != StatusZahteva.CekaOdobrenje)
        {
            MessageBox.Show("Mozete povuci samo zahteve na cekanju.", "Greska");
            return;
        }

        var result = MessageBox.Show("Da li ste sigurni da zelite da povucete ovaj zahtev?",
                                      "Potvrda", MessageBoxButton.YesNo);
        if (result == MessageBoxResult.Yes)
        {
            _zahtevService.PovuciZahtev(zahtev.Id);
            LoadZahtevi();
        }
    }

    private void PocetnaButton_Click(object sender, RoutedEventArgs e)
    {
        new HomeWindow(_korisnik).Show();
        Close();
    }
}
