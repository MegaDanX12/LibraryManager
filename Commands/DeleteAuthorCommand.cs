using LibraryManager.DbModels;
using LibraryManager.Models;
using LibraryManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    public class DeleteAuthorCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Viewmodel.
        /// </summary>
        private readonly MainViewModel _viewModel;

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="DeleteAuthorCommand"/>.
        /// </summary>
        /// <param name="viewModel">Viewmodel.</param>
        public DeleteAuthorCommand(MainViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            AuthorData author = (parameter as AuthorData)!;
            using LibraryManagerContext context = new();
            if (context.Books.FirstOrDefault(book => book.AuthorNavigation == author.Author) is not null)
            {
                MessageBox.Show("Impossibile eliminare l'autore, rimuovere prima tutti i suoi libri.", "Autore in uso", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                context.Authors.Remove(author.Author);
                int editCount = context.SaveChanges();
                if (editCount is not 1)
                {
                    if (editCount is 0)
                    {
                        _ = MessageBox.Show("Autore non eliminato, nessuna modifica effettuata.", "Eliminazione fallita", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else if (editCount > 1)
                    {

                    }
                }
            }
            context.Dispose();
            _viewModel.SelectedAuthor = null;
            _viewModel.UpdateAuthors();
        }
    }
}