using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace KachalinSemen_PRAK8_WPF.Validation
{
    class TypeValid : ValidationRule
    {
        private readonly string[] types_trenirovok =
        {
            "Силовая", "Кардио", "Функциональная", "Интервальная", "Восстановительная"
        };
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString()?.Trim();
            if(input == string.Empty)
            {
                return new ValidationResult(false, "Обязательное поле");
            }
            if (!types_trenirovok.Contains(input))
            {
                return new ValidationResult(false, "Такого типа тренировки нету");
            }
            return ValidationResult.ValidResult;
        }
    }
}
