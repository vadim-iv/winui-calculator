using Calculator.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Globalization;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Calculator.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class StandardPage : Page
    {
        private const int MaxInputLength = 16;
        private string _currentInput = "0";
        private string? _firstOperand;
        private char? _operator;
        private bool _startNewInput = false;
        private char? _lastOperator;
        private string? _lastOperand;
        private bool _hasError;

        public StandardPage()
        {
            InitializeComponent();

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            DisplayText.Text = _currentInput;

            DisplayText.Style = (Style)Resources["DisplaySuccessStyle"];
        }

        private void Digit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Content is string digit)
            {
                PrepareNewInput();

                if (_currentInput.Length >= MaxInputLength) return;

                _currentInput = _currentInput switch
                {
                    "0" => digit,
                    "-0" => "-" + digit,
                    _ => _currentInput + digit
                };

                UpdateDisplay();
            }
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            PrepareNewInput();

            if (_currentInput.Length >= MaxInputLength) return;

            if (_currentInput.Contains('.')) return;

            _currentInput += '.';

            UpdateDisplay();
        }

        private void ToggleSign_Click(object sender, RoutedEventArgs e)
        {
            if (_hasError) return;

            if (_operator is not null) PrepareNewInput();
            else
            {
                ExpressionText.Text = string.Empty;

                _lastOperator = null;
                _lastOperand = null;
                _startNewInput = false;
            }

            _currentInput = _currentInput.StartsWith('-')
                ? _currentInput[1..]
                : "-" + _currentInput;

            UpdateDisplay();
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (_hasError) return;

            if (_startNewInput) return;

            if (_currentInput.Length > 1)
            {
                _currentInput = _currentInput[..^1];
            }
            else
            {
                _currentInput = "0";
            }

            if (_currentInput == "-")
            {
                _currentInput = "0";
            }

            UpdateDisplay();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ResetCalculator();
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            if (_hasError) return;

            if (sender is Button button &&
                button.Tag is string operation)
            {
                if (_operator is not null && !_startNewInput)
                {
                    if (!ExecuteCalculation()) return;
                }

                _firstOperand = _currentInput;
                _operator = operation[0];
                _startNewInput = true;

                _lastOperand = null;
                _lastOperator = null;

                ExpressionText.Text = $"{_firstOperand} {GetOperatorSymbol(_operator.Value)}";
            }


        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            if (_hasError) return;

            if (_operator is null)
            {
                if (_lastOperator is null || _lastOperand is null) return;

                _firstOperand = _currentInput;
                _operator = _lastOperator;
                _currentInput = _lastOperand;
            }

            _lastOperator = _operator;
            _lastOperand = _currentInput;

            if (!ExecuteCalculation()) return;

            _firstOperand = null;
            _operator = null;
            _startNewInput = true;
        }

        private void PrepareNewInput()
        {
            if (_hasError)
            {
                ResetCalculator();
            }

            if (_startNewInput)
            {
                if (_operator is null)
                {
                    ExpressionText.Text = string.Empty;

                    _lastOperand = null;
                    _lastOperator = null;
                }

                _currentInput = "0";
                _startNewInput = false;
            }
        }

        private static char GetOperatorSymbol(char operation)
        {
            return operation switch
            {
                '*' => '×',
                '/' => '÷',
                '-' => '−',
                _ => operation
            };
        }

        private bool ExecuteCalculation()
        {
            if (_firstOperand is null || _operator is null) return false;

            string expression = $"{_firstOperand}{_operator}{_currentInput}";

            var (success, result, error) = CalculatorService.Calculate(expression);

            ExpressionText.Text = $"{_firstOperand} {GetOperatorSymbol(_operator.Value)} {_currentInput} =";

            if (!success)
            {
                DisplayText.Text = error ?? "Unknown error";
                DisplayText.Style = (Style)Resources["DisplayErrorStyle"];

                _hasError = true;
                _firstOperand = null;
                _operator = null;
                _lastOperator = null;
                _lastOperand = null;

                return false;
            }

            _currentInput = result.ToString(CultureInfo.InvariantCulture);

            UpdateDisplay();

            return true;
        }

        private void ResetCalculator()
        {
            _currentInput = "0";
            _firstOperand = null;
            _operator = null;
            _startNewInput = false;

            _lastOperator = null;
            _lastOperand = null;
            _hasError = false;

            ExpressionText.Text = string.Empty;

            UpdateDisplay();
        }
    }
}
