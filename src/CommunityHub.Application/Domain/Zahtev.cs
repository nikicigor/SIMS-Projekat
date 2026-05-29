namespace CommunityHub.Application.Domain;

using CommunityHub.Application.Domain.Enums;

public class Zahtev
{
    public int Id { get; private set; }
    public string JmbgStanara { get; private set; }
    public string SifraZgrade { get; private set; }
    public int BrojStana { get; private set; }
    public DateTime DatumKreiranja { get; private set; }
    public StatusZahteva Status { get; private set; }
    public string? RazlogOdbijanja { get; private set; }

    public Zahtev(int id, string jmbgStanara, string sifraZgrade, int brojStana,
                  DateTime datumKreiranja, StatusZahteva status, string? razlogOdbijanja = null)
    {
        Id = id;
        JmbgStanara = jmbgStanara;
        SifraZgrade = sifraZgrade;
        BrojStana = brojStana;
        DatumKreiranja = datumKreiranja;
        Status = status;
        RazlogOdbijanja = razlogOdbijanja;
    }

    public void Odobri()
    {
        Status = StatusZahteva.Odobren;
    }

    public void Odbij(string razlog)
    {
        Status = StatusZahteva.Odbijen;
        RazlogOdbijanja = razlog;
    }
}
