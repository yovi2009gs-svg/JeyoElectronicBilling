using CommonHelp.DataBase;

namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class CanceledInvoiceServiceParamsVM : BaseServiceParamsVM
    {
        public string CufInvoiceToCancel { get; set; }
        public CancellationReasonCode ReasonCode { get; set; }
    }
}
