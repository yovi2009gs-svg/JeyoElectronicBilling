using Dapper.Contrib.Extensions;

namespace ElectronicBilling.Models
{
    [Table("InvoiceOfflinePackageDetail")]
    public class InvoiceOfflinePackageDetail
    {
        public long IdPackage { get; set; }
        public long InvoiceId { get; set; }
        public int Position { get; set; }
    }
}
