using LibraryManager.DbModels;
using LibraryManager.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Input;

namespace LibraryManager.Commands
{
    /// <summary>
    /// Comando per aggiungere un autore al database.
    /// </summary>
    public class AddAuthorToDbCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly AddEditAuthorViewModel _vm;

        public AddAuthorToDbCommand(AddEditAuthorViewModel vm)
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
            if (context.Authors.Any(a => a.Name == _vm.Name && a.Surname == _vm.Surname))
            {
                _ = MessageBox.Show("Un autore con i dati forniti già esiste.", "Autore già esistente", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Author author = new()
                {
                    Name = _vm.Name,
                    Surname = _vm.Surname
                };
                if (_vm.Operation == "Add")
                {
                    _ = context.Authors.Add(author);
                }
                else
                {
                    author.Id = _vm.Id!.Value;
                    _ = context.Authors.Update(author);
                }
                try
                {
                    int editCount = context.SaveChanges();
                    if (editCount is not 1)
                    {
                        if (editCount is 0)
                        {
                            _ = MessageBox.Show("Autore non aggiunto o modificato, nessuna modifica effettuata.", "Salvataggio fallito", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        else if (editCount > 1)
                        {

                        }
                    }
                }
                catch (DbUpdateConcurrencyException)
                {

                }
                catch (DbUpdateException)
                {
                    _ = MessageBox.Show("Autore non aggiunto o modificato, nessuna modifica effettuata.", "Salvataggio fallito", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                _vm.Window!.Close();
            }
            context.Dispose();
            ((MainViewModel)Application.Current.MainWindow.DataContext).UpdateAuthors();
            ((MainViewModel)Application.Current.MainWindow.DataContext).UpdateBooks();
        }
    }
}