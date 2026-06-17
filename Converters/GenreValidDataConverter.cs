using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    [ValueConversion(typeof(string), typeof(bool))]
    public class GenreValidDataConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string? name = value as string;
            return !string.IsNullOrWhiteSpace(name);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}