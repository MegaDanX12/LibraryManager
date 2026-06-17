using LibraryManager.Commands;
using LibraryManager.DbModels;
using LibraryManager.Models;
using LibraryManager.Views;
using System.ComponentModel;
using System.Windows;

namespace LibraryManager.ViewModels
{
    /// <summary>
    /// Viewmodel per la finestra di aggiunta/modifica di un libro.
    /// </summary>
    public class AddEditBookViewmodel
    {
        /// <summary>
        /// Autori.
        /// </summary>
        public AuthorData[] Authors { get; }

        /// <summary>
        /// Autore selezionato.
        /// </summary>
        public AuthorData? SelectedAuthor { get; set; }

        /// <summary>
        /// Generi.
        /// </summary>
        public GenreData[] Genres { get; }

        /// <summary>
        /// Genere selezionato.
        /// </summary>
        public GenreData? SelectedGenre { get; set; }

        /// <summary>
        /// Titolo del libro.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Note.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// ID del libro.
        /// </summary>
        public int? Id { get; }

        /// <summary>
        /// Finestra associata.
        /// </summary>
        public NewBookWindow? Window { get; }

        /// <summary>
        /// Operazione da eseguire.
        /// </summary>
        public string Operation { get; } = "Add";

        /// <summary>
        /// Comando per aggiungere un libro al DB.
        /// </summary>
        public AddBookToDbCommand AddBookToDbCommand { get; }

        private readonly DependencyObject dep = new();

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="AddEditBookViewmodel"/>.
        /// </summary>
        public AddEditBookViewmodel()
        {
            AddBookToDbCommand = new(this);
            Window = Application.Current.Windows.OfType<NewBookWindow>().FirstOrDefault();
            MainViewModel mainVM = (MainViewModel)Application.Current.MainWindow.DataContext;
            BookData? book = !DesignerProperties.GetIsInDesignMode(dep) ? mainVM.SelectedBook! : null;
            using LibraryManagerContext context = new();
            Author[] authors = [.. context.Authors.AsEnumerable().OrderBy(author => author.Id)];
            Authors = new AuthorData[authors.Length];
            for (var i = 0; i < authors.Length; i++)
            {
                Authors[i] = new(authors[i]);
            }
            Genre[] genres = [.. context.Genres.AsEnumerable().OrderBy(genre => genre.Id)];
            Genres = new GenreData[genres.Length];
            for (var i = 0; i < genres.Length; i++)
            {
                Genres[i] = new(genres[i]);
            }
            if (mainVM.ActiveOperationBooks is "Edit" && book is not null)
            {
                Id = book.Book.Id;
                Title = book.Title;
                SelectedAuthor = Authors.FirstOrDefault((author) => author.Author.Id == book.Book.Author);
                SelectedGenre = Genres.FirstOrDefault((genre) => genre.Genre.Id == book.Book.Genre);
                Notes = book.Book.Notes;
                Operation = "Edit";
            }
        }
    }
}