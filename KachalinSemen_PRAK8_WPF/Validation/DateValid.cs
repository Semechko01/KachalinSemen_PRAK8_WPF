using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace KachalinSemen_PRAK8_WPF.Validation
{
    class DateValid : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Ввод даты обязательный");
            }
            var input = (value ?? null).ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод даты обязательный");
            }
            
            if(DateTime.TryParse(input, out DateTime valid))
            {
                if(valid > DateTime.Today)
                {
                    return new ValidationResult(false, "Дата не может быть из будущего");
                }
                return ValidationResult.ValidResult;
            }
            return new ValidationResult(false, "Не дата");
        }
    }
}
