using LibraryManager.Commands;
using LibraryManager.Models;
using LibraryManager.Views;
using System.ComponentModel;
using System.Windows;

namespace LibraryManager.ViewModels
{
    /// <summary>
    /// Viewmodel per la finestra di aggiunta/modifica di un autore.
    /// </summary>
    public class AddEditAuthorViewModel
    {
        /// <summary>
        /// Nome.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Cognome.
        /// </summary>
        public string? Surname { get; set; }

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
        public AddAuthorToDbCommand AddAuthorToDbCommand { get; }

        /// <summary>
        /// Finestra associata.
        /// </summary>
        public NewAuthorWindow? Window { get; }

        private readonly DependencyObject dep = new();

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="AddEditAuthorViewModel"/>.
        /// </summary>
        public AddEditAuthorViewModel()
        {
            AddAuthorToDbCommand = new(this);
            Window = Application.Current.Windows.OfType<NewAuthorWindow>().FirstOrDefault();
            MainViewModel mainVM = (MainViewModel)Application.Current.MainWindow.DataContext;
            AuthorData? author = !DesignerProperties.GetIsInDesignMode(dep) ? mainVM.SelectedAuthor : null;
            if (mainVM.ActiveOperationAuthors is "Edit" && author is not null)
            {
                Name = author.Name;
                Surname = author.Surname;
                Id = author.Author.Id;
                Operation = "Edit";
            }
        }
    }
}