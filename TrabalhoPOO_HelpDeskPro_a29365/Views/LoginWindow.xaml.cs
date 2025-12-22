using System.Windows;
using TrabalhoPOO_HelpDeskPro_a29365.ViewModels;

namespace TrabalhoPOO_HelpDeskPro_a29365.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            // With this, we simply link the View (LoginWindow.xaml) with its ViewModel (LoginWindowViewModel.cs)
            InitializeComponent();
            LoginWindowViewModel vm = new LoginWindowViewModel();
            DataContext = vm;
        }
    }
}
