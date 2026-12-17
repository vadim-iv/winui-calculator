using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System.Runtime.InteropServices;
using Windows.UI;
using System.IO;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Calculator
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
        }

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new Window();

            var mainPage = new MainPage();
            _window.Content = mainPage;
            

            mainPage.Loaded += (_, _) => UpdateTitleBar(mainPage);

            mainPage.ActualThemeChanged += (_, _) => UpdateTitleBar(mainPage);

            _window.Title = "Calculator";

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(_window);

            double scale = GetDpiForWindow(hwnd) / 96.0;

            _window.AppWindow.Resize(
                new Windows.Graphics.SizeInt32(
                    (int)(360 * scale),
                    (int)(460 * scale)
                )
            );

            if (_window.AppWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.PreferredMinimumWidth =
                    (int)(300 * scale);

                presenter.PreferredMinimumHeight =
                    (int)(400 * scale);
            }

            string iconPath = Path.Combine(
                AppContext.BaseDirectory,
                "Assets",
                "Calculator.ico"
            );

            if (File.Exists(iconPath))
            {
                _window.AppWindow.SetIcon(iconPath);
            }

            _window.Activate();
        }

        private void UpdateTitleBar(MainPage page)
        {
            if (_window is null ||
                !AppWindowTitleBar.IsCustomizationSupported())
            {
                return;
            }

            var titleBar = _window.AppWindow.TitleBar;

            bool isDark = page.ActualTheme == ElementTheme.Dark;

            Color background = page.BackgroundColor;

            Color foreground = isDark
                ? Microsoft.UI.Colors.White
                : Microsoft.UI.Colors.Black;

            titleBar.BackgroundColor = background;
            titleBar.ForegroundColor = foreground;

            titleBar.ButtonBackgroundColor = background;
            titleBar.ButtonForegroundColor = foreground;

            titleBar.ButtonHoverBackgroundColor = isDark
                ? Color.FromArgb(255, 63, 63, 70)
                : Color.FromArgb(255, 228, 228, 231);

            titleBar.ButtonPressedBackgroundColor = isDark
                ? Color.FromArgb(255, 82, 82, 91)
                : Color.FromArgb(255, 212, 212, 216);

            titleBar.ButtonHoverForegroundColor = foreground;
            titleBar.ButtonPressedForegroundColor = foreground;

            titleBar.InactiveBackgroundColor = background;
            titleBar.ButtonInactiveBackgroundColor = background;
        }
    }
}
