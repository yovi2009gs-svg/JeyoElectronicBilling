using ElectronicBilling.ViewModels.ServiceViewModels;

namespace ElectronicBilling.ViewModels
{
    public class GenerateInvoiceParamsVM : BaseServiceParamsVM
    {
        public ElectronicInvoiceParamsVM ElectronicInvoiceParams { get; set; }
        public string CufdControl { get; set; }
        public long InvoiceNumber { get; set; }
    }
}
