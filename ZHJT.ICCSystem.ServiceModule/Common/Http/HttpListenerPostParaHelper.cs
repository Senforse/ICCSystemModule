using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.Log;

namespace ZHJT.ICCSystem.ServiceModule.Common.Http
{
    public class HttpListenerPostParaHelper
    {
        private readonly HttpListenerContext _request;

        public HttpListenerPostParaHelper(HttpListenerContext request)
        {
            _request = request;
        }

        public HttpListenerPostValue GetHttpListenerPostValue()
        {
            try
            {
                if (_request != null)
                {
                    return new HttpListenerPostValue(_request.Request);
                }
                return null;
            }
            catch (Exception ex)
            {
                Log4Helper.Error("GetHttpListenerPostValue", ex);
                return null;
            }
        }
    }
}
