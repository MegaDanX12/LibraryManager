using LibraryManager.DbModels;

namespace LibraryManager.Models
{
    /// <summary>
    /// Dati autore.
    /// </summary>
    public class AuthorData
    {
        /// <summary>
        /// Entità associata.
        /// </summary>
        public Author Author { get; }

        /// <summary>
        /// Nome dell'autore.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Cognome dell'autore.
        /// </summary>
        public string Surname { get; }

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="AuthorData"/>.
        /// </summary>
        /// <param name="author">Istanza di <see cref="DbModels.Author"/> dal DB.</param>
        public AuthorData(Author author)
        {
            Author = author;
            Name = author.Name;
            Surname = author.Surname;
        }
    }
}