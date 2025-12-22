using HelpDeskPro.Utils;
using HelpDeskPro.Utils.MVVM;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Enums;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    public class NewTicketViewModel : ViewModelBase
    {
        private string _productName;
        private string _description;

        public string ProductName
        {
            get => _productName;
            set 
            { 
                _productName = value; 
                OnPropertyChanged(); 
            }
        }

        public string Description
        {
            get => _description;
            set 
            {
                _description = value; 
                OnPropertyChanged(); 
            }
        }

        public ICommand CreateCommand { get; }

        public NewTicketViewModel()
        {
            CreateCommand = new RelayCommand(execute => ExecuteCreate(execute));
        }

        private void ExecuteCreate(object? parameter)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(ProductName) || string.IsNullOrWhiteSpace(Description))
            {
                MessageBox.Show("Por favor preencha o produto com a descrição do problema.");
                return;
            }

            var currentUser = Helpdesk.Instance.CurrentUser as Customer;
            if (currentUser == null) return; // For security reasons

            // Creating the ticket
            var newTicket = new Assistance
            {
                // Id is automatic because of entity
                CustomerId = currentUser.Id, 
                ProductName = ProductName,
                Description = Description,
                RequestDate = DateTime.Now,
                Status = Status.Pending // Starts as pending
            };

            //  Add to the client's history
            currentUser.AssistanceHistory.Add(newTicket);

            // Save on the data file
            try
            {
                Helpdesk.Instance.SaveData();

                Logger.Log($"Nova assistência criada pelo user {currentUser.Username}: {ProductName}", "INFO");
                MessageBox.Show("Pedido de assistência criado com sucesso!");

                // 5. Fechar a janela
                if (parameter is Window window)
                {
                    window.Close();
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Erro ao criar assistência: {ex.Message}", "ERROR");
                MessageBox.Show("Erro ao gravar dados.");
            }
        }
    }
}