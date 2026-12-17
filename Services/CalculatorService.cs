using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Calculator.Services
{
    public static class CalculatorService
    {
        public static ( bool Success, decimal Result, string? ErrorMessage) Calculate(string expression)
        {
            expression = expression.Trim();

            if(expression.Length < 3)
            {
                return (false, 0m, "Invalid expression");
            }

            char[] operators = { '+', '-', '*', '/' };

            int operatorIndex = expression.IndexOfAny(operators, 1);

            if (operatorIndex == -1)
            {
                return (false, 0m, "Missing operator");
            }

            string left = expression.Substring(0, operatorIndex);
            char operation = expression[operatorIndex];
            string right = expression.Substring(operatorIndex + 1);

            NumberStyles numberStyles =
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowDecimalPoint;

            if (!decimal.TryParse(
                left.Trim().Replace(',', '.'),
                numberStyles,
                CultureInfo.InvariantCulture,
                out decimal firstNumber))
            {
                return (false, 0m, "Invalid first number");
            }

            if (!decimal.TryParse(
                right.Trim().Replace(',', '.'),
                numberStyles,
                CultureInfo.InvariantCulture,
                out decimal secondNumber))
            {
                return (false, 0m, "Invalid second number");
            }

            if (operation == '/' && secondNumber == 0)
            {
                return (false, 0m, "Cannot divide by zero");
            }

            try
            {
                decimal result = operation switch
                {
                    '+' => firstNumber + secondNumber,
                    '-' => firstNumber - secondNumber,
                    '*' => firstNumber * secondNumber,
                    '/' => firstNumber / secondNumber,
                    _ => throw new InvalidOperationException()
                };

                return (true, result, null);
            }
            catch (OverflowException)
            {
                return (false, 0m, "Result is too large");
            }
        }
    }
}
