using CommonHelp.DataBase;

namespace ElectronicBilling.ViewModels
{
    public class GenerateAdjustDocumentParamsVM
    {
        public AdjustDocumentHeaderParams Header { get; set; }
        public List<DetailAdjustDocumentParams> Details { get; set; }
    }

    public class AdjustDocumentHeaderParams : BaseParamsVM
    {
        public string CufInvoiceNumber { get; set; }
        public decimal ReturnAmount { get; set; }
        public string? UserCode { get; set; }
        public decimal? DiscountAmount { get; set; }
    }

    public class DetailAdjustDocumentParams
    {
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public UnitMeasurement UnitMeasurement { get; set; } = UnitMeasurement.Bienes;
        public decimal Price { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal SubTotal { get; set; }
    }
}
