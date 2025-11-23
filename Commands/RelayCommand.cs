//ejecutar un método del ViewModel cuando el usuario realiza una acción en la 
//interfaz (como pulsar un botón), permitiendo conectar fácilmente la lógica del programa 
//con la interfaz en el patrón MVVM.

//MVVM separa la vista (lo que ve el usuario), el modelo (los datos) y 
//la lógica que los conecta (el ViewModel).




using System;
using System.Windows.Input;

namespace InvoiceTracker.Commands
{
    /// <summary>
    /// Implementación simple de ICommand para MVVM.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) =>
            _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) =>
            _execute(parameter);

        // Se enganchan a la reevaluación global de WPF
        public event EventHandler? CanExecuteChanged
        {
            add    { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
