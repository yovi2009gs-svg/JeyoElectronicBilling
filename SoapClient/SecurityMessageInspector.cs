using System.ServiceModel.Channels;
using System.ServiceModel;
using System.ServiceModel.Dispatcher;

namespace SoapClient
{
    public class SecurityMessageInspector : IClientMessageInspector
    {
        readonly string _authToken;

        public SecurityMessageInspector(string authToken)
        {
            _authToken = authToken;
        }

        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            var reqMsgProperty = new HttpRequestMessageProperty();
            reqMsgProperty.Headers.Add("apikey", _authToken);
            request.Properties[HttpRequestMessageProperty.Name] = reqMsgProperty;
            return null;
        }

        public void AfterReceiveReply(ref Message reply, object correlationState)
        { }
    }
}
