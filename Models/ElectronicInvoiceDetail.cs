using Dapper.Contrib.Extensions;

namespace ElectronicBilling.Models
{
    [Table("ElectronicInvoiceDetail")]
    public class ElectronicInvoiceDetail
    {
        private decimal _price;
        private decimal? _discountAmount;
        private decimal _subTotal;

        [Key]
        public long ElectronicInvoiceDetailId { get; set; }
        public long InvoiceId { get; set; }
        public string ProductCode { get; set; }
        public int ProductCodeSin { get; set; }
        public int EconomicActivity { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public int MeasurementUnitId { get; set; }
        public decimal Price {
            get { return Math.Round(_price, 2); }
            set { _price = value; }
        }
        public decimal? DiscountAmount {
            get { return _discountAmount.HasValue ? Math.Round(_discountAmount.Value, 2) : _discountAmount; }
            set { _discountAmount = value; }
        }
        public decimal SubTotal {
            get { return _subTotal; }
            set { _subTotal = value; }
        }
        public string? SerialNumber { get; set; }
        public string? ImeiNumber { get; set; }
    }
}
