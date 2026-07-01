namespace SimsProj.Aplikacija.Repositories;

using SimsProj.Aplikacija.Domain;
using SimsProj.Aplikacija.Domain.Enums;

public class KorisnikRepository
{
    private readonly string _filePath = SkladistePodataka.GetFilePath("korisnici.csv");
    private const string Zaglavlje = "Jmbg|Email|Lozinka|Ime|Prezime|MobilniTelefon|TipKorisnika";

    public List<Korisnik> GetAll()
    {
        var records = SkladistePodataka.ReadAllRecords(_filePath);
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
        SkladistePodataka.WriteAllRecords(_filePath, Zaglavlje, lines);
    }
}
