using System.Windows.Input;
using System;

namespace HelpDeskPro.Utils.MVVM
{
    public class RelayCommand : ICommand
    {
        private Action<object?> execute; // method that has a single parameter and doesnt return a value

        private Func<object?, bool>? canExecute; // method that has a single parameter and returns a bool

        #region > Tipos da Func e Action <

        // object (Primeiro Tipo): É o tipo do único argumento de entrada (Input) que a função recebe.
        // Corresponde ao parameter no CanExecute.

        // bool(Último Tipo): É o tipo do valor que a função devolve (Output).
        // Corresponde ao resultado(true ou false).

        #endregion

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute(parameter);

            #region > canExecute <

            // If they dont give a function for canExecute, or if they give a function, it'll execute
            // that function and it'll say if we can execute or not

            // A linha return canExecute == null || canExecute(parameter);
            // é uma condição lógica que decide se o método CanExecute deve retornar true ou false!!!

            // Se canExecute é null (não foi fornecida nenhuma lógica de condição): Devolve true.
            // O comando é sempre executável.

            // Se canExecute não é null: Executa a função do ViewModel que foi passada (canExecute(parameter)).
            // O resultado (o bool) é devolvido, ativando ou desativando o botão.

            #endregion
        }

        public void Execute(object? parameter)
        {
            execute(parameter); // calls the execute function
        }
    }
}
