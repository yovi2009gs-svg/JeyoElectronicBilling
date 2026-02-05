namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class GenerateAdjustDocumentServiceParamsVM : BaseServiceParamsVM
    {
        public GenerateAdjustDocumentParamsVM AdjustDocumentParams { get; set; }
        public string CufdControl { get; set; }
        public long AdjustDocumentNumber { get; set; }
    }
}
