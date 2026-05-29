namespace CommunityHub.Application.Services;

using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Repositories;

public class ZgradaService
{
    private readonly ZgradaRepository _zgradaRepository = new();
    private readonly StanRepository _stanRepository = new();

    public List<Zgrada> GetSveOdobrene()
    {
        return _zgradaRepository.GetAll()
            .Where(z => z.Status == StatusZgrade.Odobrena)
            .ToList();
    }

    public List<Zgrada> GetSveOdobreneSortirano()
    {
        return GetSveOdobrene()
            .OrderBy(z => z.BrojSpratova)
            .ToList();
    }

    public List<Zgrada> GetZaUpravnika(string jmbgUpravnika)
    {
        return _zgradaRepository.GetAll()
            .Where(z => z.JmbgUpravnika == jmbgUpravnika)
            .ToList();
    }

    public List<Zgrada> PretragaPoAdresi(string upit)
    {
        return GetSveOdobrene()
            .Where(z => $"{z.Ulica} {z.Broj}"
                .Contains(upit, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Zgrada> PretragaPoNaselju(string upit)
    {
        return GetSveOdobrene()
            .Where(z => z.Naselje.Contains(upit, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Zgrada> PretragaPoBrojuSpratova(int brojSpratova)
    {
        return GetSveOdobrene()
            .Where(z => z.BrojSpratova == brojSpratova)
            .ToList();
    }

    public List<Zgrada> PretragaPoBrojuSoba(int brojSoba)
    {
        var sifreZgrada = _stanRepository.GetAll()
            .Where(s => s.BrojSoba == brojSoba)
            .Select(s => s.SifraZgrade)
            .Distinct()
            .ToHashSet();

        return GetSveOdobrene()
            .Where(z => sifreZgrada.Contains(z.Sifra))
            .ToList();
    }

    public List<Zgrada> PretragaPoBrojuStanara(int maxBrojStanara)
    {
        var sifreZgrada = _stanRepository.GetAll()
            .Where(s => s.MaxBrojStanara == maxBrojStanara)
            .Select(s => s.SifraZgrade)
            .Distinct()
            .ToHashSet();

        return GetSveOdobrene()
            .Where(z => sifreZgrada.Contains(z.Sifra))
            .ToList();
    }

    public List<Zgrada> PretragaSobeIStanari(int brojSoba, int maxStanara, bool koristiAnd)
    {
        var stanovi = _stanRepository.GetAll();
        HashSet<string> sifreZgrada;

        if (koristiAnd)
        {
            sifreZgrada = stanovi
                .Where(s => s.BrojSoba == brojSoba && s.MaxBrojStanara == maxStanara)
                .Select(s => s.SifraZgrade)
                .Distinct()
                .ToHashSet();
        }
        else
        {
            sifreZgrada = stanovi
                .Where(s => s.BrojSoba == brojSoba || s.MaxBrojStanara == maxStanara)
                .Select(s => s.SifraZgrade)
                .Distinct()
                .ToHashSet();
        }

        return GetSveOdobrene()
            .Where(z => sifreZgrada.Contains(z.Sifra))
            .ToList();
    }

    public string? DodajZgradu(string sifra, string ulica, string broj, string naselje,
                                string grad, string drzava, int brojSpratova, string jmbgUpravnika)
    {
        if (_zgradaRepository.GetBySifra(sifra) != null)
            return "Zgrada sa ovom sifrom vec postoji.";

        var zgrada = new Zgrada(sifra, ulica, broj, naselje, grad, drzava,
                                 brojSpratova, jmbgUpravnika, StatusZgrade.CekaOdobrenje);
        _zgradaRepository.Add(zgrada);
        return null;
    }

    public void OdobriZgradu(string sifra)
    {
        var zgrada = _zgradaRepository.GetBySifra(sifra);
        if (zgrada != null)
        {
            zgrada.Odobri();
            _zgradaRepository.Update(zgrada);
        }
    }

    public void OdbijZgradu(string sifra)
    {
        var zgrada = _zgradaRepository.GetBySifra(sifra);
        if (zgrada != null)
        {
            zgrada.Odbij();
            _zgradaRepository.Update(zgrada);
        }
    }
}
