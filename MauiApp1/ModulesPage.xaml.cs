namespace MauiApp1
{

    public partial class ModulesPage : ContentPage
    {
        public ModulesPage()
        {
            InitializeComponent();
        }
        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnModule1Clicked(object sender, EventArgs e)
        {
            // Переход на страницу модуля 1
            await Navigation.PushAsync(new Module1Page());
        }

        private async void OnModule2Clicked(object sender, EventArgs e)
        {
            // Переход на страницу модуля 2
            await Navigation.PushAsync(new Module2Page());
        }

        private async void OnModule3Clicked(object sender, EventArgs e)
        {
            // Переход на страницу модуля 3
            await Navigation.PushAsync(new Module3Page());
        }

        private async void OnModule4Clicked(object sender, EventArgs e)
        {
            // Переход на страницу модуля 4
            await Navigation.PushAsync(new Module4Page());
        }

        private async void OnModule5Clicked(object sender, EventArgs e)
        {
            // Переход на страницу модуля 5
            await Navigation.PushAsync(new Module5Page());
        }

        private async void OnModule6Clicked(object sender, EventArgs e)
        {
            // Переход на страницу модуля 6
            await Navigation.PushAsync(new Module6Page());
        }
    }
}