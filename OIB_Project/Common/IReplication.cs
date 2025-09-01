using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    [ServiceContract]
    public interface IReplication
    {
        [OperationContract]
        bool ReplicateBlacklistData(List<string> ports, List<string> ips, List<string> protocols);

        [OperationContract]
        bool ReplicateServiceHosts(Dictionary<string, string> hostInfo);

        [OperationContract]
        bool IsAlive();

        [OperationContract]
        bool SyncData(ReplicationData data);
    }
}
