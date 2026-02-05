using ElectronicBilling.Models;
using FECompraVenta;

namespace ElectronicBilling.ViewModels.DTOs
{
    public class PackageAsyncResponseDTO
    {
        public InvoiceOfflinePackage InvoicePackage { get; set; }
        public respuestaRecepcion InvoiceSyncResponse { get; set; }
    }
}
