using CommonHelp.DataBase;
using ElectronicBilling.Models.SinModels;

namespace ElectronicBilling.ViewModels.DTOs
{
    public class ElectronicInvoiceDTO : ElectronicInvoiceBase
    {
        public facturaElectronicaCompraVenta FacturaXML { get; set; }
    }

    public class ElectronicInvoiceBase
    {
        public string CufdControl { get; set; }
        public DateTime InvoiceDate { get; set; }
        public PaymentType PaymentType { get; set; }
        public string SignedDocument { get; set; }
        public string DocumentSignature { get; set; }
        public string SurrId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

}
