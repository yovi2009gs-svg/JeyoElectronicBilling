using CommonHelp.Helpers;
using System.Net;
using System.Reflection;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;

namespace SoapClient
{
    public class SoapClient<IClientChannel> :IDisposable
    {
        private BasicHttpBinding _basicHttpBinding;
        public EndpointAddress _endpointAddress;
        private ChannelFactory<IClientChannel> _factory;
        private IClientChannel _serviceProxy;
        private string _userName;
        private string _password;
        private string _token;
        private bool _isMessageSecurity;
        private SecurityProtocolType _securityProtocol;

        public SoapClient(string endPointAddress, TimeSpan timeOut, SecurityProtocolType securityProtocol)
        {
            _endpointAddress = new EndpointAddress(new Uri(endPointAddress));
            _basicHttpBinding = endPointAddress.StartsWith("https") ? new BasicHttpBinding(BasicHttpSecurityMode.Transport) : new BasicHttpBinding(BasicHttpSecurityMode.None);
            _basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;

            _basicHttpBinding.CloseTimeout = timeOut;
            _basicHttpBinding.SendTimeout = timeOut;
            _basicHttpBinding.OpenTimeout = timeOut;
            _basicHttpBinding.ReceiveTimeout = timeOut;
            _basicHttpBinding.MaxReceivedMessageSize = int.MaxValue;
            _securityProtocol = securityProtocol;
        }

        public SoapClient(string endPointAddress, string token, TimeSpan timeOut, SecurityProtocolType securityProtocol = SecurityProtocolType.Tls) : this(endPointAddress, timeOut, securityProtocol)
        {
            this._token = token;
        }

        public SoapClient(string endPointAddress, string token, SecurityProtocolType securityProtocol = SecurityProtocolType.Tls) : this(endPointAddress, token, new TimeSpan(0, 3, 00), securityProtocol)
        {
        }

        private IClientChannel InitializeProxy()
        {

            if (_isMessageSecurity)
            {
                ConstructorInfo c = typeof(IClientChannel).GetConstructor(new[] { typeof(Binding), typeof(EndpointAddress) });
                if (c == null)
                    throw new InvalidOperationException(string.Format("A constructor for type '{0},{1}' was not found.", typeof(Binding), typeof(EndpointAddress)));
                IClientChannel instance = (IClientChannel)c.Invoke(new object[] { _basicHttpBinding, _endpointAddress });
                var clientCredentials = Misc.GetValue<ClientCredentials>(instance, "ClientCredentials");
                clientCredentials.UserName.UserName = _userName;
                clientCredentials.UserName.Password = _password;
                return instance;
            }
            else
            {
                _factory = new ChannelFactory<IClientChannel>(_basicHttpBinding, _endpointAddress);
                if (!string.IsNullOrEmpty(_userName) && !string.IsNullOrEmpty(_password))
                {
                    _factory.Credentials.UserName.UserName = _userName;
                    _factory.Credentials.UserName.Password = _password;
                }
                if (_token != null)
                {
                    _factory.Endpoint.EndpointBehaviors.Add(new SecurityEndpointBehavior($"TokenApi {_token}"));
                }

                return (IClientChannel)_factory.CreateChannel();
            }

        }

        public IClientChannel Proxy
        {
            get
            {
                if (_serviceProxy == null)
                {
                    System.Net.ServicePointManager.SecurityProtocol = _securityProtocol;
                    _serviceProxy = InitializeProxy();
                }
                return _serviceProxy;
            }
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
                        if (_serviceProxy != null)
                        {
                            // make sure we close the instance
                            // (e.g. app role)
                            ((ICommunicationObject)_serviceProxy).Close();
                        }
                        if (_factory != null)
                        {
                            _factory.Close();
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
        ~SoapClient()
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
