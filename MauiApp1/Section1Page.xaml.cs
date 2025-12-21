namespace MauiApp1;

public partial class Section1Page : ContentPage
{
	public Section1Page()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        // Возврат на предыдущую страницу (список разделов)
        await Navigation.PopAsync();
    }
    private async void OnNextButtonClicked(object sender, EventArgs e)
    {
        // Переход к следующему разделу
        await Navigation.PushAsync(new Section2Page());
    }

    private async void OnResourcesButtonClicked(object sender, EventArgs e)
    {
        // Открытие дополнительных ресурсов
        await DisplayAlert("Ресурсы", "Открытие дополнительных материалов...", "OK");
    }

    private async void OnVideoButtonClicked(object sender, EventArgs e)
    {
        // Открытие видео-материалов
        await DisplayAlert("Видео", "Открытие видео-материалов...", "OK");
    }
}