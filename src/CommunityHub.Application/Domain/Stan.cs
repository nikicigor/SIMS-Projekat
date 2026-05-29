namespace CommunityHub.Application.Domain;

public class Stan
{
    public int BrojStana { get; private set; }
    public string Opis { get; private set; }
    public int BrojSoba { get; private set; }
    public int MaxBrojStanara { get; private set; }
    public string SifraZgrade { get; private set; }

    public Stan(int brojStana, string opis, int brojSoba,
                int maxBrojStanara, string sifraZgrade)
    {
        BrojStana = brojStana;
        Opis = opis;
        BrojSoba = brojSoba;
        MaxBrojStanara = maxBrojStanara;
        SifraZgrade = sifraZgrade;
    }
}
