// -------------------------------------------------------------
// MainWindow.xaml.cs
// Código detrás de la ventana principal (la parte lógica del XAML).
// - Inicializa la interfaz gráfica.
// - Crea el ViewModel principal (MainViewModel).
// - Asigna ese ViewModel al DataContext para conectar la UI con la lógica (MVVM).
// -------------------------------------------------------------

//Este archivo simplemente inicia la ventana, carga el XAML, y conecta el ViewModel con la interfaz para que todo funcione bajo el patrón MVVM.

using System.Windows;
using InvoiceTracker.ViewModels;

namespace InvoiceTracker
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
