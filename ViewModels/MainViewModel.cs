// -------------------------------------------------------------
// MainViewModel.cs
// Gestiona la lógica principal del programa de facturas (MVVM).
// - Carga facturas en memoria y permite filtrarlas por cliente o estado.
// - Expone comandos (añadir, eliminar, exportar, limpiar filtros).
// - Se comunica con la interfaz (View) mediante data binding y comandos.
// -------------------------------------------------------------

using InvoiceTracker.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using InvoiceTracker.Models;
using InvoiceTracker.Repositories;

namespace InvoiceTracker.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IInvoiceRepository _repo;

        public ObservableCollection<Invoice> Invoices { get; } = new();
        public ICollectionView InvoicesView { get; }

        private Invoice? _selectedInvoice;
        public Invoice? SelectedInvoice
        {
            get => _selectedInvoice;
            set { _selectedInvoice = value; OnPropertyChanged(); System.Windows.Input.CommandManager.InvalidateRequerySuggested();
 }
        }

        private string _filterText = "";
        public string FilterText
        {
            get => _filterText;
            set { _filterText = value; OnPropertyChanged(); InvoicesView.Refresh(); }
        }

        private InvoiceStatus? _selectedStatus = null;
        public InvoiceStatus? SelectedStatus
        {
            get => _selectedStatus;
            set { _selectedStatus = value; OnPropertyChanged(); InvoicesView.Refresh(); }
        }

        public InvoiceStatus?[] StatusOptions { get; } = new InvoiceStatus?[] { null, InvoiceStatus.Pending, InvoiceStatus.Paid, InvoiceStatus.Overdue };

        public ICommand AddInvoiceCommand { get; }
        public ICommand DeleteInvoiceCommand { get; }
        public ICommand MarkPaidCommand { get; }
        public ICommand ClearFilterCommand { get; }

        public MainViewModel()
        {
            _repo = new InMemoryInvoiceRepository(); // o tu repo real

            foreach (var inv in _repo.GetAll())
                Invoices.Add(inv);

            InvoicesView = CollectionViewSource.GetDefaultView(Invoices);
            InvoicesView.Filter = FilterInvoice;

            AddInvoiceCommand = new RelayCommand(_ => AddInvoice());
            DeleteInvoiceCommand = new RelayCommand(_ => DeleteSelected(), _ => SelectedInvoice != null);
            MarkPaidCommand = new RelayCommand(_ => MarkPaid(), _ => SelectedInvoice != null);
            ClearFilterCommand = new RelayCommand(_ => { FilterText = ""; SelectedStatus = null; });
        }

       
        private bool FilterInvoice(object obj)
        {
            if (obj is not Invoice i) return false;

            var okText = string.IsNullOrWhiteSpace(FilterText)
                         || i.Customer.Contains(FilterText, StringComparison.OrdinalIgnoreCase);

            var okStatus = !SelectedStatus.HasValue || i.Status == SelectedStatus.Value;

            return okText && okStatus;
        }

       private void AddInvoice()
        {
            var nextId = Invoices.Count == 0 ? 1 : Invoices[^1].InvoiceId + 1;
            var inv = new Invoice
            {
                InvoiceId = nextId,
                Customer = "Type customer...",
                Amount = 0,
                Date = DateTime.Today,
                Status = InvoiceStatus.Pending
            };
            Invoices.Add(inv);
            _repo.Add(inv);
            SelectedInvoice = inv; // el usuario edita directamente en la tabla
        }

       private void DeleteSelected()
{
    if (SelectedInvoice == null) return;
    _repo.Remove(SelectedInvoice);      // ← usa la firma de la interfaz
    Invoices.Remove(SelectedInvoice);
    SelectedInvoice = null;
}


        private void MarkPaid()
        {
            if (SelectedInvoice == null) return;
            SelectedInvoice.Status = InvoiceStatus.Paid;
            _repo.Update(SelectedInvoice);
            InvoicesView.Refresh();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
