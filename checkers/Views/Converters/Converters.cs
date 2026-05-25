using System;
using System.Globalization;
using System.Windows.Data;
using CheckersGame.Models.Enums;

namespace CheckersGame.Views.Converters
{
    /// <summary>
    /// Конвертер для RadioButton: IsChecked = (SelectedMode == ConverterParameter).
    /// ConverterParameter передаётся как строка, совпадающая с именем значения enum.
    /// </summary>
    [ValueConversion(typeof(Enum), typeof(bool))]
    public class EnumToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is string s && value != null)
                return value.ToString() == s;
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b && b && parameter is string s)
                return Enum.Parse(targetType, s);
            return Binding.DoNothing;
        }
    }

    /// <summary>Возвращает локализованное название режима игры.</summary>
    [ValueConversion(typeof(GameMode), typeof(string))]
    public class GameModeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is GameMode m)
                switch (m)
                {
                    case GameMode.Russian:   return "Русские шашки";
                    case GameMode.Brazilian: return "Бразильские шашки";
                    case GameMode.Giveaway:  return "Поддавки";
                }
            return "Шашки";
        }

        public object ConvertBack(object value, Type t, object p, CultureInfo c) =>
            throw new NotSupportedException();
    }
}
