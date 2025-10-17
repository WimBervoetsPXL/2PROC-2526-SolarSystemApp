using System.Threading.Tasks;

namespace SolarSystemApp.Pages;

public partial class AstronomicalBodiesPage : ContentPage
{
	public AstronomicalBodiesPage()
	{
		InitializeComponent();
    }

    private async void OnGotoEarthPage(object sender, EventArgs e)
    {
        Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "Body", "earth" }
        };
        await Shell.Current.GoToAsync(nameof(AstronomicalBodyPage), parameters);
    }

    private async void OnGotoMoonPage(object sender, EventArgs e)
    {
        Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "Body", "moon" }
        };
        await Shell.Current.GoToAsync(nameof(AstronomicalBodyPage), parameters);
    }

    private async void OnGotoCometPage(object sender, EventArgs e)
    {
        Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "Body", "comet" }
        };
        await Shell.Current.GoToAsync(nameof(AstronomicalBodyPage), parameters);
    }

    private async void OnGotoSunPage(object sender, EventArgs e)
    {
        Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "Body", "sun" }
        };
        await Shell.Current.GoToAsync(nameof(AstronomicalBodyPage), parameters);
    }
}