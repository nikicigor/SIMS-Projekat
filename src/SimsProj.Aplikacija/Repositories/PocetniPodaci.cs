namespace SimsProj.Aplikacija.Repositories;

public static class PocetniPodaci
{
    public static void Initialize()
    {
        SkladistePodataka.InitializeIfEmpty(
            SkladistePodataka.GetFilePath("korisnici.csv"),
            "Jmbg|Email|Lozinka|Ime|Prezime|MobilniTelefon|TipKorisnika",
            new List<string>
            {
                "0000000000001|admin@community.com|admin123|Admin|Adminovic|0601234567|Administrator"
            });

        SkladistePodataka.InitializeIfEmpty(
            SkladistePodataka.GetFilePath("zgrade.csv"),
            "Sifra|Ulica|Broj|Naselje|Grad|Drzava|BrojSpratova|JmbgUpravnika|Status");

        SkladistePodataka.InitializeIfEmpty(
            SkladistePodataka.GetFilePath("stanovi.csv"),
            "BrojStana|Opis|BrojSoba|MaxBrojStanara|SifraZgrade");

        SkladistePodataka.InitializeIfEmpty(
            SkladistePodataka.GetFilePath("zahtevi.csv"),
            "Id|JmbgStanara|SifraZgrade|BrojStana|DatumKreiranja|Status|RazlogOdbijanja");
    }
}
