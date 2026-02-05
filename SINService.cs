using SoapClient;
using FECodigos;
using FEOperaciones;
using FESincronizacion;
using FEAF = FEAjustesFactura;
using FECompraVenta;

namespace ElectronicBilling 
{
    public class SINService : IDisposable
    {
        private SoapClient<ServicioFacturacionCodigos> _proxyCodigos;
        private SoapClient<ServicioFacturacionOperaciones> _proxyOperaciones;
        private SoapClient<ServicioFacturacionSincronizacion> _proxySync;
        private SoapClient<FEAF.ServicioFacturacion> _proxyFacturacion;
        private SoapClient<ServicioFacturacion> _proxyCompraVenta;

        public SINService() { }

        public ServicioFacturacionCodigos GetInstanceCodigos(string sinToken, string endPointUrl)
        {
            if (_proxyCodigos == null) {
                if (sinToken == null) throw new Exception("Invalid SIN Token");
                _proxyCodigos = new SoapClient<ServicioFacturacionCodigos>(endPointUrl, sinToken);
            }
            return _proxyCodigos.Proxy;
        }

        public ServicioFacturacion GetInstanceCompraVenta(string sinToken, string endPointUrl)
        {
            if (_proxyCompraVenta == null)  {
                if (sinToken == null) throw new Exception("Invalid SIN Token");
                _proxyCompraVenta = new SoapClient<ServicioFacturacion>(endPointUrl, sinToken);
            }
            return _proxyCompraVenta.Proxy;
        }

        public ServicioFacturacionOperaciones GetInstanceOperaciones(string sinToken, string endPointUrl)
        {
            if (_proxyOperaciones == null) {
                if (sinToken == null) throw new Exception("Invalid SIN Token");
                _proxyOperaciones = new SoapClient<ServicioFacturacionOperaciones>(endPointUrl, sinToken);
            }
            return _proxyOperaciones.Proxy;
        }

        public ServicioFacturacionSincronizacion GetInstanceSincronizacion(string sinToken, string endPointUrl)
        {
            if (_proxySync == null) {
                if (sinToken == null) throw new Exception("Invalid SIN Token");
                _proxySync = new SoapClient<ServicioFacturacionSincronizacion>(endPointUrl, sinToken);
            }
            return _proxySync.Proxy;
        }

        public FEAF.ServicioFacturacion GetInstanceFacturaElectronica(string sinToken, string endPointUrl)
        {
            if (_proxyFacturacion == null) {
                if (sinToken == null) throw new Exception("Invalid SIN Token");
                _proxyFacturacion = new SoapClient<FEAF.ServicioFacturacion>(endPointUrl, sinToken);
            }
            return _proxyFacturacion.Proxy;
        }

        #region IDisposable Support
        private bool disposedValue = false; // Para detectar llamadas redundantes
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: elimine el estado administrado (objetos administrados).
                    // Free other state (managed objects).
                    try
                    {
                        if (_proxyCodigos != null)
                        {
                            // make sure we close the instance
                            // (e.g. app role)
                            _proxyCodigos.Dispose();
                        }
                        if (_proxyOperaciones != null)
                        {
                            // make sure we close the instance
                            // (e.g. app role)
                            _proxyOperaciones.Dispose();
                        }
                        if (_proxySync != null)
                        {
                            // make sure we close the instance
                            // (e.g. app role)
                            _proxySync.Dispose();
                        }
                        if (_proxyFacturacion != null)
                        {
                            // make sure we close the instance
                            // (e.g. app role)
                            _proxyFacturacion.Dispose();
                        }
                    }
                    catch
                    {
                    }
                }

                // TODO: libere los recursos no administrados (objetos no administrados) y reemplace el siguiente finalizador.
                // TODO: configure los campos grandes en nulos.
                disposedValue = true;
            }
        }

        // TODO: reemplace un finalizador solo si el anterior Dispose(bool disposing) tiene código para liberar los recursos no administrados.
        ~SINService()
        {
            // No cambie este código. Coloque el código de limpieza en el anterior Dispose(colocación de bool).
            Dispose(false);
        }

        // Este código se agrega para implementar correctamente el patrón descartable.
        public void Dispose()
        {
            // No cambie este código. Coloque el código de limpieza en el anterior Dispose(colocación de bool).
            Dispose(true);
            // TODO: quite la marca de comentario de la siguiente línea si el finalizador se ha reemplazado antes.
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}