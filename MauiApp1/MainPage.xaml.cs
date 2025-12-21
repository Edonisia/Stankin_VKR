namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnStartButtonClicked(object sender, EventArgs e)
        {
            // Создаем новую страницу
            var newModulesPage = new ModulesPage();

            // Переходим на новую страницу
            await Navigation.PushAsync(newModulesPage);
        }

        private async void OnInfoButtonClicked(object sender, EventArgs e)
        {
            // Создаем новую страницу
            var newInfoPage = new InfoPage();

            // Переходим на новую страницу
            await Navigation.PushAsync(newInfoPage);
        }

        private async void OnSettingsButtonClicked(object sender, EventArgs e)
        {
            // Создаем новую страницу
            var newSettingsPage = new SettingsPage();

            // Переходим на новую страницу
            await Navigation.PushAsync(newSettingsPage);
        }
    }
}
