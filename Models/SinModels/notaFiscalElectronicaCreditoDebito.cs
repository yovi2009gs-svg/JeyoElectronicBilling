namespace ElectronicBilling.Models.SinModels
{
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot(Namespace = "", IsNullable = false)]
    public class notaFiscalElectronicaCreditoDebito
    {
        [System.Xml.Serialization.XmlAttribute(AttributeName = "schemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string schemaLocation { get; set; }

        private notaFiscalElectronicaCreditoDebitoCabecera cabeceraField;

        private notaFiscalElectronicaCreditoDebitoDetalle[] detalleField;

        /// <remarks/>
        public notaFiscalElectronicaCreditoDebitoCabecera cabecera
        {
            get
            {
                return cabeceraField;
            }
            set
            {
                cabeceraField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("detalle")]
        public notaFiscalElectronicaCreditoDebitoDetalle[] detalle
        {
            get
            {
                return detalleField;
            }
            set
            {
                detalleField = value;
            }
        }

    }
    /// <remarks/>

    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class notaFiscalElectronicaCreditoDebitoCabecera
    {

        private long nitEmisorField;

        private string razonSocialEmisorField;

        private string municipioField;

        private string telefonoField;

        private long numeroNotaCreditoDebitoField;

        private string cufField;

        private string cufdField;

        private int codigoSucursalField;

        private string direccionField;

        private int? codigoPuntoVentaField;

        private DateTime fechaEmisionField;

        private string nombreRazonSocialField;

        private int codigoTipoDocumentoIdentidadField;

        private string numeroDocumentoField;

        private string complementoField;

        private string codigoClienteField;

        private long numeroFacturaField;

        private string numeroAutorizacionCufField;

        private DateTime fechaEmisionFacturaField;

        private decimal montoTotalOriginalField;

        private decimal montoTotalDevueltoField;

        private decimal? montoDescuentoCreditoDebitoField;

        private decimal montoEfectivoCreditoDebitoField;

        private int? codigoExcepcionField;

        private string leyendaField;

        private string usuarioField;

        private byte codigoDocumentoSectorField;

        /// <remarks/>
        public long nitEmisor
        {
            get
            {
                return nitEmisorField;
            }
            set
            {
                nitEmisorField = value;
            }
        }

        /// <remarks/>
        public string razonSocialEmisor
        {
            get
            {
                return razonSocialEmisorField;
            }
            set
            {
                razonSocialEmisorField = value;
            }
        }

        /// <remarks/>
        public string municipio
        {
            get
            {
                return municipioField;
            }
            set
            {
                municipioField = value;
            }
        }

        /// <remarks/>
        public string telefono
        {
            get
            {
                return telefonoField;
            }
            set
            {
                telefonoField = value;
            }
        }

        /// <remarks/>
        public long numeroNotaCreditoDebito
        {
            get
            {
                return numeroNotaCreditoDebitoField;
            }
            set
            {
                numeroNotaCreditoDebitoField = value;
            }
        }

        /// <remarks/>
        public string cuf
        {
            get
            {
                return cufField;
            }
            set
            {
                cufField = value;
            }
        }

        /// <remarks/>
        public string cufd
        {
            get
            {
                return cufdField;
            }
            set
            {
                cufdField = value;
            }
        }

        /// <remarks/>
        public int codigoSucursal
        {
            get
            {
                return codigoSucursalField;
            }
            set
            {
                codigoSucursalField = value;
            }
        }

        /// <remarks/>
        public string direccion
        {
            get
            {
                return direccionField;
            }
            set
            {
                direccionField = value;
            }
        }

        /// <remarks/>
        public int? codigoPuntoVenta
        {
            get
            {
                return codigoPuntoVentaField;
            }
            set
            {
                codigoPuntoVentaField = value;
            }
        }

        /// <remarks/>
        public string fechaEmision
        {
            get
            {
                return new DateTime(fechaEmisionField.Ticks).ToString("o").Substring(0, 23);
            }
            set
            {
                fechaEmisionField = DateTime.Parse(value);
            }
        }

        /// <remarks/>
        public string nombreRazonSocial
        {
            get
            {
                return nombreRazonSocialField;
            }
            set
            {
                nombreRazonSocialField = value;
            }
        }

        /// <remarks/>
        public int codigoTipoDocumentoIdentidad
        {
            get
            {
                return codigoTipoDocumentoIdentidadField;
            }
            set
            {
                codigoTipoDocumentoIdentidadField = value;
            }
        }

        /// <remarks/>
        public string numeroDocumento
        {
            get
            {
                return numeroDocumentoField;
            }
            set
            {
                numeroDocumentoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public string complemento
        {
            get
            {
                return complementoField;
            }
            set
            {
                complementoField = value;
            }
        }

        /// <remarks/>
        public string codigoCliente
        {
            get
            {
                return codigoClienteField;
            }
            set
            {
                codigoClienteField = value;
            }
        }

        /// <remarks/>
        public long numeroFactura
        {
            get
            {
                return numeroFacturaField;
            }
            set
            {
                numeroFacturaField = value;
            }
        }

        /// <remarks/>
        public string numeroAutorizacionCuf
        {
            get
            {
                return numeroAutorizacionCufField;
            }
            set
            {
                numeroAutorizacionCufField = value;
            }
        }

        /// <remarks/>
        public string fechaEmisionFactura
        {
            get
            {
                return new DateTime(fechaEmisionFacturaField.Ticks).ToString("o").Substring(0, 23);
            }
            set
            {
                fechaEmisionFacturaField = DateTime.Parse(value);
            }
        }

        /// <remarks/>
        public decimal montoTotalOriginal
        {
            get
            {
                return montoTotalOriginalField;
            }
            set
            {
                montoTotalOriginalField = value;
            }
        }

        /// <remarks/>
        public decimal montoTotalDevuelto
        {
            get
            {
                return montoTotalDevueltoField;
            }
            set
            {
                montoTotalDevueltoField = value;
            }
        }


        public decimal? montoDescuentoCreditoDebito
        {
            get
            {
                return montoDescuentoCreditoDebitoField;
            }
            set
            {
                montoDescuentoCreditoDebitoField = value;
            }
        }

        /// <remarks/>
        public decimal montoEfectivoCreditoDebito
        {
            get
            {
                return montoEfectivoCreditoDebitoField;
            }
            set
            {
                montoEfectivoCreditoDebitoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public int? codigoExcepcion
        {
            get
            {
                return codigoExcepcionField;
            }
            set
            {
                codigoExcepcionField = value;
            }
        }

        /// <remarks/>
        public string leyenda
        {
            get
            {
                return leyendaField;
            }
            set
            {
                leyendaField = value;
            }
        }

        /// <remarks/>
        public string usuario
        {
            get
            {
                return usuarioField;
            }
            set
            {
                usuarioField = value;
            }
        }

        /// <remarks/>
        public byte codigoDocumentoSector
        {
            get
            {
                return codigoDocumentoSectorField;
            }
            set
            {
                codigoDocumentoSectorField = value;
            }
        }
    }

    /// <remarks/>

    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class notaFiscalElectronicaCreditoDebitoDetalle
    {

        private int actividadEconomicaField;

        private int codigoProductoSinField;

        private string codigoProductoField;

        private string descripcionField;

        private int cantidadField;

        private int unidadMedidaField;

        private decimal precioUnitarioField;

        private decimal? montoDescuentoField;

        private decimal subTotalField;

        private byte codigoDetalleTransaccionField;

        /// <remarks/>
        public int actividadEconomica
        {
            get
            {
                return actividadEconomicaField;
            }
            set
            {
                actividadEconomicaField = value;
            }
        }

        /// <remarks/>
        public int codigoProductoSin
        {
            get
            {
                return codigoProductoSinField;
            }
            set
            {
                codigoProductoSinField = value;
            }
        }

        /// <remarks/>
        public string codigoProducto
        {
            get
            {
                return codigoProductoField;
            }
            set
            {
                codigoProductoField = value;
            }
        }

        /// <remarks/>
        public string descripcion
        {
            get
            {
                return descripcionField;
            }
            set
            {
                descripcionField = value;
            }
        }

        /// <remarks/>
        public int cantidad
        {
            get
            {
                return cantidadField;
            }
            set
            {
                cantidadField = value;
            }
        }

        /// <remarks/>
        public int unidadMedida
        {
            get
            {
                return unidadMedidaField;
            }
            set
            {
                unidadMedidaField = value;
            }
        }

        /// <remarks/>
        public decimal precioUnitario
        {
            get
            {
                return precioUnitarioField;
            }
            set
            {
                precioUnitarioField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public decimal? montoDescuento
        {
            get
            {
                return montoDescuentoField;
            }
            set
            {
                montoDescuentoField = value;
            }
        }

        /// <remarks/>
        public decimal subTotal
        {
            get
            {
                return subTotalField;
            }
            set
            {
                subTotalField = value;
            }
        }

        /// <remarks/>
        public byte codigoDetalleTransaccion
        {
            get
            {
                return codigoDetalleTransaccionField;
            }
            set
            {
                codigoDetalleTransaccionField = value;
            }
        }
    }


}
