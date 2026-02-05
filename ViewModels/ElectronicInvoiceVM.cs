namespace ElectronicBilling.ViewModels
{
    public class ElectronicInvoiceVM
    {
        public string Cuf { get; set; }
        public long InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerDocumentNumber { get; set; }
        public string BillingEntity { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal? GiftCardAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string Legend { get; set; }
        public string Qr { get; set; }
        public string CustomerEmail { get; set; }
        public List<ElectronicInvoiceDetailVM> Details { get; set; }
    }
}
