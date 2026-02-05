using CommonHelp.DataBase;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicBilling.Models
{
    [Table("ElectronicInvoice")]
    public class ElectronicInvoiceUpdate
    {
        public long Id { get; set; }
        public InvoiceStatus InvoiceStatusId { get; set; }
        public string ValidationErrors { get; set; }
    }
}
