using EM.DTO.Awards;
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

        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string FirstName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.MiddleName)]
        public string MiddleName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.LastName)]
        public string LastName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.OwnerName)]
        public string OwnerName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.NickName)]
        public string NickName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TaxID)]
        public string TaxID { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Email)]
        public string EmailAddress { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ReferenceField)]
        public string ReferenceField { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.BirthDate)]
        public DateTime? DateOfBirth { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantRetEligibilityDate)]
        public DateTime? ParticipantRetEligibilityDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.RetirementEligibilityDate)]
        public DateTime? RetirementEligibilityDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TransferAgentAccount)]
        public string TransferAgentAccountNumber { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Comments)]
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
        public AddressDTO MobilityAddress { get; set; }
        public ParticipantAdvisorDTO ParticipantAdvisor { get; set; }
        public EquityHolderInfoDTO EquityHolderInfo { get; set; }
        public EquityHolderCompanyInfoDTO EquityHolderCompanyInfo { get; set; }
        public List<TaxWithholdingDTO> TaxWithholdings { get; set; }
        public List<CompensationEntryDTO> CompensationHistory { get; set; }
        public List<EquityHolderBeneficiaryDTO> Beneficiaries { get; set; }
        public List<TerminationOverrideDTO> TerminationOverrides { get; set; }

        public DateTime AsOfDate { get; set; }

        public EquityHolderBrokerDataDTO EquityHolderBrokerData { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public string AccActivationSetting { get; set; }

        public string CompensationSourceCurrency { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.TaxationRetirementEligibilityDate)]
        public DateTime? TaxationREDate { get; set; }

        public IList<EquityHolderAttributeMappingDto> EquityHolderAttributes { get; set; }
        public EquityHolderDTO()
        {
            ResidentialAddress = new AddressDTO { AddressType = "Residential" };
            BusinessAddress = new AddressDTO { AddressType = "Work" };
            MobilityAddress = new AddressDTO { AddressType = "Mobility" };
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
