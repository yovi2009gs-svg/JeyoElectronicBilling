using CommonHelp.DataBase;
using System.ComponentModel.DataAnnotations;

namespace ElectronicBilling.ViewModels
{
    public class ElectronicInvoiceParamsVM
    {
        public ElectronicInvoiceHeaderParamsVM Header { get; set; }
        public List<ElectronicInvoiceDetailParamsVM> Details { get; set; }
    }

    public class ElectronicInvoiceHeaderParamsVM : BaseParamsVM
    {
        public long? Id { get; set; } 
        public string? SurrId { get; set; } //CODVENTA
        public DateTime? InvoiceDate { get; set; }
        public long? InvoiceNumber { get; set; }
        public string CustomerId { get; set; }//codigoCliente
        public string CustomerDocumentNumber { get; set; }//numeroDocumento
        public string? CustomerDocumentNumberComplement { get; set; }//complemento  NULL
        public CustomerDocumentType? CustomerDocumentType { get; set; }//codigoTipoDocumentoIdentidad
        public string BillingEntity { get; set; }//nombreRazonSocial
        public decimal Amount { get; set; }//montoTotal  montoTotalMoneda
        public decimal TaxableAmount { get; set; }//montoTotalSujetoIva
        public decimal? GiftCardAmount { get; set; }//montoGiftCard
        public decimal? DiscountAmount { get; set; }//descuentoAdicional
        [Required(ErrorMessage = "CurrencyType is required")]
        [Range(1, 2, ErrorMessage = "CurrencyType is out of range (1-2)")]
        public CurrencyType CurrencyType { get; set; }//codigoMoneda
        [Required(ErrorMessage = "PaymentMethod is required")]
        [Range(1, 150, ErrorMessage = "PaymentMethod is out of range (1-150)")]
        public PaymentMethod PaymentMethod { get; set; }//codigoMetodoPago
        [Required(ErrorMessage = "PaymentType is required")]
        [Range(0, 3, ErrorMessage = "PaymentType is out of range (0-3)")]
        public PaymentType PaymentType { get; set; }
        public string? CafC { get; set; }//cafc
        public int? ExceptionCode { get; set; }//codigoExcepcion //0 POR DEFECTO O 1 UN NIT INVALIDO
        public long? CardNumber { get; set; }//numeroTarjeta  4797000000007896 SI NO NULL
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? UserCode { get; set; }//usuario JROJAS USER NAME
    }
    public class ElectronicInvoiceDetailParamsVM
    {
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public UnitMeasurement UnitMeasurement { get; set; } = UnitMeasurement.Bienes; //57
        public decimal Price { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal SubTotal { get; set; }
        public string? SerialNumber { get; set; }   //NO APLICA
        public string? ImeiNumber { get; set; }     //NO APLICA
    }
}
