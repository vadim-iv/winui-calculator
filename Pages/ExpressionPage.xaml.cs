using Calculator.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Calculator.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ExpressionPage : Page
    {
        public ExpressionPage()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            var (success, result, error) =
                CalculatorService.Calculate(ExpressionInput.Text);

            ResultText.Text = success
                ? result.ToString(CultureInfo.InvariantCulture)
                : error ?? "Unknown error";

            ResultText.Style = (Style)Resources[
                success ? "ResultSuccessStyle" : "ResultErrorStyle"
            ];
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ExpressionInput.Text = string.Empty;
            ResultText.Text = "0";

            ResultText.Style = (Style)Resources["ResultSuccessStyle"];

            ExpressionInput.Focus(FocusState.Programmatic);
        }
    }
}
