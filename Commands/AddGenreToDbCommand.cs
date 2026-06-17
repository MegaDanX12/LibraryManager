using LibraryManager.DbModels;
using LibraryManager.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    public class AddGenreToDbCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly AddEditGenreViewModel _vm;

        public AddGenreToDbCommand(AddEditGenreViewModel vm)
        {
            _vm = vm;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            using LibraryManagerContext context = new();
            if (context.Genres.Any(g => g.Name == _vm.Name))
            {
                _ = MessageBox.Show("Un genere con i dati forniti già esiste.", "Genere già esistente", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Genre genre = new()
                {
                    Name = _vm.Name
                };
                if (_vm.Operation == "Add")
                {
                    context.Genres.Add(genre);
                }
                else
                {
                    genre.Id = _vm.Id!.Value;
                    context.Genres.Update(genre);
                }
                int editCount = context.SaveChanges();
                if (editCount is not 1)
                {
                    if (editCount is 0)
                    {
                        _ = MessageBox.Show("Genere non aggiunto o modificato, nessuna modifica effettuata.", "Salvataggio fallito", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else if (editCount > 1)
                    {

                    }
                }
                context.Dispose();
                _vm.Window!.Close();
            }
            ((MainViewModel)Application.Current.MainWindow.DataContext).UpdateGenres();
        }
    }
}