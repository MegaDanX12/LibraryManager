using System.Windows;

namespace LibraryManager.Views
{
    /// <summary>
    /// Logica di interazione per NewAuthorWindow.xaml
    /// </summary>
    public partial class NewAuthorWindow : Window
    {
        public NewAuthorWindow()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
