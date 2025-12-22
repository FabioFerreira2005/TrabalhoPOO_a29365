using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using HelpDeskPro.Utils.MVVM;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    public class OperatorHomeViewModel : ViewModelBase
    {
        // List of all system tickets
        public ObservableCollection<Assistance> AllTickets { get; set; }

        // The ticket the operator selected on the table 
        private Assistance? _selectedTicket;
        public Assistance? SelectedTicket
        {
            get => _selectedTicket;
            set { _selectedTicket = value; OnPropertyChanged(); }
        }

        public ICommand ResolveCommand { get; }

        public OperatorHomeViewModel()
        {
            AllTickets = new ObservableCollection<Assistance>();
            LoadAllTickets();

            ResolveCommand = new RelayCommand(execute => ExecuteResolve(execute), CanResolve);
        }

        private void LoadAllTickets()
        {
            AllTickets.Clear();
            foreach (var customer in Helpdesk.Instance.Customers)
            {
                foreach (var ticket in customer.AssistanceHistory)
                {
                    AllTickets.Add(ticket);
                }
            }
        }

        private bool CanResolve(object? parameter)
        {
            // Can only resolve if a ticket is selected
            return SelectedTicket != null;
        }

        private void ExecuteResolve(object? parameter)
        {
            if (SelectedTicket == null) return;

            // Create the new window's viewmodel, passing the selected ticket
            var vm = new ResolveTicketViewModel(SelectedTicket);

            // Create the window
            var window = new Views.ResolveTicketWindow();

            window.DataContext = vm;

            window.ShowDialog();

            LoadAllTickets();
        }
    }
}