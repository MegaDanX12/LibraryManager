using LibraryManager.Models;
using LibraryManager.ViewModels;
using LibraryManager.Views;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LibraryManager.Converters
{
    /// <summary>
    /// Convertitore per i dati del genere.
    /// </summary>
    [ValueConversion(typeof(GenreData), typeof(int))]
    [ValueConversion(typeof(string), typeof(GenreData))]
    public class GenreDataConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GenreData? selectedGenre = value as GenreData;
            if (selectedGenre is not null)
            {
                AddEditBookViewmodel vm = (Application.Current.Windows.OfType<NewBookWindow>().FirstOrDefault()!.DataContext as AddEditBookViewmodel)!;
                return Array.FindIndex(vm.Genres, genre => genre.Genre.Id == selectedGenre.Genre.Id);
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
            return vm.Genres[index];
        }
    }
}