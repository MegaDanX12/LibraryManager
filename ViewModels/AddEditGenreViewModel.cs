using LibraryManager.Commands;
using LibraryManager.Models;
using LibraryManager.Views;
using System.ComponentModel;
using System.Windows;

namespace LibraryManager.ViewModels
{
    public class AddEditGenreViewModel
    {
        /// <summary>
        /// Nome genere.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// ID autore.
        /// </summary>
        public int? Id { get; }

        /// <summary>
        /// Operazione in corso.
        /// </summary>
        public string Operation { get; } = "Add";

        /// <summary>
        /// Comando per aggiungere un autore al DB.
        /// </summary>
        public AddGenreToDbCommand AddGenreToDbCommand { get; }

        /// <summary>
        /// Finestra associata.
        /// </summary>
        public NewGenreWindow? Window { get; }

        private readonly DependencyObject dep = new();

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="AddEditGenreViewModel"/>.
        /// </summary>
        public AddEditGenreViewModel()
        {
            AddGenreToDbCommand = new(this);
            Window = Application.Current.Windows.OfType<NewGenreWindow>().FirstOrDefault();
            MainViewModel mainVM = (MainViewModel)Application.Current.MainWindow.DataContext;
            GenreData? genre = !DesignerProperties.GetIsInDesignMode(dep) ? mainVM.SelectedGenre : null;
            if (mainVM.ActiveOperationAuthors is "Edit" && genre is not null)
            {
                Name = genre.GenreName;
                Id = genre.Genre.Id;
                Operation = "Edit";
            }
        }
    }
}