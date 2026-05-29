namespace CommunityHub.Application.Repositories;

public static class SeedData
{
    public static void Initialize()
    {
        DataStorage.InitializeIfEmpty(
            DataStorage.GetFilePath("korisnici.csv"),
            "Jmbg|Email|Lozinka|Ime|Prezime|MobilniTelefon|TipKorisnika",
            new List<string>
            {
                "0000000000001|admin@community.com|admin123|Admin|Adminovic|0601234567|Administrator"
            });

        DataStorage.InitializeIfEmpty(
            DataStorage.GetFilePath("zgrade.csv"),
            "Sifra|Ulica|Broj|Naselje|Grad|Drzava|BrojSpratova|JmbgUpravnika|Status");

        DataStorage.InitializeIfEmpty(
            DataStorage.GetFilePath("stanovi.csv"),
            "BrojStana|Opis|BrojSoba|MaxBrojStanara|SifraZgrade");

        DataStorage.InitializeIfEmpty(
            DataStorage.GetFilePath("zahtevi.csv"),
            "Id|JmbgStanara|SifraZgrade|BrojStana|DatumKreiranja|Status|RazlogOdbijanja");
    }
}
