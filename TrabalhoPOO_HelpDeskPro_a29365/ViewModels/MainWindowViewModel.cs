using HelpDeskPro.Utils.MVVM;
using System.Windows;
using System.Windows.Input;
using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Views;

namespace TrabalhoPOO_HelpDeskPro_a29365.ViewModels
{
    class MainWindowViewModel : ViewModelBase
    {
        private object? _currentView;
        public object? CurrentView
        {
            get => _currentView;
            set 
            { 
                _currentView = value; 
                OnPropertyChanged(); 
            }
        }

        public ICommand LogoutCommand { get; }
        public string? WelcomeMessage { get; set; }

        public MainWindowViewModel()
        {
            LogoutCommand = new RelayCommand(execute => ExecuteLogout(execute));

            var user = Helpdesk.Instance.CurrentUser;

            if (user != null)
            {
                // This will manually determine the role of the logged user
                string cargo = user.GetType().Name; // Default is either Operator or Customer

               

                // Checking which screen to show on Login
                if (user is Customer)
                {
                    CurrentView = new ClientHomeViewModel();
                }

                else if (user is Operator op)
                {
                    if (op.IsAdmin == true)
                    {
                        cargo = "Administrador"; 
                        CurrentView = CurrentView = new AdminHomeViewModel();
                    }
                    else
                    {
                        CurrentView = CurrentView = new OperatorHomeViewModel();
                    }
                }

                WelcomeMessage = $"Olá, bem vindo ao HelpDeskPro, {user.Name}! ({cargo})";
            }
        }

        private void ExecuteLogout(object? parameter)
        {
            // Use singleton's instance to logout and clear the session
            Helpdesk.Instance.Logout();

            // Preparing the login window
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            var oldWindow = Application.Current.MainWindow;

            // Giving mainwindow back to loginwindow
            Application.Current.MainWindow = loginWindow;

            // For extra safety we can verify if the old window ain't already the loginWindow
            if (oldWindow != null && oldWindow != loginWindow)
            {
                oldWindow.Close();
            }
        }
    }
}
