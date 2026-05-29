using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Repositories;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class UpravnikZahteviWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly ZahtevService _zahtevService = new();
    private readonly ZgradaRepository _zgradaRepository = new();

    public UpravnikZahteviWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
        LoadZahtevi();
    }

    private void LoadZahtevi()
    {
        var sviZahtevi = _zahtevService.GetZahteviZaUpravnika(_korisnik.Jmbg, _zgradaRepository);
        int filterIndex = FilterComboBox.SelectedIndex;

        var filtered = filterIndex switch
        {
            1 => sviZahtevi.Where(z => z.Status == StatusZahteva.CekaOdobrenje).ToList(),
            2 => sviZahtevi.Where(z => z.Status == StatusZahteva.Odobren).ToList(),
            _ => sviZahtevi.Where(z => z.Status == StatusZahteva.CekaOdobrenje ||
                                        z.Status == StatusZahteva.Odobren).ToList()
        };

        ZahteviDataGrid.ItemsSource = filtered;
    }

    private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ZahteviDataGrid != null)
            LoadZahtevi();
    }

    private void OdobriButton_Click(object sender, RoutedEventArgs e)
    {
        var zahtev = ZahteviDataGrid.SelectedItem as Zahtev;
        if (zahtev == null || zahtev.Status != StatusZahteva.CekaOdobrenje)
        {
            MessageBox.Show("Izaberite zahtev na cekanju.", "Greska");
            return;
        }

        _zahtevService.OdobriZahtev(zahtev.Id);
        LoadZahtevi();
    }

    private void OdbijButton_Click(object sender, RoutedEventArgs e)
    {
        var zahtev = ZahteviDataGrid.SelectedItem as Zahtev;
        if (zahtev == null || zahtev.Status != StatusZahteva.CekaOdobrenje)
        {
            MessageBox.Show("Izaberite zahtev na cekanju.", "Greska");
            return;
        }

        string razlog = RazlogTextBox.Text.Trim();
        if (string.IsNullOrEmpty(razlog))
        {
            MessageBox.Show("Unesite razlog odbijanja.", "Greska");
            return;
        }

        _zahtevService.OdbijZahtev(zahtev.Id, razlog);
        RazlogTextBox.Clear();
        LoadZahtevi();
    }

    private void PocetnaButton_Click(object sender, RoutedEventArgs e)
    {
        new HomeWindow(_korisnik).Show();
        Close();
    }
}
