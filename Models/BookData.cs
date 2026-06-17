using LibraryManager.DbModels;
namespace LibraryManager.Models
{
    /// <summary>
    /// Dati su un libro.
    /// </summary>
    public class BookData
    {
        /// <summary>
        /// Entità associata.
        /// </summary>
        public Book Book { get; }

        /// <summary>
        /// Titolo del libro.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Autore del libro.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Genere del libro.
        /// </summary>
        public string? Genre { get; set; }

        /// <summary>
        /// Note.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Inizializza una nuova istanza di <see cref="BookData"/>.
        /// </summary>
        /// <param name="book">Entità del DB associata.</param>
        /// <param name="author">Autore.</param>
        /// <param name="genre">Genere.</param>
        public BookData(Book book, string author, string? genre)
        {
            Book = book;
            Title = book.Title;
            Author = author;
            Genre = genre;
            Notes = book.Notes;
        }
    }
}