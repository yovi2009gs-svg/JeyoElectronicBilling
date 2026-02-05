using Dapper.Contrib.Extensions;
using CommonHelp.DataBase;

namespace ElectronicBilling.Models
{
    [Table("SignificantEvent")]
    public class SignificantEvent
    {
        [Key]
        public long Id { get; set; }
        public int BranchCode { get; set; }
        public int? PosCode { get; set; }
        public int EventCode { get; set; }
        public string EventDescription { get; set; }
        public string EventCufd { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long? EventConfirmationCode { get; set; }
        public string Cafc { get; set; }
        public SignificantEventStatus StatusId { get; set; }
    }
}
