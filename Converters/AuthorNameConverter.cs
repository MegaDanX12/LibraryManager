using LibraryManager.Models;
using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    [ValueConversion(typeof(AuthorData), typeof(string))]
    public class AuthorNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            AuthorData? author = value as AuthorData;
            if (author is not null)
            {
                return $"{author.Name} {author.Surname}";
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