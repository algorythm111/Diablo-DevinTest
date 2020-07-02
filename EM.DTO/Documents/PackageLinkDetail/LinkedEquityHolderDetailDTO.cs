using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class EquityHolderDetailLinkDetailDTO
    {
        public int EntityId { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
        public LinkedEquityHolderDetailDTO EquityHolder { get; set; }
    }
    public class LinkedEquityHolderDetailDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string EquityHolderCode { get; set; }
        public string EmailAddress { get; set; }

        public LinkedEquityHolderCompanyInfoDTO EquityHolderCompanyInfo { get; set; }
    }

    public class LinkedEquityHolderCompanyInfoDTO
    {
        public string Relationship { get; set; }
        public string Status { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
    }
}
