namespace MauiApp1;

public partial class Module1Page : ContentPage
{
	public Module1Page()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnSection1Clicked(object sender, EventArgs e)
    {
        // Переход на страницу раздела 1
        await Navigation.PushAsync(new Section1Page());
    }

    private async void OnSection2Clicked(object sender, EventArgs e)
    {
        // Переход на страницу раздела 2
        await Navigation.PushAsync(new Section2Page());
    }

    private async void OnSection3Clicked(object sender, EventArgs e)
    {
        // Переход на страницу раздела 3
        await Navigation.PushAsync(new Section3Page());
    }

    private async void OnSection4Clicked(object sender, EventArgs e)
    {
        // Переход на страницу раздела 4
        await Navigation.PushAsync(new Section4Page());
    }

    private async void OnSection5Clicked(object sender, EventArgs e)
    {
        // Переход на страницу раздела 5
        await Navigation.PushAsync(new Section5Page());
    }
}