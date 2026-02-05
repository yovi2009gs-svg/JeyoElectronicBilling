using ElectronicBilling.ViewModels.DTOs;

namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class ElectronicInvoicesPackageServiceParamsVM : BaseServiceParamsVM
    {
        public ElectronicInvoicesPackageParamsVM PackageParams { get; set; }
        public IEnumerable<ZippedInvoiceDTO> ZippedInvoices { get; set; }
    }
}
