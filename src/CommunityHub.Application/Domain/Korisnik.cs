namespace CommunityHub.Application.Domain;

using CommunityHub.Application.Domain.Enums;

public class Korisnik
{
    public string Jmbg { get; private set; }
    public string Email { get; private set; }
    public string Lozinka { get; private set; }
    public string Ime { get; private set; }
    public string Prezime { get; private set; }
    public string MobilniTelefon { get; private set; }
    public TipKorisnika Tip { get; private set; }

    public Korisnik(string jmbg, string email, string lozinka, string ime,
                    string prezime, string mobilniTelefon, TipKorisnika tip)
    {
        Jmbg = jmbg;
        Email = email;
        Lozinka = lozinka;
        Ime = ime;
        Prezime = prezime;
        MobilniTelefon = mobilniTelefon;
        Tip = tip;
    }
}
