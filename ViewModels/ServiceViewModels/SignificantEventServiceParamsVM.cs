namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class SignificantEventServiceParamsVM : BaseServiceParamsVM
    {
        public int BranchCode { get; set; }
        public int? PosCode { get; set; }
        public DateTime EventDate { get; set; }
    }
}
