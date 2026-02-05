using CommonHelp.DataBase;
using CommonHelp.Helpers;
using System.ComponentModel.DataAnnotations;

namespace ElectronicBilling.ViewModels
{
    public class RegisterSignificantEventParamsVM : BaseParamsVM
    {
        [Required(ErrorMessage = "EventCode is required")]
        [Range(0, int.MaxValue, ErrorMessage = "EventCode is required to be a positive value")]
        public SignificantEventCode EventCode { get; set; }
        public string EventDescription => EventCode.Stringify();

        [Required(ErrorMessage = "EventBegindate is required")]
        public DateTime EventBeginDate { get; set; }

        [Required(ErrorMessage = "EventBegindate is required")]
        public DateTime EventEndDate { get; set; }

        [Required(ErrorMessage = "EventCufd is required")]
        public string EventCufd { get; set; }
    }

    public class UpdateSignificantEventParamsVM : RegisterSignificantEventParamsVM
    {
        [Required(ErrorMessage = "Significant Id is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Significant Id is required to be a positive value")]
        public long Id { get; set; }
    }
}
