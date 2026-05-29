using System.Windows;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class UpravnikZgradeWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly ZgradaService _zgradaService = new();

    public UpravnikZgradeWindow(Korisnik korisnik)
    {
        InitializeComponent();
        _korisnik = korisnik;
        LoadZgrade();
    }

    private void LoadZgrade()
    {
        ZgradeDataGrid.ItemsSource = _zgradaService.GetZaUpravnika(_korisnik.Jmbg);
    }

    private void OdobriButton_Click(object sender, RoutedEventArgs e)
    {
        var zgrada = ZgradeDataGrid.SelectedItem as Zgrada;
        if (zgrada == null || zgrada.Status != StatusZgrade.CekaOdobrenje)
        {
            MessageBox.Show("Izaberite zgradu na cekanju.", "Greska");
            return;
        }

        _zgradaService.OdobriZgradu(zgrada.Sifra);
        LoadZgrade();
    }

    private void OdbijButton_Click(object sender, RoutedEventArgs e)
    {
        var zgrada = ZgradeDataGrid.SelectedItem as Zgrada;
        if (zgrada == null || zgrada.Status != StatusZgrade.CekaOdobrenje)
        {
            MessageBox.Show("Izaberite zgradu na cekanju.", "Greska");
            return;
        }

        _zgradaService.OdbijZgradu(zgrada.Sifra);
        LoadZgrade();
    }

    private void UnosStanaButton_Click(object sender, RoutedEventArgs e)
    {
        var zgrada = ZgradeDataGrid.SelectedItem as Zgrada;
        if (zgrada == null || zgrada.Status != StatusZgrade.Odobrena)
        {
            MessageBox.Show("Izaberite odobrenu zgradu.", "Greska");
            return;
        }

        var dialog = new UnosStanaWindow(zgrada.Sifra);
        dialog.ShowDialog();
    }

    private void PocetnaButton_Click(object sender, RoutedEventArgs e)
    {
        new HomeWindow(_korisnik).Show();
        Close();
    }
}
