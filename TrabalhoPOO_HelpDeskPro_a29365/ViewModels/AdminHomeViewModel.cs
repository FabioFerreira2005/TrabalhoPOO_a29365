using HelpDeskPro.Utils;
using HelpDeskPro.Utils.MVVM;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Enums;
using TrabalhoPOO_HelpDeskPro_a29365.Views;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    public class AdminHomeViewModel : ViewModelBase
    {
        // Operator list to show on the table
        public ObservableCollection<Operator> StaffList { get; set; }

        // Fields to fill when making a new operator
        private string _newName;
        private string _newUser;
        private string _newPass;
        private string _newSpecialty;

        // For the admin ticket management
        public ObservableCollection<Assistance> AllTickets { get; set; }

        private Assistance? _selectedTicket;
        public Assistance? SelectedTicket
        {
            get => _selectedTicket;
            set { _selectedTicket = value; OnPropertyChanged(); }
        }

        public int TotalTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int PendingTickets { get; set; }
        public string AverageRating { get; set; }

        public string NewName { get => _newName; set { _newName = value; OnPropertyChanged(); } }
        public string NewUser { get => _newUser; set { _newUser = value; OnPropertyChanged(); } }
        public string NewPass { get => _newPass; set { _newPass = value; OnPropertyChanged(); } }
        public string NewSpecialty 
        { 
            get => _newSpecialty; 
            set 
            { 
                _newSpecialty = value; 
                OnPropertyChanged(); 
            } 
        }

        public ICommand CreateOperatorCommand { get; }
        public ICommand DeleteOperatorCommand { get; }
        public ICommand ResolveTicketCommand { get; }

        public AdminHomeViewModel()
        {
            // Load the current view
            StaffList = new ObservableCollection<Operator>(Helpdesk.Instance.Operators);

            // Load the current tickets
            AllTickets = new ObservableCollection<Assistance>();
            LoadAllTickets();

            CreateOperatorCommand = new RelayCommand(execute => ExecuteCreateOperator(execute));
            DeleteOperatorCommand = new RelayCommand(execute => ExecuteDeleteOperator(execute));
            ResolveTicketCommand = new RelayCommand(execute => ExecuteResolveTicket(execute), CanResolveTicket);

            CalculateStats();
        }

        private void LoadAllTickets()
        {
            AllTickets.Clear();
            // This will get the tickets from all clients
            foreach (var customer in Helpdesk.Instance.Customers)
            {
                foreach (var ticket in customer.AssistanceHistory)
                {
                    AllTickets.Add(ticket);
                }
            }
        }
        private bool CanResolveTicket(object? parameter)
        {
            return SelectedTicket != null;
        }
        private void ExecuteResolveTicket(object? parameter)
        {
            if (SelectedTicket == null) 
                return;

            // This will open the resolution window, reutilizing the existing Views and ViewModels
            var vm = new ResolveTicketViewModel(SelectedTicket);
            var window = new ResolveTicketWindow();
            window.DataContext = vm;

            window.ShowDialog();

            // Update the list after closing tickets
            LoadAllTickets();
            CalculateStats();
        }
        private void ExecuteCreateOperator(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(NewName) || string.IsNullOrWhiteSpace(NewUser) ||
                string.IsNullOrWhiteSpace(NewPass))
            {
                MessageBox.Show("Preencha pelo menos Nome, Username e Password.");
                return;
            }
            try
            {
                Helpdesk.Instance.RegisterOperator(NewName, NewUser, NewPass, NewSpecialty);

                // Create the log when a new operator is created
                Logger.Log($"Admin criou novo operador: {NewUser}", "ADMIN");
                MessageBox.Show("Operador contratado com sucesso!");

                // Visually update the list, -1 to ignore the total 
                StaffList.Add(Helpdesk.Instance.Operators[Helpdesk.Instance.Operators.Count - 1]);

                // Clean the form
                NewName = ""; NewUser = ""; NewPass = ""; NewSpecialty = "";
            }
            catch (Exception ex)
            {
                Logger.Log($"Erro desconhecido: {ex.Message}", "ERROR");
                MessageBox.Show(ex.Message);
            }
        }
        private void ExecuteDeleteOperator(object? parameter)
        {
            // Select the operator
            var opToDelete = parameter as Operator;

            if (opToDelete == null) return;

            // Make sure the admin can't delete himself, that would be bad
            var me = Helpdesk.Instance.CurrentUser;
            if (me != null && me.Id == opToDelete.Id)
            {
                MessageBox.Show("Não podes apagar a tua própria conta enquanto estás logado.");
                return;
            }

            // Confirmation screen  
            var result = MessageBox.Show($"Tens a certeza que queres despedir {opToDelete.Username}?",
                                         "Confirmar Eliminação",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // Delete from the system
                Helpdesk.Instance.RemoveOperator(opToDelete);

                StaffList.Remove(opToDelete);

                Logger.Log($"Operador {opToDelete.Username} eliminado pelo Admin.", "ADMIN");
            }
        }
        private void CalculateStats()
        {
            // Get every ticket in one list
            var allTickets = Helpdesk.Instance.Customers
                            .SelectMany(c => c.AssistanceHistory)
                            .ToList();

            // Count the tickets:
            TotalTickets = allTickets.Count;

            ResolvedTickets = allTickets.Count(t => t.Status == Status.Resolved);

            PendingTickets = allTickets.Count(t => t.Status == Status.Pending || t.Status == Status.InProgress);

            // Average of all the tickets
            var ratedTickets = allTickets.Where(t => t.Evaluation != null).ToList();

            // So it doesn't divide by zero
            if (ratedTickets.Count() > 0)
            {
                double avg = ratedTickets.Average(t => (int)t.Evaluation);
                // rounds only to 1 decimal, like Math.Round()
                AverageRating = $"{avg:F1} / 5.0"; 
            }
            else
            {
                // else its not available
                AverageRating = "N/A";
            }
        }
    }
}