using Dapper.Contrib.Extensions;

namespace ElectronicBilling.Models
{
    [Table("FailedInvoicedRequests")]
    public class FailedInvoicedRequest
    {
        [Key]
        public long Id { get; set; }
        public string SurrId { get; set; }
        public string Request { get; set; }
        public DateTime RequestDate { get; set; }
        public string Error { get; set; }
        public DateTime? ReSyncedAt { get; set; }
    }
}
