using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    /// <summary>
    /// Convertitore per determinare se i dati necessari per un libro sono stati inseriti.
    /// </summary>
    public class BookValidDataConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string? title = values[0] as string;
            int selectedAuthor = (int)values[1];
            return !string.IsNullOrWhiteSpace(title) && selectedAuthor != -1;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}