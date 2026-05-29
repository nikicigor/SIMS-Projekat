namespace CommunityHub.Application.Services;

using CommunityHub.Application.Domain;
using CommunityHub.Application.Domain.Enums;
using CommunityHub.Application.Repositories;

public class KorisnikService
{
    private readonly KorisnikRepository _repository = new();

    public Korisnik? PrijavaKorisnika(string email, string lozinka)
    {
        var korisnik = _repository.GetByEmail(email);
        if (korisnik != null && korisnik.Lozinka == lozinka)
            return korisnik;
        return null;
    }

    public string? RegistrujStanara(string jmbg, string email, string lozinka,
                                     string ime, string prezime, string mobilniTelefon)
    {
        if (_repository.GetByJmbg(jmbg) != null)
            return "Korisnik sa ovim JMBG-om vec postoji.";
        if (_repository.GetByEmail(email) != null)
            return "Korisnik sa ovim email-om vec postoji.";

        var korisnik = new Korisnik(jmbg, email, lozinka, ime, prezime,
                                     mobilniTelefon, TipKorisnika.Stanar);
        _repository.Add(korisnik);
        return null;
    }

    public string? RegistrujUpravnika(string jmbg, string email, string lozinka,
                                       string ime, string prezime, string mobilniTelefon)
    {
        if (_repository.GetByJmbg(jmbg) != null)
            return "Korisnik sa ovim JMBG-om vec postoji.";
        if (_repository.GetByEmail(email) != null)
            return "Korisnik sa ovim email-om vec postoji.";

        var korisnik = new Korisnik(jmbg, email, lozinka, ime, prezime,
                                     mobilniTelefon, TipKorisnika.Upravnik);
        _repository.Add(korisnik);
        return null;
    }
}
