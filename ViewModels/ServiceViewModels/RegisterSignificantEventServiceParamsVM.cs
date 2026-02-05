using CommonHelp.DataBase;

namespace ElectronicBilling.ViewModels.ServiceViewModels
{
    public class RegisterSignificantEventServiceParamsVM : BaseServiceParamsVM
    {
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public SignificantEventCode EventCode { get; set; }
        public string EventDescription { get; set; }
        public string CufdEvent { get; set; }
    }
}
