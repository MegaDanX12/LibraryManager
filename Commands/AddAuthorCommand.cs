using LibraryManager.Models;
using LibraryManager.ViewModels;
using LibraryManager.Views;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    /// <summary>
    /// Comando per aggiungere un autore.
    /// </summary>
    public class AddAuthorCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly MainViewModel _vm;

        public AddAuthorCommand(MainViewModel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is not AuthorData selectedAuthor)
            {
                _vm.ActiveOperationAuthors = "Add";
            }
            else
            {
                _vm.SelectedAuthor = selectedAuthor;
                _vm.ActiveOperationAuthors = "Edit";
            }
            NewAuthorWindow window = new();
            _ = window.ShowDialog();
        }
    }
}