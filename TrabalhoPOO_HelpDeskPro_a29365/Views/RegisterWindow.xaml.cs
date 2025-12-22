using System.Windows;
using TrabalhoPOO_HelpDeskPro_a29365.ViewModels;

namespace TrabalhoPOO_HelpDeskPro_a29365.Views
{
    /// <summary>
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            // With this, we simply link the View (RegisterWindow.xaml) with its ViewModel (RegisterWindowViewModel.cs)
            InitializeComponent();
            RegisterWindowViewModel vm = new RegisterWindowViewModel();
            DataContext = vm;
        }
    }
}
