namespace CommunityHub.Application.Repositories;

using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;

public class ZgradaRepository
{
    private readonly string _filePath = DataStorage.GetFilePath("zgrade.csv");
    private const string Header = "Sifra|Ulica|Broj|Naselje|Grad|Drzava|BrojSpratova|JmbgUpravnika|Status";

    public List<Zgrada> GetAll()
    {
        var records = DataStorage.ReadAllRecords(_filePath);
        return records.Select(r => new Zgrada(
            r[0], r[1], r[2], r[3], r[4], r[5],
            int.Parse(r[6]), r[7],
            Enum.Parse<StatusZgrade>(r[8])
        )).ToList();
    }

    public Zgrada? GetBySifra(string sifra)
    {
        return GetAll().FirstOrDefault(z => z.Sifra == sifra);
    }

    public void Add(Zgrada zgrada)
    {
        var all = GetAll();
        all.Add(zgrada);
        SaveAll(all);
    }

    public void Update(Zgrada zgrada)
    {
        var all = GetAll();
        var index = all.FindIndex(z => z.Sifra == zgrada.Sifra);
        if (index >= 0)
        {
            all[index] = zgrada;
            SaveAll(all);
        }
    }

    private void SaveAll(List<Zgrada> zgrade)
    {
        var lines = zgrade.Select(z =>
            $"{z.Sifra}|{z.Ulica}|{z.Broj}|{z.Naselje}|{z.Grad}|{z.Drzava}|{z.BrojSpratova}|{z.JmbgUpravnika}|{z.Status}"
        ).ToList();
        DataStorage.WriteAllRecords(_filePath, Header, lines);
    }
}
