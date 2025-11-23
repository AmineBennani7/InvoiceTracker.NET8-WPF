//plantilla que define las 
//operaciones básicas (listar, añadir, eliminar) para manejar facturas en un sistema.

using System.Collections.Generic;
using InvoiceTracker.Models;

namespace InvoiceTracker.Repositories
{
    public interface IInvoiceRepository
    {
        IEnumerable<Invoice> GetAll();
        void Add(Invoice invoice);
        void Update(Invoice invoice);
        void Remove(Invoice invoice);   // ← firma que pide el compilador
    }
}
