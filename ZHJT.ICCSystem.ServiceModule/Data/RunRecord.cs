using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace ZHJT.ICCSystem.ServiceModule.Data
{

    [Serializable]
    [DataContract(Namespace = "HXDataContract")]
    public class RunRecord
    {
        private DateTime _serverDateTime = DateTime.FromOADate(-53688.0);

        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public ushort Code { get; set; }

        [DataMember]
        public ushort RecordSourceType { get; set; }

        [DataMember]
        public DateTime ServerDateTime
        {
            get
            {
                return _serverDateTime;
            }
            set
            {
                _serverDateTime = value;
            }
        }

        [DataMember]
        public string OptDateString { get; set; }

        [DataMember]
        public string Optor { get; set; }

        [DataMember]
        public string OptData { get; set; }

        [DataMember]
        public int DeviceId { get; set; }

        [DataMember]
        public string LotNo { get; set; }

        [DataMember]
        public int Index { get; set; }

        public override string ToString()
        {
            return OptDateString + " " + Code + " " + OptData;
        }
    }
}
