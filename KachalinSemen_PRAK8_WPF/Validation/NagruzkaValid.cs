using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace KachalinSemen_PRAK8_WPF.Validation
{
    class NagruzkaValid : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString()?.Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Обязательное поле");
            }
            if(input.Length < 3)
            {
                return new ValidationResult(false, "Меньше трех символов");
            }
            return ValidationResult.ValidResult;
        }
    }
}
