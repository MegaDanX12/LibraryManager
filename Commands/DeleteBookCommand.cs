using LibraryManager.DbModels;
using LibraryManager.Models;
using LibraryManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    public class DeleteBookCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
            }
            remove
            {
                CommandManager.RequerySuggested -= value;
            }
        }

        /// <summary>
        /// Viewmodel.
        /// </summary>
        private readonly MainViewModel _viewModel;

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="DeleteBookCommand"/>.
        /// </summary>
        /// <param name="viewModel">Viewmodel.</param>
        public DeleteBookCommand(MainViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public bool CanExecute(object? parameter)
        {
            return _viewModel.SelectedBooks.Count > 0;
        }

        public void Execute(object? parameter)
        {
            using LibraryManagerContext context = new();
            foreach (BookData bookData in _viewModel.SelectedBooks)
            {
                context.Books.Remove(bookData.Book);
            }
            int editCount = context.SaveChanges();
            if (editCount is not 1)
            {
                if (editCount is 0)
                {
                    _ = MessageBox.Show("Libro non eliminato, nessuna modifica effettuata.", "Eliminazione fallita", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (editCount > 1)
                {

                }
            }
            context.Dispose();
            _viewModel.SelectedBook = null;
            _viewModel.UpdateBooks();
        }
    }
}