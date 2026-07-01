using SimsProj.Aplikacija.Repositories;

namespace SimsProj.Ui;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        PocetniPodaci.Initialize();
    }
}