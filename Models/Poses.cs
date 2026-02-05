using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicBilling.Models
{
    [Table("Poses")]
    public class Poses
    {
        [Key]
        public int Id { get; set; }
        public int BranchCode { get; set; }
        public int PosCode { get; set; }
        public string PosName { get; set; }
        public string PosDescription { get; set; }
    }
}
