using System.Windows;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class UnosStanaWindow : Window
{
    private readonly string _sifraZgrade;
    private readonly StanService _stanService = new();

    public UnosStanaWindow(string sifraZgrade)
    {
        InitializeComponent();
        _sifraZgrade = sifraZgrade;
    }

    private void SacuvajButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(BrojStanaTextBox.Text.Trim(), out int brojStana) ||
            !int.TryParse(BrojSobaTextBox.Text.Trim(), out int brojSoba) ||
            !int.TryParse(MaxStanaraTextBox.Text.Trim(), out int maxStanara))
        {
            ShowError("Unesite ispravne brojeve.");
            return;
        }

        string opis = OpisTextBox.Text.Trim();
        if (string.IsNullOrEmpty(opis))
        {
            ShowError("Unesite opis stana.");
            return;
        }

        string? greska = _stanService.DodajStan(brojStana, opis, brojSoba, maxStanara, _sifraZgrade);
        if (greska != null)
        {
            ShowError(greska);
            return;
        }

        MessageBox.Show("Stan uspesno dodat!", "Uspeh",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
        Close();
    }

    private void OtkaziButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }
}
