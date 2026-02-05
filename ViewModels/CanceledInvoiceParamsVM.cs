using CommonHelp.DataBase;
using System.ComponentModel.DataAnnotations;

namespace ElectronicBilling.ViewModels
{
    public class CanceledInvoiceParamsVM : BaseParamsVM
    {
        [Required(ErrorMessage = "Cuf is required")]
        public string CufInvoiceToCancel { get; set; }
        public CancellationReasonCode ReasonCode { get; set; }
    }
}
