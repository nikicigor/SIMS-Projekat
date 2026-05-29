using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Services;

namespace CommunityHub.Ui.Views;

public partial class PrikazZgradaWindow : Window
{
    private readonly Korisnik _korisnik;
    private readonly ZgradaService _zgradaService = new();

    public PrikazZgradaWindow(Korisnik korisnik, bool pretragaMode)
    {
        InitializeComponent();
        _korisnik = korisnik;

        if (pretragaMode)
        {
            SearchPanel.Visibility = Visibility.Visible;
            SearchTypeComboBox.SelectedIndex = 0;
        }

        LoadZgrade();
    }

    private void LoadZgrade()
    {
        if (SortCheckBox.IsChecked == true)
            ZgradeDataGrid.ItemsSource = _zgradaService.GetSveOdobreneSortirano();
        else
            ZgradeDataGrid.ItemsSource = _zgradaService.GetSveOdobrene();
    }

    private void SortCheckBox_Click(object sender, RoutedEventArgs e)
    {
        LoadZgrade();
    }

    private void SearchTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CombinedSearchPanel == null) return;

        bool isCombined = SearchTypeComboBox.SelectedIndex == 5;
        SimpleSearchPanel.Visibility = isCombined ? Visibility.Collapsed : Visibility.Visible;
        CombinedSearchPanel.Visibility = isCombined ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        string upit = SearchTextBox.Text.Trim();
        if (string.IsNullOrEmpty(upit)) { LoadZgrade(); return; }

        List<Zgrada> rezultat = SearchTypeComboBox.SelectedIndex switch
        {
            0 => _zgradaService.PretragaPoAdresi(upit),
            1 => _zgradaService.PretragaPoNaselju(upit),
            2 => int.TryParse(upit, out int spratovi)
                 ? _zgradaService.PretragaPoBrojuSpratova(spratovi) : new(),
            3 => int.TryParse(upit, out int sobe)
                 ? _zgradaService.PretragaPoBrojuSoba(sobe) : new(),
            4 => int.TryParse(upit, out int stanari)
                 ? _zgradaService.PretragaPoBrojuStanara(stanari) : new(),
            _ => new()
        };

        ZgradeDataGrid.ItemsSource = rezultat;
    }

    private void CombinedSearchButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(SobeTextBox.Text.Trim(), out int sobe) ||
            !int.TryParse(StanariTextBox.Text.Trim(), out int stanari))
        {
            MessageBox.Show("Unesite ispravne brojeve.", "Greska");
            return;
        }

        var operatorItem = (ComboBoxItem)OperatorComboBox.SelectedItem;
        bool koristiAnd = operatorItem.Content.ToString() == "&";

        ZgradeDataGrid.ItemsSource = _zgradaService.PretragaSobeIStanari(sobe, stanari, koristiAnd);
    }

    private void PocetnaButton_Click(object sender, RoutedEventArgs e)
    {
        new HomeWindow(_korisnik).Show();
        Close();
    }
}
