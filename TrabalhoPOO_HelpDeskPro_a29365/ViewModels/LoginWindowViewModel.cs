using HelpDeskPro.Utils;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Exceptions;
using HelpDeskPro.Utils.MVVM;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    class LoginWindowViewModel : ViewModelBase
    {
        // properties

        private string? _username;
        public string? Username
        {
            get { return _username; }
            set 
            { 
                _username = value; 
                OnPropertyChanged(); 
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        // Instancing the commands so they can be used when compiling:
        public LoginWindowViewModel()
        {
            LoginCommand = new RelayCommand(execute => ExecuteLogin(execute),
                canExecute => !string.IsNullOrWhiteSpace(Username));

            RegisterCommand = new RelayCommand(execute => ExecuteRegister());
        }

        private void ExecuteLogin(object? parameter)
        {
            // parameter receives the PasswordBox content coming from XAML
            var passwordBox = parameter as PasswordBox;
            string? password = passwordBox?.Password;

            // If the password is empty, it'll stop here
            if (string.IsNullOrWhiteSpace(password))
            {
                Logger.Log($"Tentativa de login falhada para: {Username}", "WARNING"); // <--- AQUI
                MessageBox.Show("A password é obrigatória.");
                return;
            }
            try
            {
                // call Singleton Helpdesk to authenticate
                var user = Helpdesk.Instance.Authenticate(Username ?? string.Empty, password);

                Logger.Log($"Login com sucesso: {user.Username} ({user.GetType().Name})", "AUTH");

                MessageBox.Show($"Bem-vindo, {user.Name}!");

                // Navigation logic: opens main window and makes it the actual main window
                //                   instead of the login window
                var nextWindow = new MainWindow();

                nextWindow.Show();

                var loginWindow = Application.Current.MainWindow;

                Application.Current.MainWindow = nextWindow;

                loginWindow.Close();
            } // Catch invalid login exception
            catch (InvalidLoginException ex) 
            {

                Logger.Log($"Login falhado (dados incorretos) para: {Username}", "WARNING");

                MessageBox.Show(ex.Message);

                Username = string.Empty;

                // Cleans the password Box
                if (passwordBox != null)
                {
                    passwordBox.Clear(); // Or passwordBox.Password = "";
                }
            }
        }
        private void ExecuteRegister()
        {
            // Opens register window as a modal window
            var registerWindow = new Views.RegisterWindow();

            // Here we define the owner window so register window appears centered.
            registerWindow.Owner = Application.Current.MainWindow;

            registerWindow.ShowDialog(); 
        }
    }
}
