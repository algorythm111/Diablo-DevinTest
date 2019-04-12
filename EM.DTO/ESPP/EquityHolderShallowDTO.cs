using EM.DTO.Equityholders;
using System;

namespace EM.DTO.ESPP
{
    public class EquityHolderShallowDTO
    {
        public int    Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string EquityHolderCode { get; set; }
        public string OwnerName { get; set; }
        public string NickName { get; set; }
        public string TaxID { get; set; }
        public string EmailAddress { get; set; }
        public string ReferenceField { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public string TransferAgentAccountNumber { get; set; }
        public string Comments { get; set; }
        public int    UserId { get; set; }
        public int    CompanyId { get; set; }

        public EquityHolderDTO ConvertToEquityHolderDTO()
        {
            var equityHolderDTO = new EquityHolderDTO();
            equityHolderDTO.Id = this.Id;
            equityHolderDTO.FirstName = this.FirstName;
            equityHolderDTO.MiddleName = this.MiddleName;
            equityHolderDTO.LastName = this.LastName;
            equityHolderDTO.DisplayName = this.DisplayName;
            equityHolderDTO.EquityHolderCode = this.EquityHolderCode;
            equityHolderDTO.OwnerName = this.OwnerName;
            equityHolderDTO.NickName = this.NickName;
            equityHolderDTO.TaxID = this.TaxID;
            equityHolderDTO.EmailAddress = this.EmailAddress;
            equityHolderDTO.ReferenceField = this.ReferenceField;
            equityHolderDTO.DateOfBirth = this.DateOfBirth;
            equityHolderDTO.RetirementEligibilityDate = this.RetirementEligibilityDate;
            equityHolderDTO.TransferAgentAccountNumber = this.TransferAgentAccountNumber;
            equityHolderDTO.Comments = this.Comments;
            equityHolderDTO.UserId = this.UserId;
            equityHolderDTO.CompanyId = this.CompanyId;
            return equityHolderDTO; 
       }
    }
}
