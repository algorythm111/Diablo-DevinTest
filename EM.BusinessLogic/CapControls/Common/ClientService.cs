using System;
namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable]
    public class ClientService
    {
        public ClientService(int clientID, int serviceID, ServiceAction action, string clientName, string serviceName)
        {
            ClientID = clientID;
            ServiceID = serviceID;
            Action = action;
            ClientName = clientName;
            ServiceName = serviceName;
        }
        public int ClientID { get; set; }
        public int ServiceID { get; set; }
        public ServiceAction Action { get; set; }
        public string ClientName { get; set; }
        public string ServiceName { get; set; }
    }
    public enum ServiceAction
    {
        Add,
        Remove
    }
}