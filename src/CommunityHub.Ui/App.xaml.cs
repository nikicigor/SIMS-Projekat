using CommunityHub.Application.Repositories;

namespace CommunityHub.Ui;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        SeedData.Initialize();
    }
}