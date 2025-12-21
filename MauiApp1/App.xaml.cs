namespace MauiApp1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            if (Preferences.ContainsKey("AppTheme"))
            {
                var savedTheme = (AppTheme)Preferences.Get("AppTheme", (int)AppTheme.Unspecified);
                UserAppTheme = savedTheme;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}