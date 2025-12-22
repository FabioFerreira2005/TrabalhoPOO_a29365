using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using HelpDeskPro.Utils.MVVM;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    class ClientHomeViewModel : ViewModelBase
    {
        // Here we'll use an ObservableCollection for the DataGrid
        public ObservableCollection<Assistance> MyAssistances { get; set; }

        public ICommand OpenNewTicketCommand { get; }
        public ICommand RateTicketCommand { get; }

        public ClientHomeViewModel()
        {
            OpenNewTicketCommand = new RelayCommand(execute => ExecuteOpenNewTicket(execute));
            RateTicketCommand = new RelayCommand(execute => ExecuteRateTicket(execute));

            // Get the logged user
            var currentUser = Helpdesk.Instance.CurrentUser as Customer;

            if (currentUser != null)
            {
                // Load the client's history of assistances
                MyAssistances = new ObservableCollection<Assistance>(currentUser.AssistanceHistory);
            }
            else
            {
                MyAssistances = new ObservableCollection<Assistance>();
            }
        }

        private void ExecuteOpenNewTicket(object? obj)
        {
            // Open window as modal
            var window = new Views.NewTicketWindow();
            bool? result = window.ShowDialog();

            // Refreshing the list
            var currentUser = Helpdesk.Instance.CurrentUser as Customer;
            if (currentUser != null)
            {
                // Clean and re-add the list
                MyAssistances.Clear();
                foreach (var a in currentUser.AssistanceHistory)
                {
                    MyAssistances.Add(a);
                }
            }
        }
        private void ExecuteRateTicket(object parameter)
        {
            var ticket = parameter as Assistance;
            if (ticket == null) return;

            // Can only evaluate if its closed
            if (ticket.Status != Models.Enums.Status.Resolved)
            {
                MessageBox.Show("Apenas pode avaliar pedidos que já foram concluídos (Closed).");
                return;
            }

            // Has it been evaluated?
            if (ticket.Evaluation != null)
            {
                MessageBox.Show($"Já avaliaste este pedido como: {ticket.Evaluation}");
                return;
            }

            // Open the window
            var vm = new RateTicketViewModel(ticket);
            var window = new Views.RateTicketWindow();
            window.DataContext = vm;
            window.ShowDialog();

        }
    }
}