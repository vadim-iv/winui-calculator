using Calculator.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Calculator
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// Add your UI logic, event handlers, and data binding here.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public Color BackgroundColor => ((SolidColorBrush)RootGrid.Background).Color;
        public MainPage()
        {
            InitializeComponent();

            ExpressionSelector.Checked += ModeSelector_Checked;
            StandardSelector.Checked += ModeSelector_Checked;

            ExpressionSelector.IsChecked = true;
        }

        private void ModeSelector_Checked(
            object sender,
            RoutedEventArgs e)
        {
            if (sender == ExpressionSelector)
            {
                ContentFrame.Navigate(typeof(ExpressionPage));
            }
            else if (sender == StandardSelector)
            {
                ContentFrame.Navigate(typeof(StandardPage));
            }
        }
    }
}
