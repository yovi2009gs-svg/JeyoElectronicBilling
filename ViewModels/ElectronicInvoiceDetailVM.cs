namespace ElectronicBilling.ViewModels
{
    public class ElectronicInvoiceDetailVM
    {
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal SubTotal { get; set; }
    }
}
