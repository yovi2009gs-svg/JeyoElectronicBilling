using ElectronicBilling.Models.SinModels;
using ElectronicBilling.ViewModels.DTOs;

namespace ElectronicBilling.ViewModels.SinViewModels
{
    public class AdjustDocumentDTO : ElectronicInvoiceBase
    {
        public notaFiscalElectronicaCreditoDebito NotaCreditoXML { get; set; }
    }
}
