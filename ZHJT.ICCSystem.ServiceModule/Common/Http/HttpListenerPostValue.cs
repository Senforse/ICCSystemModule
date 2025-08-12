using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Common.Http
{
    public class HttpListenerPostValue
    {
        public string ContentType { get; private set; }

        public string RequestName { get; private set; }

        public string DataString { get; private set; }

        public string HostAddress { get; private set; }

        public string HostName { get; private set; }

        public string HttpMethod { get; private set; }

        public HttpListenerPostValue(HttpListenerRequest request)
        {
            Stream inputStream = request.InputStream;
            Encoding uTF = Encoding.UTF8;
            StreamReader streamReader = new StreamReader(inputStream, uTF);
            string contentType = string.Empty;
            if (request.ContentType != null)
            {
                contentType = request.ContentType;
            }
            ContentType = contentType;
            RequestName = request.RawUrl.Replace("/", "");
            DataString = streamReader.ReadToEnd();
            HostAddress = request.UserHostAddress;
            HostName = request.UserHostName;
            HttpMethod = request.HttpMethod;
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine();
            stringBuilder.AppendLine("ContentType:" + ContentType);
            stringBuilder.AppendLine("RequestName:" + RequestName);
            stringBuilder.AppendLine("HostAddress:" + HostAddress);
            stringBuilder.AppendLine("HostName:" + HostName);
            stringBuilder.AppendLine("HttpMethod:" + HttpMethod);
            stringBuilder.AppendLine("DataString:" + DataString);
            return stringBuilder.ToString();
        }
    }
}
