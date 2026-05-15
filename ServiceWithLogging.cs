using System;
using System.IO;
using System.Net;
using System.Text;

namespace FEX.CL.ServicioIntegracionSAP_SGP_v2
{
    public class ServiceWithLogging : Service
    {
        public FEX.DBHelper.FEX.DBHelper.SERVIDORDB DbServer { get; set; }
        public FEX.Core.Dominio.FEXLOG LogObj { get; set; }
        public bool CreaLog { get; set; }
        public string ProcessName { get; set; }

        public ServiceWithLogging(string url) : base(url) { }

        public string LastSoapResponse { get; private set; }


        // Captura el SOAP Response
        protected override WebResponse GetWebResponse(WebRequest request)
        {
            var response = base.GetWebResponse(request);

            var originalStream = response.GetResponseStream();
            string soapResponse;

            using (var reader = new StreamReader(originalStream, Encoding.UTF8, true, 1024, leaveOpen: true))
            {
                soapResponse = reader.ReadToEnd();
            }

            // Guardamos el response en propiedad y log
            LastSoapResponse = soapResponse;

            FEX.Core.Transaccion.TRANSACCIONLOG.EscribeLOG(
                DbServer, LogObj,
                $"[SOAP Response]\n{soapResponse}",
                CreaLog, ProcessName
            );

            byte[] buffer = Encoding.UTF8.GetBytes(soapResponse);
            var memStream = new MemoryStream(buffer);

            return new CustomWebResponse(response, memStream);
        }

        // Wrapper para devolver un WebResponse válido
        private class CustomWebResponse : WebResponse
        {
            private readonly WebResponse _original;
            private readonly Stream _stream;

            public CustomWebResponse(WebResponse original, Stream stream)
            {
                _original = original;
                _stream = stream;
            }

            public override Stream GetResponseStream() => _stream;

            // Delegamos propiedades importantes al response original
            public override long ContentLength
            {
                get => _original.ContentLength;
                set => _original.ContentLength = value;
            }

            public override string ContentType
            {
                get => _original.ContentType;
                set => _original.ContentType = value;
            }

            public override WebHeaderCollection Headers => _original.Headers;

            public override Uri ResponseUri => _original.ResponseUri;

            public override bool SupportsHeaders => _original.SupportsHeaders;
        }
    }
}
