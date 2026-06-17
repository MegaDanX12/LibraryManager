using LibraryManager.Models;
using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    [ValueConversion(typeof(GenreData), typeof(string))]
    public class GenreNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GenreData? genre = value as GenreData;
            if (genre is not null)
            {
                return genre.GenreName;
            }
            else
            {
                return string.Empty;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}