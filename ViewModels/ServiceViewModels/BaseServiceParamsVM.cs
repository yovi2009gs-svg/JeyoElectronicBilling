namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class BaseServiceParamsVM
    {
        public int BranchCode { get; set; }
        public int PosCode { get; set; }
        public string Cufd { get; set; }
        public string Cuis { get; set; }
        public bool HasPos => PosCode != 0;
    }
}
