using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using ZHJT.ICCSystem.Base.Log;

namespace ZHJT.ICCSystem.ServiceModule.Common.Http
{
    public class HttpServic
    {
        public delegate string OnGetResponseDataHandle(HttpListenerPostValue sender);

        public static string HostAddress = "+";

        private readonly HttpListener _httpPostRequest = new HttpListener();

        private bool _isRun = true;

        private Timer _checkTimer = new Timer();

        public event OnGetResponseDataHandle OnGetResponse;

        public HttpServic(int port)
        {
            _httpPostRequest.Prefixes.Add($"http://{HostAddress}:{port}/");
            StartListenning();
        }

        public HttpServic(int port, string name)
        {
            _httpPostRequest.Prefixes.Add($"http://{HostAddress}:{port}/{name}/");
            StartListenning();
        }

        private void StartListenning()
        {
            try
            {
                _httpPostRequest.Start();
                _httpPostRequest.BeginGetContext(HttpPostRequestHandle, _httpPostRequest);
                _checkTimer.Elapsed += _checkTimer_Elapsed;
                _checkTimer.Interval = 10000.0;
                _checkTimer.Start();
            }
            catch (Exception ex)
            {
                Log4Helper.Error("HttpServer启动失败", ex);
            }
        }

        private void _checkTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (!_httpPostRequest.IsListening)
            {
                Log4Helper.Debug("http服务异常重启");
                _httpPostRequest.Start();
            }
        }

        private void HttpPostRequestHandle(IAsyncResult result)
        {
            try
            {
                HttpListener httpListener = (HttpListener)result.AsyncState;
                if (!_isRun || !httpListener.IsListening)
                {
                    return;
                }
                HttpListenerContext httpListenerContext = httpListener.EndGetContext(result);
                httpListener.BeginGetContext(HttpPostRequestHandle, httpListener);
                HttpListenerPostValue httpListenerPostValue = new HttpListenerPostParaHelper(httpListenerContext).GetHttpListenerPostValue();
                byte[] array = null;
                if (httpListenerPostValue != null && this.OnGetResponse != null)
                {
                    array = Encoding.UTF8.GetBytes(this.OnGetResponse(httpListenerPostValue));
                }
                if (array != null)
                {
                    try
                    {
                        httpListenerContext.Response.StatusCode = 200;
                        httpListenerContext.Response.ContentType = "application/json";
                        httpListenerContext.Response.ContentLength64 = array.Length;
                        Stream outputStream = httpListenerContext.Response.OutputStream;
                        outputStream.Write(array, 0, array.Length);
                        outputStream.Close();
                        return;
                    }
                    catch (Exception ex)
                    {
                        Log4Helper.Error("WriteBuffer", ex);
                        return;
                    }
                }
                try
                {
                    httpListenerContext.Response.Close();
                }
                catch (Exception ex2)
                {
                    Log4Helper.Error("ResponseClose", ex2);
                }
            }
            catch (Exception ex3)
            {
                Log4Helper.Error("HttpPostRequestHandle", ex3);
            }
        }

        public void StopWork()
        {
            _isRun = false;
            _checkTimer.Stop();
            _httpPostRequest.Stop();
        }
    }
}
