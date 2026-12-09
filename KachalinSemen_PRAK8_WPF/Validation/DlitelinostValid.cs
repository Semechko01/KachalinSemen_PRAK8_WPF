using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace KachalinSemen_PRAK8_WPF.Validation
{
    class DlitelinostValid : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString()?.Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Обязательное поле");
            }
            if(!int.TryParse(input,out int min))
            {
                return new ValidationResult(false, "Не число");
            }
            if(min < 0)
            {
                return new ValidationResult(false, "Минусовое число");
            }
            return ValidationResult.ValidResult;
        }
    }
}
