using LibraryManager.Models;
using LibraryManager.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace LibraryManager;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ((MainViewModel)DataContext).SelectedBook = null;
    }

    private void MenuItem_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BooksDatagrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        MainViewModel vm = (MainViewModel)DataContext;
        vm.SelectedBooks.Clear();
        foreach (BookData book in BooksDatagrid.SelectedItems)
        {
            vm.SelectedBooks.Add(book);
        }
    }

    private void BooksDatagrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        MainViewModel viewModel = (MainViewModel)DataContext;
        if (ItemsControl.ContainerFromElement(BooksDatagrid, e.OriginalSource as DependencyObject) is DataGridRow)
        {
            viewModel.EditBookCommand.Execute(null);
        }
        else
        {
            BooksDatagrid.UnselectAllCells();
            viewModel.AddBookCommand.Execute(null);
        }
    }

    private void BooksDatagrid_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(BooksDatagrid, e.OriginalSource as DependencyObject) is not DataGridRow)
        {
            BooksDatagrid.UnselectAllCells();
        }
    }
}