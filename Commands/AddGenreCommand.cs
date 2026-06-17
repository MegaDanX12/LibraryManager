using LibraryManager.Models;
using LibraryManager.ViewModels;
using LibraryManager.Views;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    /// <summary>
    /// Comando per aggiungere un genere.
    /// </summary>
    public class AddGenreCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly MainViewModel _vm;

        public AddGenreCommand(MainViewModel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is not GenreData selectedGenre)
            {
                _vm.ActiveOperationGenres = "Add";
            }
            else
            {
                _vm.SelectedGenre = selectedGenre;
                _vm.ActiveOperationGenres = "Edit";
            }
            NewGenreWindow window = new();
            _ = window.ShowDialog();
        }
    }
}