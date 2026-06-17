using LibraryManager.Commands;
using LibraryManager.DbModels;
using LibraryManager.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace LibraryManager.ViewModels
{
    /// <summary>
    /// Viewmodel principale.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Libri.
        /// </summary>
        private ObservableCollection<BookData> _books;

        /// <summary>
        /// Autori.
        /// </summary>
        private ObservableCollection<AuthorData> _authors;

        /// <summary>
        /// Generi.
        /// </summary>
        private ObservableCollection<GenreData> _genres;

        /// <summary>
        /// Libri.
        /// </summary>
        public ObservableCollection<BookData> Books
        {
            get => _books;
            private set
            {
                _books = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Books)));
            }
        }

        /// <summary>
        /// Autori.
        /// </summary>
        public ObservableCollection<AuthorData> Authors
        {
            get => _authors;
            private set
            {
                _authors = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Authors)));
            }
        }

        /// <summary>
        /// Generi.
        /// </summary>
        public ObservableCollection<GenreData> Genres
        {
            get => _genres;
            private set
            {
                _genres = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Genres)));
            }
        }

        /// <summary>
        /// Libro selezionato.
        /// </summary>
        public BookData? SelectedBook { get; set; }

        /// <summary>
        /// Libri selezionati.
        /// </summary>
        public List<BookData> SelectedBooks { get; }

        /// <summary>
        /// Autore selezionato.
        /// </summary>
        public AuthorData? SelectedAuthor { get; set; }

        /// <summary>
        /// Genere selezionato.
        /// </summary>
        public GenreData? SelectedGenre { get; set; }

        /// <summary>
        /// Operazione in corso sui libri.
        /// </summary>
        public string? ActiveOperationBooks { get; set; }

        /// <summary>
        /// Operazione in corso sugli autori.
        /// </summary>
        public string? ActiveOperationAuthors { get; set; }

        /// <summary>
        /// Operazione in corso sui generi.
        /// </summary>
        public string? ActiveOperationGenres { get; set; }

        /// <summary>
        /// Comando per aggiungere un libro.
        /// </summary>
        public AddBookCommand AddBookCommand { get; }

        /// <summary>
        /// Comando per modificare un libro.
        /// </summary>
        public EditBookCommand EditBookCommand { get; }

        /// <summary>
        /// Comando per eliminare uno o più libri.
        /// </summary>
        public DeleteBookCommand DeleteBookCommand { get; }

        /// <summary>
        /// Comando per aggiungere un autore.
        /// </summary>
        public AddAuthorCommand AddAuthorCommand { get; }

        /// <summary>
        /// Comando per eliminare un autore.
        /// </summary>
        public DeleteAuthorCommand DeleteAuthorCommand { get; }

        /// <summary>
        /// Comando per aggiungere un genere.
        /// </summary>
        public AddGenreCommand AddGenreCommand { get; }

        /// <summary>
        /// Comando per eliminare un genere.
        /// </summary>
        public DeleteGenreCommand DeleteGenreCommand { get; }

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="MainViewModel"/>.
        /// </summary>
        public MainViewModel()
        {
            SelectedBooks = [];
            AddBookCommand = new(this);
            EditBookCommand = new(this);
            DeleteBookCommand = new(this);
            AddAuthorCommand = new(this);
            DeleteAuthorCommand = new(this);
            AddGenreCommand = new(this);
            DeleteGenreCommand = new(this);
            using LibraryManagerContext context = new();
            List<Book> books = [.. context.Books];
            List<BookData> bookData = [];
            foreach (Book book in books)
            {
                string author = book.AuthorNavigation.Name + " " + book.AuthorNavigation.Surname;
                string? genre = book.GenreNavigation?.Name;
                bookData.Add(new BookData(book, author, genre));
            }
            _books = [.. bookData];
            List<Author> authors = [.. context.Authors];
            List<AuthorData> authorData = [];
            foreach (Author author in authors)
            {
                authorData.Add(new AuthorData(author));
            }
            _authors = [.. authorData];
            List<Genre> genres = [.. context.Genres];
            List<GenreData> genreData = [];
            foreach (Genre genre in genres)
            {
                genreData.Add(new GenreData(genre));
            }
            _genres = [.. genreData];
            context.Dispose();
        }

        /// <summary>
        /// Aggiorna i libri.
        /// </summary>
        public void UpdateBooks()
        {
            using LibraryManagerContext context = new();
            List<Book> books = [.. context.Books];
            List<BookData> bookData = [];
            foreach (Book book in books)
            {
                string author = book.AuthorNavigation.Name + " " + book.AuthorNavigation.Surname;
                string? genre = book.GenreNavigation?.Name;
                bookData.Add(new BookData(book, author, genre));
            }
            Books = [.. bookData];
        }

        /// <summary>
        /// Aggiorna gli autori.
        /// </summary>
        public void UpdateAuthors()
        {
            using LibraryManagerContext context = new();
            List<Author> authors = [.. context.Authors];
            List<AuthorData> authorData = [];
            foreach (Author author in authors)
            {
                authorData.Add(new AuthorData(author));
            }
            Authors = [.. authorData];
        }

        /// <summary>
        /// Aggiorna i generi.
        /// </summary>
        public void UpdateGenres()
        {
            using LibraryManagerContext context = new();
            List<Genre> genres = [.. context.Genres];
            List<GenreData> genreData = [];
            foreach (Genre genre in genres)
            {
                genreData.Add(new GenreData(genre));
            }
            Genres = [.. genreData];
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}