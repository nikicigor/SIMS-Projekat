namespace CommunityHub.Application.Services;

using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Repositories;

public class ZahtevService
{
    private readonly ZahtevRepository _repository = new();

    public bool ImaStanaraUStanu(string sifraZgrade, int brojStana)
    {
        return _repository.GetAll().Any(z =>
            z.SifraZgrade == sifraZgrade &&
            z.BrojStana == brojStana &&
            z.Status == StatusZahteva.Odobren);
    }

    public void PodnosenjeZahteva(string jmbgStanara, string sifraZgrade, int brojStana)
    {
        int id = _repository.GetNextId();
        var zahtev = new Zahtev(id, jmbgStanara, sifraZgrade, brojStana,
                                 DateTime.Now, StatusZahteva.CekaOdobrenje);
        _repository.Add(zahtev);
    }

    public List<Zahtev> GetZahteviZaStanara(string jmbg)
    {
        return _repository.GetAll()
            .Where(z => z.JmbgStanara == jmbg)
            .ToList();
    }

    public List<Zahtev> GetZahteviZaStanara(string jmbg, StatusZahteva status)
    {
        return GetZahteviZaStanara(jmbg)
            .Where(z => z.Status == status)
            .ToList();
    }

    public List<Zahtev> GetZahteviZaZgradu(string sifraZgrade)
    {
        return _repository.GetAll()
            .Where(z => z.SifraZgrade == sifraZgrade)
            .ToList();
    }

    public List<Zahtev> GetZahteviZaUpravnika(string jmbgUpravnika,
                                                ZgradaRepository zgradaRepo)
    {
        var sifreZgrada = zgradaRepo.GetAll()
            .Where(z => z.JmbgUpravnika == jmbgUpravnika)
            .Select(z => z.Sifra)
            .ToHashSet();

        return _repository.GetAll()
            .Where(z => sifreZgrada.Contains(z.SifraZgrade))
            .ToList();
    }

    public void OdobriZahtev(int id)
    {
        var all = _repository.GetAll();
        var zahtev = all.FirstOrDefault(z => z.Id == id);
        if (zahtev != null)
        {
            zahtev.Odobri();
            _repository.Update(zahtev);
        }
    }

    public void OdbijZahtev(int id, string razlog)
    {
        var all = _repository.GetAll();
        var zahtev = all.FirstOrDefault(z => z.Id == id);
        if (zahtev != null)
        {
            zahtev.Odbij(razlog);
            _repository.Update(zahtev);
        }
    }

    public void PovuciZahtev(int id)
    {
        _repository.Delete(id);
    }
}
