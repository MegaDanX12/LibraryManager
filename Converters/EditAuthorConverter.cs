using LibraryManager.ViewModels;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    [ValueConversion(typeof(int), typeof(bool))]
    public class EditAuthorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            MainViewModel vm = (Application.Current.MainWindow.DataContext as MainViewModel)!;
            return vm.Authors.Count > 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}