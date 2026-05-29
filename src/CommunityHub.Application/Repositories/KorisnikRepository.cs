namespace CommunityHub.Application.Repositories;

using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;

public class KorisnikRepository
{
    private readonly string _filePath = DataStorage.GetFilePath("korisnici.csv");
    private const string Header = "Jmbg|Email|Lozinka|Ime|Prezime|MobilniTelefon|TipKorisnika";

    public List<Korisnik> GetAll()
    {
        var records = DataStorage.ReadAllRecords(_filePath);
        return records.Select(r => new Korisnik(
            r[0], r[1], r[2], r[3], r[4], r[5],
            Enum.Parse<TipKorisnika>(r[6])
        )).ToList();
    }

    public Korisnik? GetByEmail(string email)
    {
        return GetAll().FirstOrDefault(k =>
            k.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public Korisnik? GetByJmbg(string jmbg)
    {
        return GetAll().FirstOrDefault(k => k.Jmbg == jmbg);
    }

    public void Add(Korisnik korisnik)
    {
        var all = GetAll();
        all.Add(korisnik);
        SaveAll(all);
    }

    private void SaveAll(List<Korisnik> korisnici)
    {
        var lines = korisnici.Select(k =>
            $"{k.Jmbg}|{k.Email}|{k.Lozinka}|{k.Ime}|{k.Prezime}|{k.MobilniTelefon}|{k.Tip}"
        ).ToList();
        DataStorage.WriteAllRecords(_filePath, Header, lines);
    }
}
