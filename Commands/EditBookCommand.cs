using LibraryManager.ViewModels;
using LibraryManager.Views;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    public class EditBookCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
            }
            remove
            {
                CommandManager.RequerySuggested -= value;
            }
        }

        /// <summary>
        /// Viewmodel.
        /// </summary>
        private readonly MainViewModel _viewModel;

        /// <summary>
        /// Inizializza una nuova istanza della classe <see cref="DeleteBookCommand"/>.
        /// </summary>
        /// <param name="viewModel">Viewmodel.</param>
        public EditBookCommand(MainViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public bool CanExecute(object? parameter)
        {
            return _viewModel.SelectedBooks.Count is 1;
        }

        public void Execute(object? parameter)
        {
            _viewModel.ActiveOperationBooks = "Edit";
            NewBookWindow window = new();
            _ = window.ShowDialog();
        }
    }
}