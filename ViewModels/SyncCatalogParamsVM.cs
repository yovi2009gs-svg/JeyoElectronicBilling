using System.ComponentModel.DataAnnotations;

namespace ElectronicBilling.ViewModels
{
    public class SyncCatalogParamsVM : BaseParamsVM
    {
        [Required(ErrorMessage = "CatalogCode is required")]
        public int CatalogCode { get; set; }
    }
}
