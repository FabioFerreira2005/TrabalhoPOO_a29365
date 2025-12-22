using HelpDeskPro.Utils;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Exceptions;
using HelpDeskPro.Utils.MVVM;
using TrabalhoPOO_HelpDeskPro_a29365.Views;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    internal class RegisterWindowViewModel : ViewModelBase
    {
        // properties
        private string? _username;
        private string? _email;

        public string? Username
        {
            get { return _username; }
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        public string? Email
        {
            get { return _email; }
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }

        public RegisterWindowViewModel()
        {
            // This command shall call the method to register a new user
            RegisterCommand = new RelayCommand(execute => ExecuteRegister(execute),
                                               canExecute => !string.IsNullOrWhiteSpace(Username) 
                                               && !string.IsNullOrWhiteSpace(Email));
        }

        private void ExecuteRegister(object? parameter)
        {
            // This will receive the window to read both passwordBoxes
            var window = parameter as RegisterWindow;
            if (window == null) return;

            // Read the passwords from the boxes, PasswordBoxes don't do direct binding for security reasons
            string pass = window.txtPassword.Password;
            string repeatPass = window.txtRepeatPassword.Password;

            // Validations
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Por favor, preencha todos os campos.");
                return;
            }

            if (pass != repeatPass)
            {
                MessageBox.Show("As passwords não coincidem!", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Clearing the passwords
                window.txtPassword.Clear();
                window.txtRepeatPassword.Clear();
                window.txtPassword.Focus();

                return;
            }

            // Registering in the system
            try
            {
                // Calling the method in the Singleton class Helpdesk
                Helpdesk.Instance.RegisterCustomer(Username, pass, Email);

                MessageBox.Show("Conta criada com sucesso!");
                Logger.Log($"Novo cliente registado: {Username}", "INFO"); // <--- AQUI
                // Closes the window and shows the login screen again
                window.Close();
            }
            // Catch the personalized exception if the user already exists in the data
            catch (UserAlreadyExistsException ex)
            {

                Logger.Log($"Tentativa de registo duplicado para: {Username}", "WARNING");

                MessageBox.Show(ex.Message, "Erro de Registo", MessageBoxButton.OK, MessageBoxImage.Error);

                Username = string.Empty;
                Email = string.Empty;

                window.txtPassword.Clear();
                window.txtRepeatPassword.Clear();
            }
            // If not, catch generic exceptions
            catch (Exception ex)
            {
                Logger.Log($"Erro Inesperado no processo de Registo!", "UNKNOWN ERROR");

                MessageBox.Show("Ocorreu um erro inesperado: " + ex.Message);

                Username = string.Empty;
                Email = string.Empty;

                window.txtPassword.Clear();
                window.txtRepeatPassword.Clear();
            }
        }
    }
}
