using System;

namespace ElectronicBilling.Models.SinModels
{
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot(Namespace = "", IsNullable = false)]
    public class facturaElectronicaCompraVenta
    {
        [System.Xml.Serialization.XmlAttribute(AttributeName = "schemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string schemaLocation { get; set; }
        private facturaElectronicaCompraVentaCabecera cabeceraField;

        private facturaElectronicaCompraVentaDetalle[] detalleField;



        /// <remarks/>
        public facturaElectronicaCompraVentaCabecera cabecera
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
        public facturaElectronicaCompraVentaDetalle[] detalle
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

    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class facturaElectronicaCompraVentaCabecera
    {

        private long nitEmisorField;

        private string razonSocialEmisorField;

        private string municipioField;

        private string telefonoField;

        private long numeroFacturaField;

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

        private int codigoMetodoPagoField;

        private long? numeroTarjetaField;

        private decimal montoTotalField;

        private decimal montoTotalSujetoIvaField;

        private decimal? montoGiftCardField;

        private decimal? descuentoAdicionalField;
        private int? codigoExcepcionField;
        private string cafcField;
        private int codigoMonedaField;

        private decimal tipoCambioField;

        private decimal montoTotalMonedaField;

        private string leyendaField;

        private string usuarioField;

        private byte codigoDocumentoSectorField;

        /// <remarks/>
        /// 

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
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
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
            get { return new DateTime(fechaEmisionField.Ticks).ToString("o").Substring(0, 23); }
            set { fechaEmisionField = DateTime.Parse(value); }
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
        public int codigoMetodoPago
        {
            get
            {
                return codigoMetodoPagoField;
            }
            set
            {
                codigoMetodoPagoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public long? numeroTarjeta
        {
            get
            {
                return numeroTarjetaField;
            }
            set
            {
                numeroTarjetaField = value;
            }
        }

        /// <remarks/>
        public decimal montoTotal
        {
            get
            {
                return Math.Round(montoTotalField, 2);
            }
            set
            {
                montoTotalField = value;
            }
        }

        /// <remarks/>
        public decimal montoTotalSujetoIva
        {
            get
            {
                return Math.Round(montoTotalSujetoIvaField, 2);
            }
            set
            {
                montoTotalSujetoIvaField = value;
            }
        }

        public int codigoMoneda
        {
            get
            {
                return codigoMonedaField;
            }
            set
            {
                codigoMonedaField = value;
            }
        }

        /// <remarks/>
        public decimal tipoCambio
        {
            get
            {
                return tipoCambioField;
            }
            set
            {
                tipoCambioField = value;
            }
        }

        /// <remarks/>
        public decimal montoTotalMoneda
        {
            get
            {
                return Math.Round(montoTotalMonedaField, 2);
            }
            set
            {
                montoTotalMonedaField = value;
            }
        }

        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public decimal? montoGiftCard
        {
            get { return !montoGiftCardField.HasValue ? montoGiftCardField : Math.Round(montoGiftCardField.Value, 2); }
            set { montoGiftCardField = value; }
        }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public decimal? descuentoAdicional
        {
            get { return !descuentoAdicionalField.HasValue ? descuentoAdicionalField : Math.Round(descuentoAdicionalField.Value, 2); }
            set { descuentoAdicionalField = value; }

        }

        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public int? codigoExcepcion
        {
            get { return codigoExcepcionField; }
            set { codigoExcepcionField = value; }
        }

        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public string cafc
        {
            get { return cafcField; }
            set { cafcField = value; }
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

    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class facturaElectronicaCompraVentaDetalle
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

        private string numeroSerieField;

        private string numeroImeiField;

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
                return Math.Round(precioUnitarioField, 2);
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
                return !montoDescuentoField.HasValue ? montoDescuentoField : Math.Round(montoDescuentoField.Value, 2);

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
                return Math.Round(subTotalField, 2);
            }
            set
            {
                subTotalField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public string numeroSerie
        {
            get
            {
                return numeroSerieField;
            }
            set
            {
                numeroSerieField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public string numeroImei
        {
            get
            {
                return numeroImeiField;
            }
            set
            {
                numeroImeiField = value;
            }
        }
    }
}
