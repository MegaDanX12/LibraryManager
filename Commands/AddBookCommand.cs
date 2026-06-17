using LibraryManager.ViewModels;
using LibraryManager.Views;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    /// <summary>
    /// Comando per aggiungere un libro.
    /// </summary>
    public class AddBookCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly MainViewModel _vm;

        public AddBookCommand(MainViewModel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _vm.ActiveOperationBooks = "Add";
            NewBookWindow window = new();
            _ = window.ShowDialog();
        }
    }
}