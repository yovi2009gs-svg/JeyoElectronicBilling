using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicBilling.Models
{
    [Table("InvoiceNumbers")]
    public class InvoiceNumbers
    {
        [Key]
        public int Id { get; set; }
        public int BranchCode { get; set; }
        public long InvoiceNumber { get; set; }
    }
}
