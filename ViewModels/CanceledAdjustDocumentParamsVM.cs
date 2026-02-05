using CommonHelp.DataBase;
using System.ComponentModel.DataAnnotations;

namespace ElectronicBilling.ViewModels
{
    public class CanceledAdjustDocumentParamsVM : BaseParamsVM
    {
        [Required(ErrorMessage = "Cuf is required")]
        public string CufAdjustDocumentToCancel { get; set; }
        public CancellationReasonCode ReasonCode { get; set; }
    }
}
