using ElectronicBilling.Models;
using FECompraVenta;

namespace ElectronicBilling.ViewModels
{
    public class InvoiceSyncResponseDTO
    {
        public respuestaRecepcion InvoiceSyncResponse { get; set; }
        public ElectronicInvoice ElectronicInvoice { get; set; }
    }
}
