using LibraryManager.DbModels;

namespace LibraryManager.Models
{
    public class GenreData
    {
        /// <summary>
        /// Entità associata.
        /// </summary>
        public Genre Genre { get; }

        /// <summary>
        /// Nome del genere.
        /// </summary>
        public string GenreName { get; set; }

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="GenreData"/>.
        /// </summary>
        /// <param name="genre">Istanza di <see cref="DbModels.Genre"/> associata.</param>
        public GenreData(Genre genre)
        {
            Genre = genre;
            GenreName = genre.Name;
        }
    }
}