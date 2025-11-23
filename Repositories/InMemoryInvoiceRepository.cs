// clase que gestiona facturas (añadir, ver, borrar) sin usar base de datos —

//tod o se guarda temporalmente en memoria mientras el programa está corriendo.



using System;
using System.Collections.Generic;
using System.Linq;
using InvoiceTracker.Models;

namespace InvoiceTracker.Repositories
{
    public class InMemoryInvoiceRepository : IInvoiceRepository
    {
        private readonly List<Invoice> _data = new()
        {
            new Invoice { InvoiceId = 1, Customer = "Acme Ltd",     Amount = 230.50m, Date = DateTime.Today.AddDays(-7), Status = InvoiceStatus.Pending },
            new Invoice { InvoiceId = 2, Customer = "Blue Retail",   Amount = 99.99m,  Date = DateTime.Today.AddDays(-3), Status = InvoiceStatus.Paid },
            new Invoice { InvoiceId = 3, Customer = "Coffee Corner", Amount = 45.20m,  Date = DateTime.Today.AddDays(-1), Status = InvoiceStatus.Overdue },
        };

        public IEnumerable<Invoice> GetAll() => _data;

        public void Add(Invoice invoice) => _data.Add(invoice);

        public void Update(Invoice invoice)
        {
            var i = _data.FirstOrDefault(x => x.InvoiceId == invoice.InvoiceId);
            if (i == null) return;
            i.Customer = invoice.Customer;
            i.Amount   = invoice.Amount;
            i.Date     = invoice.Date;
            i.Status   = invoice.Status;
        }

        // ✅ Implementación requerida
        public void Remove(Invoice invoice)
        {
            if (invoice == null) return;
            var i = _data.FirstOrDefault(x => x.InvoiceId == invoice.InvoiceId);
            if (i != null) _data.Remove(i);
        }
    }
}
