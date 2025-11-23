using System;

namespace InvoiceTracker.Models
{
    public enum InvoiceStatus
    {
        Pending,
        Paid,
        Overdue
    }

    public class Invoice
    {
        // Propiedad original
        public int Id { get; set; }

        // Alias para no romper el resto del código
        public int InvoiceId
        {
            get => Id;
            set => Id = value;
        }

        public string Customer { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
    }
}
