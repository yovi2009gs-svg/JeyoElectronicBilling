using CommonHelp.DataBase;
using Dapper.Contrib.Extensions;

namespace ElectronicBilling.Models
{
    [Table("SinServiceConnectionStatus")]
    public class SinServiceConnectionStatus
    {
        [Key]
        public long Id { get; set; }
        public ConnectionStatus ConnectionStatusId { get; set; }
        public DisconnectionReason DisconnectionReasonId { get; set; }
        public DateTime StatusChangedAt { get; set; }
    }
}
