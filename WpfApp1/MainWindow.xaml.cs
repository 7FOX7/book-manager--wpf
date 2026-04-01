using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.ViewModels;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // make sure to register MainViewModel in startup method to make sure it's accessible
        public MainWindow(MainViewModel vm)
        {
            InitializeComponent();
            // bind a context
            DataContext = vm;       // will provide access to the CurrentViewModel
        }
    }
}