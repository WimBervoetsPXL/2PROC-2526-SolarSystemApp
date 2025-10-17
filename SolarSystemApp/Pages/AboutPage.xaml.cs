namespace SolarSystemApp.Pages;

public partial class AboutPage : ContentPage
{
	public AboutPage()
	{
		InitializeComponent();
	}

    private async void GotoBodiesPage_Clicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync("//Bodies");
	}
}