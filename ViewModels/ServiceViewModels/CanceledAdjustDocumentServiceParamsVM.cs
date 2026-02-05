using CommonHelp.DataBase;

namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class CanceledAdjustDocumentServiceParamsVM : BaseServiceParamsVM
    {
        public string CufAdjustDocumentToCancel { get; set; }
        public CancellationReasonCode ReasonCode { get; set; }
    }
}
