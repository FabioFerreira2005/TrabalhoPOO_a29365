using System.Windows;
using TrabalhoPOO_HelpDeskPro_a29365.ViewModels;

namespace TrabalhoPOO_HelpDeskPro_a29365
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            // With this, we simply link the View (MainWindow.xaml) with its ViewModel (MainWindowViewModel.cs)
            InitializeComponent();
            MainWindowViewModel vm = new MainWindowViewModel();
            DataContext = vm;
        }
    }
}