using LibraryManager.Models;
using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    /// <summary>
    /// Convertitore da <see cref="AuthorData"/> a stringa.
    /// </summary>
    [ValueConversion(typeof(AuthorData[]), typeof(string[]))]
    public class AuthorDataToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            AuthorData[] data = (value as AuthorData[])!;
            string[] strings = new string[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                strings[i] = $"{data[i].Name} {data[i].Surname}";
            }
            return strings;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}