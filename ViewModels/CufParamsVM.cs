namespace ElectronicBilling.ViewModels
{
    public class CufParamsVM
    {
        public long Nit { get; set; }
        public string Fecha { get; set; }
        public int Sucursal { get; set; }
        public int Modalidad { get; set; }
        public int Emision { get; set; }
        public int TipoFactura { get; set; }
        public int TipoDocSector { get; set; }
        public long NumeroFactura { get; set; }
        public int Pos { get; set; }
    }
}
