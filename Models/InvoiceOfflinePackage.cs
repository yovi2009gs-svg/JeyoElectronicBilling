using Dapper.Contrib.Extensions;

namespace ElectronicBilling.Models
{
    [Table("InvoiceOfflinePackage")]
    public class InvoiceOfflinePackage
    {
        public long Id { get; set; }
        public int InvoiceQuantity { get; set; }
        public int BranchCode { get; set; }
        public int? PosCode { get; set; }
        public DateTime SendDate { get; set; }
        public string ReceptionCode { get; set; }
    }
}
