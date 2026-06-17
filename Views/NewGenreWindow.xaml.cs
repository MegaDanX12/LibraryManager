using System.Windows;

namespace LibraryManager.Views
{
    /// <summary>
    /// Logica di interazione per NewGenreWindow.xaml
    /// </summary>
    public partial class NewGenreWindow : Window
    {
        public NewGenreWindow()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}