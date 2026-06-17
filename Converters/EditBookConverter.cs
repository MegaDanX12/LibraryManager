using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    [ValueConversion(typeof(IList), typeof(bool))]
    public class EditBookConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IList selectedItems = (value as IList)!;
            if (selectedItems is null)
            {
                return false;
            }
            else
            {
                if (((string)parameter) == "Edit")
                {
                    return selectedItems.Count is 1;
                }
                else
                {
                    return selectedItems.Count > 0;
                }
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}