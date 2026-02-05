using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicBilling.Models
{
    [Table("Cuis")]
    public class Cuis
    {
        [Key]
        public int Id { get; set; }
        public string Codigo { get; set; }
        public DateTime FechaVigencia { get; set; }
        public bool FechaVigenciaSpecified { get; set; }
        public string MensajesList { get; set; } 
        public bool Transaccion { get; set; } 
        public bool TransaccionSpecified { get; set; }  
        public int BranchCode { get; set; }
        public int? PosCode { get; set; }
    }
}
