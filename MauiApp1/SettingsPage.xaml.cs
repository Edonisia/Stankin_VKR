using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace MauiApp1
{
    public partial class SettingsPage : ContentPage
    {
        private AppTheme _currentTheme = AppTheme.Unspecified;

        public SettingsPage()
        {
            InitializeComponent();

            this.BackgroundColor = Application.Current.RequestedTheme == AppTheme.Dark
                ? Color.FromArgb("#121212")
                : Colors.White;

            // Загрузка текущей темы
            LoadCurrentTheme();

            // Обработчики кликов по темам
            AddThemeClickHandlers();

            // Установка начальных значений
            LanguagePicker.SelectedIndex = 0;
            DateFormatPicker.SelectedIndex = 0;
        }

        private void LoadCurrentTheme()
        {
            _currentTheme = Application.Current.UserAppTheme;
            if (_currentTheme == AppTheme.Unspecified)
            {
                _currentTheme = Application.Current.RequestedTheme;
            }
            UpdateThemeSelection();
        }

        private void AddThemeClickHandlers()
        {
            var lightTap = new TapGestureRecognizer();
            lightTap.Tapped += (s, e) => ChangeTheme(AppTheme.Light);
            LightThemeFrame.GestureRecognizers.Add(lightTap);

            var autoTap = new TapGestureRecognizer();
            autoTap.Tapped += (s, e) => ChangeTheme(AppTheme.Unspecified);
            AutoThemeFrame.GestureRecognizers.Add(autoTap);

            var darkTap = new TapGestureRecognizer();
            darkTap.Tapped += (s, e) => ChangeTheme(AppTheme.Dark);
            DarkThemeFrame.GestureRecognizers.Add(darkTap);
        }

        private async void ChangeTheme(AppTheme theme)
        {
            _currentTheme = theme;
            Application.Current.UserAppTheme = theme;

            // Анимация смены темы
            await UpdateThemeSelectionWithAnimation();

            await DisplayAlert("Тема изменена",
                theme == AppTheme.Unspecified ? "Тема установлена: Авто (следует системным настройкам)" :
                theme == AppTheme.Light ? "Тема установлена: Светлая" : "Тема установлена: Темная",
                "OK");
        }

        private async Task UpdateThemeSelectionWithAnimation()
        {
            // Сначала сбрасываем все
            ResetThemeFrames();

            // Затем выделяем выбранную тему с анимацией
            Frame selectedFrame = _currentTheme switch
            {
                AppTheme.Light => LightThemeFrame,
                AppTheme.Dark => DarkThemeFrame,
                _ => AutoThemeFrame
            };

            // Анимация выбора
            await selectedFrame.ScaleTo(0.95, 50);
            await selectedFrame.ScaleTo(1, 50);

            UpdateThemeColors(selectedFrame);
        }

        private void ResetThemeFrames()
        {
            var frames = new[] { LightThemeFrame, AutoThemeFrame, DarkThemeFrame };

            foreach (var frame in frames)
            {
                if (Application.Current.RequestedTheme == AppTheme.Dark)
                {
                    frame.BackgroundColor = Color.FromArgb("#2D2D2D");
                    frame.BorderColor = Color.FromArgb("#424242");
                }
                else
                {
                    frame.BackgroundColor = Colors.White;
                    frame.BorderColor = Colors.LightGray;
                }

                UpdateFrameTextColor(frame, Application.Current.RequestedTheme == AppTheme.Dark);
            }
        }

        private void UpdateThemeColors(Frame selectedFrame)
        {
            if (Application.Current.RequestedTheme == AppTheme.Dark)
            {
                selectedFrame.BackgroundColor = Color.FromArgb("#64B5F6");
                selectedFrame.BorderColor = Color.FromArgb("#64B5F6");
                UpdateFrameTextColor(selectedFrame, true, true);
            }
            else
            {
                selectedFrame.BackgroundColor = Color.FromArgb("#2196F3");
                selectedFrame.BorderColor = Color.FromArgb("#2196F3");
                UpdateFrameTextColor(selectedFrame, false, true);
            }
        }
        private void UpdateFrameTextColor(Frame frame, bool isDarkTheme, bool isSelected = false)
        {
            if (frame.Content is VerticalStackLayout layout)
            {
                foreach (var child in layout.Children)
                {
                    if (child is Label label)
                    {
                        label.TextColor = isSelected ? Colors.White :
                            isDarkTheme ? Color.FromArgb("#E0E0E0") : Colors.Black;
                    }
                }
            }
        }

        private void UpdateThemeSelection()
        {
            ResetThemeFrames();

            Frame selectedFrame = _currentTheme switch
            {
                AppTheme.Light => LightThemeFrame,
                AppTheme.Dark => DarkThemeFrame,
                _ => AutoThemeFrame
            };

            UpdateThemeColors(selectedFrame);
        }

        private async void OnSaveSettingsClicked(object sender, EventArgs e)
        {
            // Сохранение настроек в Preferences
            Preferences.Set("AppTheme", (int)_currentTheme);
            Preferences.Set("Language", LanguagePicker.SelectedItem?.ToString() ?? "Русский");
            Preferences.Set("DateFormat", DateFormatPicker.SelectedItem?.ToString() ?? "DD.MM.YYYY");
            Preferences.Set("NightMode", NightModeSwitch.IsToggled);
            Preferences.Set("Notifications", NotificationsSwitch.IsToggled);
            Preferences.Set("EmailNewsletter", EmailNewsletterSwitch.IsToggled);
            Preferences.Set("AutoSave", AutoSaveSwitch.IsToggled);

            await DisplayAlert("Сохранено", "Настройки успешно сохранены!", "OK");
        }

        private async void OnResetSettingsClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Сброс настроек",
                "Вы уверены, что хотите сбросить все настройки к значениям по умолчанию?",
                "Да", "Нет");

            if (answer)
            {
                // Сброс настроек
                ChangeTheme(AppTheme.Unspecified);
                LanguagePicker.SelectedIndex = 0;
                DateFormatPicker.SelectedIndex = 0;
                NightModeSwitch.IsToggled = false;
                NotificationsSwitch.IsToggled = true;
                EmailNewsletterSwitch.IsToggled = false;
                AutoSaveSwitch.IsToggled = true;

                // Очистка сохраненных настроек
                Preferences.Clear();

                await DisplayAlert("Сброшено", "Настройки сброшены к значениям по умолчанию.", "OK");
            }
        }

        private async void OnClearCacheClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Очистка кэша",
                "Вы уверены, что хотите очистить кэш приложения? Это освободит примерно 125.4 MB.",
                "Очистить", "Отмена");

            if (answer)
            {
                // Здесь должен быть код очистки кэша
                // В реальном приложении нужно очистить файлы кэша

                await DisplayAlert("Кэш очищен", "Кэш приложения успешно очищен.", "OK");
            }
        }

        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}