using LibraryManager.DbModels;
using LibraryManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    /// <summary>
    /// Comando per aggiungere un libro al database.
    /// </summary>
    public class AddBookToDbCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Viewmodel.
        /// </summary>
        private readonly AddEditBookViewmodel _vm;

        /// <summary>
        /// Indica se il libro già esiste.
        /// </summary>
        private bool _alreadyExists;

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="AddBookToDbCommand"/>.
        /// </summary>
        /// <param name="vm">Viewmodel.</param>
        public AddBookToDbCommand(AddEditBookViewmodel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            using LibraryManagerContext context = new();
            Book book = new()
            {
                Title = _vm.Title,
                Author = _vm.SelectedAuthor!.Author.Id,
                Genre = _vm.SelectedGenre?.Genre.Id,
                Notes = _vm.Notes
            };
            if (_vm.Operation == "Add")
            {
                if (_alreadyExists = context.Books.Any(bookDB => bookDB.Title == book.Title && bookDB.Author == book.Author))
                {
                    MessageBox.Show("Esiste già un libro con i dati specificati", "Libro già esistente", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    context.Books.Add(book);
                }
            }
            else
            {
                book.Id = _vm.Id!.Value;
                context.Books.Update(book);
            }
            if (!_alreadyExists)
            {
                int editCount = context.SaveChanges();
                if (editCount is not 1)
                {
                    if (editCount is 0)
                    {
                        _ = MessageBox.Show("Libro non aggiunto o modificato, nessuna modifica effettuata.", "Salvataggio fallito", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else if (editCount > 1)
                    {

                    }
                }
            }
            context.Dispose();
            if (!_alreadyExists)
            {
                _vm.Window!.Close();
                ((MainViewModel)Application.Current.MainWindow.DataContext).UpdateBooks();
            }
        }
    }
}