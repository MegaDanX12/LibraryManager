using LibraryManager.ViewModels;
using System.Windows;

namespace LibraryManager.Proxies
{
    /// <summary>
    /// Proxy utilizzato per il binding al viewmodel principale per elementi non presenti nell'albero visuale.
    /// </summary>
    public class BindingProxyMain : Freezable
    {
        protected override Freezable CreateInstanceCore()
        {
            return new BindingProxyMain();
        }


        public MainViewModel MainVm
        {
            get
            {
                return (MainViewModel)GetValue(MainVmProperty);
            }
            set
            {
                SetValue(MainVmProperty, value);
            }
        }


        public static readonly DependencyProperty MainVmProperty = 
            DependencyProperty.Register("MainVm", typeof(MainViewModel), typeof(BindingProxyMain), new UIPropertyMetadata(null));
    }
}
