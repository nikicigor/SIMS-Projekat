namespace CommunityHub.Application.Services;

using CommunityHub.Application.Domain;
using CommunityHub.Application.Repositories;

public class StanService
{
    private readonly StanRepository _repository = new();

    public List<Stan> GetStanoviZaZgradu(string sifraZgrade)
    {
        return _repository.GetByZgrada(sifraZgrade);
    }

    public string? DodajStan(int brojStana, string opis, int brojSoba,
                              int maxBrojStanara, string sifraZgrade)
    {
        var postojeci = _repository.GetByZgrada(sifraZgrade);
        if (postojeci.Any(s => s.BrojStana == brojStana))
            return "Stan sa ovim brojem vec postoji u ovoj zgradi.";

        var stan = new Stan(brojStana, opis, brojSoba, maxBrojStanara, sifraZgrade);
        _repository.Add(stan);
        return null;
    }
}
