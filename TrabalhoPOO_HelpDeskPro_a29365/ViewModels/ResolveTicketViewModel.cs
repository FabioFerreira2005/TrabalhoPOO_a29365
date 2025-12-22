using HelpDeskPro.Utils;
using HelpDeskPro.Utils.MVVM;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Enums;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    public class ResolveTicketViewModel : ViewModelBase
    {
        private readonly Assistance _ticket; // This is the ticket we're editing
        private string? _solutionText;

        public string TicketDescription => _ticket.Description; 
        public string ProductName => _ticket.ProductName;

        // The text the operator writes
        public string? SolutionText
        {
            get => _solutionText;
            set 
            { 
                _solutionText = value; 
                OnPropertyChanged(); 
            }
        }

        public ICommand CloseTicketCommand { get; }
        public ICommand TakeTicketCommand { get; }

        // The constructor will get the ticket selected on the last screen
        public ResolveTicketViewModel(Assistance ticket)
        {
            _ticket = ticket;
            _solutionText = ticket.Solution; // It'll load the solution if it exists

            CloseTicketCommand = new RelayCommand(ExecuteCloseTicket);
            TakeTicketCommand = new RelayCommand(ExecuteTakeTicket);
        }

        private void ExecuteTakeTicket(object? parameter)
        {
            // Give the ticket to the operator
            var currentOp = Helpdesk.Instance.CurrentUser as Operator;

            if (currentOp != null)
            {
                _ticket.OperatorId = currentOp.Id;
                _ticket.Status = Status.InProgress;
                Helpdesk.Instance.SaveData();
                MessageBox.Show("Este ticket foi-te atribuido! Estado: Em Progresso.");

                if (parameter is Window w) w.Close();
            }
        }

        private void ExecuteCloseTicket(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(SolutionText))
            {
                MessageBox.Show("Escreve uma solução antes de fechar o ticket.");
                return;
            }

            // this will update the ticket data
            _ticket.Solution = SolutionText;
            _ticket.Status = Status.Resolved; // Marked as Resolved

            // Guarantee its registered who closed the ticket.
            if (_ticket.OperatorId == Guid.Empty || _ticket.OperatorId == null)
            {
                var currentOp = Helpdesk.Instance.CurrentUser as Operator;
                if (currentOp != null) _ticket.OperatorId = currentOp.Id;
            }

            // Save the data
            try
            {
                Helpdesk.Instance.SaveData();
                Logger.Log($"Ticket {_ticket.Id} resolvido por {_ticket.OperatorId}", "INFO");
                MessageBox.Show("Ticket resolvido e fechado!");

                if (parameter is Window w) w.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gravar: " + ex.Message);
            }
        }
    }
}