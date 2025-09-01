using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    [DataContract]
    public class ReplicationData
    {
        [DataMember]
        public List<string> Ports { get; set; } = new List<string>();

        [DataMember]
        public List<string> IPs { get; set; } = new List<string>();

        [DataMember]
        public List<string> Protocols { get; set; } = new List<string>();

        [DataMember]
        public Dictionary<string, string> ServiceHosts { get; set; } = new Dictionary<string, string>();

        [DataMember]
        public long Timestamp { get; set; }
    }
}
