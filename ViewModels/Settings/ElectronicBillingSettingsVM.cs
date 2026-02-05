namespace ElectronicBilling.ViewModels.Settings
{
    public class ElectronicBillingSettingsVM : CompanyInfoVM
    {
        public string BillingUserName { get; set; }
        public string BillingPassword { get; set; }
        public int BillingModality { get; set; }
        public int ProductCodeSin { get; set; }
        public int EconomicActivity { get; set; }
        public int DocumentSectorCode { get; set; }
        public int InvoiceType { get; set; }
        public int CreditNoteDocumentSectorCode { get; set; }
        public int CreditNoteType { get; set; }
        public decimal ExchangeRate { get; set; }
        public int Emission { get; set; }
        public int EmissionOffline { get; set; }
        public string BillingLegends { get; set; }
        public int EnvironmentType { get; set; }
        public string PrivateKey { get; set; }
        public string CertificateRequest { get; set; }
        public string SinToken { get; set; }
        public string SystemCode { get; set; }
        public string BuyReceptionServiceURL { get; set; }
        public string CodesServiceURL { get; set; }
        public string OperationServiceURL { get; set; }
        public string SynchronizationServiceURL { get; set; }
        public string AdjustDocumentServiceURL { get; set; }
        public string ElectronicBillingServiceURL { get; set; }
        public string QrURL { get; set; }
    }
}
