namespace SolarSystemApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(AstronomicalBodyPage), typeof(AstronomicalBodyPage));
    }
}
