namespace SimsProj.Aplikacija.Repositories;

using SimsProj.Aplikacija.Domain;
using SimsProj.Aplikacija.Domain.Enums;

public class ZahtevRepository
{
    private readonly string _filePath = SkladistePodataka.GetFilePath("zahtevi.csv");
    private const string Zaglavlje = "Id|JmbgStanara|SifraZgrade|BrojStana|DatumKreiranja|Status|RazlogOdbijanja";

    public List<Zahtev> GetAll()
    {
        var records = SkladistePodataka.ReadAllRecords(_filePath);
        return records.Select(r => new Zahtev(
            int.Parse(r[0]), r[1], r[2], int.Parse(r[3]),
            DateTime.Parse(r[4]),
            Enum.Parse<StatusZahteva>(r[5]),
            string.IsNullOrEmpty(r[6]) ? null : r[6]
        )).ToList();
    }

    public int GetNextId()
    {
        var all = GetAll();
        return all.Count == 0 ? 1 : all.Max(z => z.Id) + 1;
    }

    public void Add(Zahtev zahtev)
    {
        var all = GetAll();
        all.Add(zahtev);
        SaveAll(all);
    }

    public void Update(Zahtev zahtev)
    {
        var all = GetAll();
        var index = all.FindIndex(z => z.Id == zahtev.Id);
        if (index >= 0)
        {
            all[index] = zahtev;
            SaveAll(all);
        }
    }

    public void Delete(int id)
    {
        var all = GetAll();
        all.RemoveAll(z => z.Id == id);
        SaveAll(all);
    }

    private void SaveAll(List<Zahtev> zahtevi)
    {
        var lines = zahtevi.Select(z =>
            $"{z.Id}|{z.JmbgStanara}|{z.SifraZgrade}|{z.BrojStana}|{z.DatumKreiranja:yyyy-MM-dd}|{z.Status}|{z.RazlogOdbijanja ?? ""}"
        ).ToList();
        SkladistePodataka.WriteAllRecords(_filePath, Zaglavlje, lines);
    }
}
