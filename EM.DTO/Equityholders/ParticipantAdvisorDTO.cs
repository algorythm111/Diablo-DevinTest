using System;

namespace EM.DTO.Equityholders
{
    public class ParticipantAdvisorDTO
    {
        public bool AccountActive { get; set; }
        public string AccountAssociationCode { get; set; }
        public string AccountNumber { get; set; }
        public string AccountTypeCode { get; set; }
        public int? AdvisorId { get; set; }
        public int BrokerId { get; set; }
        public int Id { get; set; }
        public bool OnlineTradingAgreementOnFile { get; set; }
        public bool SloaOnFile { get; set; }
        public bool W8OnFile { get; set; }
        public bool W9OnFile { get; set; }

        public DateTime dateOpened { get; set; }

        public DateTime dateClosed { get; set; }
        public string wireRoutingNumber { get; set; }
        public string defaultFixBroker { get; set; }
    }
}
