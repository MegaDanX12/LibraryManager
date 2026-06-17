using LibraryManager.Models;
using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    [ValueConversion(typeof(GenreData[]), typeof(string[]))]
    public class GenreDataToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GenreData[] data = (value as GenreData[])!;
            string[] strings = new string[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                strings[i] = data[i].GenreName;
            }
            return strings;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}