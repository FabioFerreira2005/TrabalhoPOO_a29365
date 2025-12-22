using System.Windows;
using TrabalhoPOO_HelpDeskPro_a29365.ViewModels;

namespace TrabalhoPOO_HelpDeskPro_a29365.Views
{
    /// <summary>
    /// Interaction logic for NewTicketWindow.xaml
    /// </summary>
    public partial class NewTicketWindow : Window
    {
        public NewTicketWindow()
        {
            InitializeComponent();
            NewTicketViewModel vm = new NewTicketViewModel();
            DataContext = vm;
        }
    }
}
