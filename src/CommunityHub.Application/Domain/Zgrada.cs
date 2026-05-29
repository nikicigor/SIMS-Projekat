namespace CommunityHub.Application.Domain;

using CommunityHub.Application.Domain.Enums;

public class Zgrada
{
    public string Sifra { get; private set; }
    public string Ulica { get; private set; }
    public string Broj { get; private set; }
    public string Naselje { get; private set; }
    public string Grad { get; private set; }
    public string Drzava { get; private set; }
    public int BrojSpratova { get; private set; }
    public string JmbgUpravnika { get; private set; }
    public StatusZgrade Status { get; private set; }

    public Zgrada(string sifra, string ulica, string broj, string naselje,
                  string grad, string drzava, int brojSpratova,
                  string jmbgUpravnika, StatusZgrade status)
    {
        Sifra = sifra;
        Ulica = ulica;
        Broj = broj;
        Naselje = naselje;
        Grad = grad;
        Drzava = drzava;
        BrojSpratova = brojSpratova;
        JmbgUpravnika = jmbgUpravnika;
        Status = status;
    }

    public void Odobri()
    {
        Status = StatusZgrade.Odobrena;
    }

    public void Odbij()
    {
        Status = StatusZgrade.Odbijena;
    }
}
