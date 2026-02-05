using Dapper.Contrib.Extensions;
using CommonHelp.DataBase;
using CommonHelp.Helpers;

namespace ElectronicBilling.Models
{
    [Table("ElectronicInvoice")]
    public class ElectronicInvoice
    {
        private decimal _amount;
        private decimal? _discountAmount;
        private decimal? _giftCardAmount;
        private decimal _taxableAmount;
        private string _signedDocument;
        private int? _posCode;

        [Key]
        public long Id { get; set; }
        public string? SurrId { get; set; }
        public string Cuf { get; set; }
        public string CufD { get; set; }
        public string CufDControl { get; set; }
        public InvoiceStatus InvoiceStatusId { get; set; }
        public string SinReceptionCode { get; set; }
        public string Qr { get; set; }
        public string CustomerId { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentNumberComplement { get; set; }
        public int DocumentTypeId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string BillingEntity { get; set; }
        public long InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int BranchCode { get; set; }
        public int? PosCode
        {
            get => _posCode ?? 0;
            set => _posCode = value;
        }
        public decimal Amount {
            get { return Math.Round(_amount, 2); }
            set { _amount = value; }
        }
        public decimal TaxableAmount {
            get { return Math.Round(_taxableAmount, 2); }
            set { _taxableAmount = value; }
        }
        public decimal? GiftCardAmount {
            get { return !_giftCardAmount.HasValue ? _giftCardAmount : Math.Round(_giftCardAmount.Value, 2); }
            set { _giftCardAmount = value; }
        }
        public decimal? DiscountAmount {
            get { return !_discountAmount.HasValue ? _discountAmount : Math.Round(_discountAmount.Value, 2); }
            set { _discountAmount = value; }
        }
        public int CurrencyTypeId { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal CurrencyAmount { get; set; }
        public int PaymentMethodId { get; set; }
        public PaymentType PaymentTypeId { get; set; }
        public long? CardNumber { get; set; }
        public string Legend { get; set; }
        public string PosUser { get; set; }
        public int? ExceptionCode { get; set; }
        public string CafC { get; set; }
        public int DocumentSectorCode { get; set; }
        public string SignedDocument
        {
            get { return _signedDocument; }
            set { _signedDocument = value; }
        }
        public string DocumentSignature { get; set; }
        [Computed]
        public byte[] SignedDocumentXmlBytes
        {
            get { return CompressHelper.Unzip(CryptographyHelper.ComputeBytesFromBase64(_signedDocument)); }
        }
        public int? ErrorCode { get; set; }
        public string? ErrorDescription { get; set; }
        public string? ValidationErrors { get; set; }
        [Computed]
        public List<ElectronicInvoiceDetail> ElectronicInvoiceDetail { get; set; }
    }
}
