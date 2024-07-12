using EM.DTO.Common;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.Taxes;
using System;
using System.Collections.Generic;

namespace EM.DTO.Equityholders
{
    public class EquityHolderDTO
    {
        public int Id { get; set; }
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
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public bool ValidBrokerageAccount { get; set; }
        public bool PreClearanceRequired { get; set; }
        public bool HasLongShareLot { get; set; }

        #region Participant-level Long Shares restrictions

        public bool ProhibitEsppLongShares { get; set; }
        public bool ProhibitOptionLongShares { get; set; }
        public bool ProhibitRsLongShares { get; set; }

        #endregion

        public AddressDTO ResidentialAddress { get; set; }
        public AddressDTO BusinessAddress { get; set; }
        public ParticipantAdvisorDTO ParticipantAdvisor { get; set; }
        public EquityHolderInfoDTO EquityHolderInfo { get; set; }
        public EquityHolderCompanyInfoDTO EquityHolderCompanyInfo { get; set; }
        public List<TaxWithholdingDTO> TaxWithholdings { get; set; }
        public List<CompensationEntryDTO> CompensationHistory { get; set; }
        public List<EquityHolderBeneficiaryDTO> Beneficiaries { get; set; }

        public DateTime AsOfDate { get; set; }

        public EquityHolderBrokerDataDTO EquityHolderBrokerData { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public string AccActivationSetting { get; set; }
        public string CompensationSourceCurrency { get; set; }
        public DateTime? TaxationREDate { get; set; }

        public IList<EquityHolderAttributeMappingDto> EquityHolderAttributes { get; set; }
        public EquityHolderDTO()
        {
            ResidentialAddress = new AddressDTO { AddressType = "Residential" };
            BusinessAddress = new AddressDTO { AddressType = "Work" };
            EquityHolderInfo = new EquityHolderInfoDTO();
            EquityHolderCompanyInfo = new EquityHolderCompanyInfoDTO();
            TaxWithholdings = new List<TaxWithholdingDTO>();
            CompensationHistory = new List<CompensationEntryDTO>();
            ParticipantAdvisor = new ParticipantAdvisorDTO();
            Beneficiaries = new List<EquityHolderBeneficiaryDTO>();
            EquityHolderAttributes = new List<EquityHolderAttributeMappingDto>();
        }
    }
}
