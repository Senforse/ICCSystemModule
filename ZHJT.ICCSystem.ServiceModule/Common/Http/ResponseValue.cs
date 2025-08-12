using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Common.Http
{
    public class ResponseValue
    {
        private readonly Dictionary<string, string> _resultDict;

        public bool IsError
        {
            get
            {
                return !_resultDict["code"].Equals("100");
            }
            set
            {
                _resultDict["code"] = (value ? "101" : "100");
            }
        }

        public string Message
        {
            get
            {
                return _resultDict["message"];
            }
            set
            {
                _resultDict["message"] = value;
            }
        }

        public string Result
        {
            get
            {
                return _resultDict["result"];
            }
            set
            {
                _resultDict["result"] = value;
            }
        }

        public ResponseValue()
        {
            _resultDict = new Dictionary<string, string>
        {
            { "code", "100" },
            { "message", "" },
            { "result", "" }
        };
        }

        public void SetResult(object result)
        {
            _resultDict["result"] = JsonConvert.SerializeObject(result);
        }

        public T GetResult<T>()
        {
            return JsonConvert.DeserializeObject<T>(_resultDict["result"]);
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(_resultDict);
        }
    }
}
