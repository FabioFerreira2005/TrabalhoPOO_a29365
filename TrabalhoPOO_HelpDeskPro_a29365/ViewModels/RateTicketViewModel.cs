using HelpDeskPro.Utils;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Enums;
using HelpDeskPro.Utils.MVVM;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    public class RateTicketViewModel : ViewModelBase
    {
        private readonly Assistance _ticket;

        // List to select from the combo box with the enum options:
        public IEnumerable<EvaluationRating> RatingOptions =>
            Enum.GetValues(typeof(EvaluationRating)).Cast<EvaluationRating>();

        private EvaluationRating _selectedRating;
        public EvaluationRating SelectedRating
        {
            get => _selectedRating;
            set { _selectedRating = value; OnPropertyChanged(); }
        }

        public ICommand ConfirmRateCommand { get; }

        public RateTicketViewModel(Assistance ticket)
        {
            // define a default value
            _ticket = ticket;
            SelectedRating = EvaluationRating.Average;

            ConfirmRateCommand = new RelayCommand(execute => ExecuteConfirm(execute));
        }

        private void ExecuteConfirm(object? parameter)
        {
            try
            {
                // Save the ticket's evaluation
                _ticket.Evaluation = SelectedRating;

                Helpdesk.Instance.SaveData();

                Logger.Log($"Ticket {_ticket.Id} avaliado com {SelectedRating}", "INFO");
                MessageBox.Show("Obrigado pela sua avaliação!");

                // Close the window
                if (parameter is Window w) w.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gravar: " + ex.Message);
            }
        }
    }
}