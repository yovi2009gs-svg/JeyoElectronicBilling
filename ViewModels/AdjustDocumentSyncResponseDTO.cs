using ElectronicBilling.Models;
using FEAjustesFactura;

namespace ElectronicBilling.ViewModels
{
    public class AdjustDocumentSyncResponseDTO
    {
        public respuestaRecepcion AdjustDocumentSyncResponse { get; set; }
        public ElectronicInvoice AdjustDocument { get; set; }
    }
}
