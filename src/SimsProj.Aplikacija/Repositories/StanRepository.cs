namespace SimsProj.Aplikacija.Repositories;

using SimsProj.Aplikacija.Domain;

public class StanRepository
{
    private readonly string _filePath = SkladistePodataka.GetFilePath("stanovi.csv");
    private const string Zaglavlje = "BrojStana|Opis|BrojSoba|MaxBrojStanara|SifraZgrade";

    public List<Stan> GetAll()
    {
        var records = SkladistePodataka.ReadAllRecords(_filePath);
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
        SkladistePodataka.WriteAllRecords(_filePath, Zaglavlje, lines);
    }
}
