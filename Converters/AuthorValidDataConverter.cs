using LibraryManager.Models;
using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    /// <summary>
    /// Convertitore per determinare se i dati necessari per un autore sono stati inseriti.
    /// </summary>
    public class AuthorValidDataConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string? name = values[0] as string;
            string? surname = values[1] as string;
            return !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(surname);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}