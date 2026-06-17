using LibraryManager.Models;
using LibraryManager.ViewModels;
using LibraryManager.Views;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    /// <summary>
    /// Convertitore per i dati dell'autore.
    /// </summary>
    [ValueConversion(typeof(AuthorData), typeof(int))]
    [ValueConversion(typeof(string), typeof(AuthorData))]
    public class AuthorDataConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            AuthorData? selectedAuthor = value as AuthorData;
            if (selectedAuthor is not null)
            {
                AddEditBookViewmodel vm = (Application.Current.Windows.OfType<NewBookWindow>().FirstOrDefault()!.DataContext as AddEditBookViewmodel)!;
                return Array.FindIndex(vm.Authors, author => author.Author.Id == selectedAuthor.Author.Id);
            }
            else
            {
                return -1;
            }
        }

        public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int index = (int)value;
            AddEditBookViewmodel vm = (Application.Current.Windows.OfType<NewBookWindow>().FirstOrDefault()!.DataContext as AddEditBookViewmodel)!;
            return vm.Authors[index];
        }
    }
}