namespace ElectronicBilling.ViewModels
{
    public class VerifyInvoiceParams : BaseParamsVM
    {
        public string Cuf { get; set; }
        public string Cufd { get; set; }
        public string Cuis { get; set; }
        public int DocumentInvoiceType { get; set; }
    }
}
