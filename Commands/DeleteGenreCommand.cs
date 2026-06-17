using LibraryManager.DbModels;
using LibraryManager.Models;
using LibraryManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    /// <summary>
    /// Comando per eliminare un genere.
    /// </summary>
    public class DeleteGenreCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Viewmodel.
        /// </summary>
        private readonly MainViewModel _viewModel;

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="DeleteGenreCommand"/>.
        /// </summary>
        /// <param name="viewModel">Viewmodel.</param>
        public DeleteGenreCommand(MainViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            GenreData genre = (parameter as GenreData)!;
            using LibraryManagerContext context = new();
            context.Genres.Remove(genre.Genre);
            int editCount = context.SaveChanges();
            if (editCount is not 1)
            {
                if (editCount is 0)
                {
                    _ = MessageBox.Show("Genere non eliminato, nessuna modifica effettuata.", "Eliminazione fallita", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (editCount > 1)
                {

                }
            }
            context.Dispose();
            _viewModel.SelectedGenre = null;
            _viewModel.UpdateGenres();
            _viewModel.UpdateBooks();
        }
    }
}