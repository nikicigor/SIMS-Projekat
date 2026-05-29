namespace CommunityHub.Application.Repositories;

using CommunityHub.Application.Domain;

public class StanRepository
{
    private readonly string _filePath = DataStorage.GetFilePath("stanovi.csv");
    private const string Header = "BrojStana|Opis|BrojSoba|MaxBrojStanara|SifraZgrade";

    public List<Stan> GetAll()
    {
        var records = DataStorage.ReadAllRecords(_filePath);
        return records.Select(r => new Stan(
            int.Parse(r[0]), r[1], int.Parse(r[2]),
            int.Parse(r[3]), r[4]
        )).ToList();
    }

    public List<Stan> GetByZgrada(string sifraZgrade)
    {
        return GetAll().Where(s => s.SifraZgrade == sifraZgrade).ToList();
    }

    public void Add(Stan stan)
    {
        var all = GetAll();
        all.Add(stan);
        SaveAll(all);
    }

    private void SaveAll(List<Stan> stanovi)
    {
        var lines = stanovi.Select(s =>
            $"{s.BrojStana}|{s.Opis}|{s.BrojSoba}|{s.MaxBrojStanara}|{s.SifraZgrade}"
        ).ToList();
        DataStorage.WriteAllRecords(_filePath, Header, lines);
    }
}
