using CommonHelp.Helpers;

namespace ElectronicBilling.ViewModels.DTOs
{
    public class ZippedInvoiceDTO : IHasDocumentProperties
    {
        private string _signedDocument;
        private string _name;

        public long Id { get; set; }
        public string SignedDocument
        {
            get { return _signedDocument; }
            set { _signedDocument = value; }
        }
        public byte[] Content
        {
            get { return CompressHelper.Unzip(CryptographyHelper.ComputeBytesFromBase64(_signedDocument)); }
        }

        public string XMLContent
        {
            get { return CryptographyHelper.ComputeStringFromBytesUTF8(Content); }
        }
        public string Name
        {
            get { return _name + ".xml"; }
            set { _name = value; }
        }
    }
}
