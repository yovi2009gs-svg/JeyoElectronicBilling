namespace ElectronicBilling.ViewModels
{
    public class ElectronicInvoicesPackageParamsVM : BaseParamsVM
    {
        public long EventConfirmationCode { get; set; }
        public string EventCufd { get; set; }
        public string? CafC { get; set; }
    }
}
