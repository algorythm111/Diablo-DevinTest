using EM.DTO.Brokers;
using EM.DTO.Common;
using System;
using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class CompanyDTO : BaseDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string WebAddress { get; set; }
        public bool PubliclyTradedFlag { get; set; }

        public string President { get; set; }
        public string Secretary { get; set; }
        public string DateFormat { get; set; }
        public string Currency { get; set; }
        public int TransferAgentId { get; set; }
        public string DTCIdentifier { get; set; }
        public string CUSIP { get; set; }
        public decimal? DeuPrecision { get; set; }
        public bool UseBankingForIncremental { get; set; }
        public bool RevertSSOonTermination { get; set; }
        public bool UseAlternateOutstandingTransfers { get; set; }
        public bool CreateZeroLimitReached { get; set; }
        public bool EnableIsoSplitJob { get; set; }
        public decimal? StateOfIncorporation { get; set; }
        public string TaxId { get; set; }
        public int BrokerId { get; set; }
        public string DedicatedFixBrokerId { get; set; }
        public string FiscalYearEnd { get; set; }
        public string ReportParametersOnCsv { get; set; }
        public bool ShowParametersOnReports { get; set; }
        public bool EnableResidualCarryForward { get; set; }

        public AddressDTO CompanyAddress { get; set; }
        public ContactInfoDTO PrimaryContactInfo { get; set; }
        public ContactInfoDTO SecondaryContactInfo { get; set; }

        public CurrencySettingsDTO CurrencySettings { get; set; }
        public FtpProfileDTO FtpProfile { get; set; }
        public LabelInfoDTO GrantLabelInfo { get; set; }
        public LabelInfoDTO ParticipantLabelInfo { get; set; }
        public ExecutiveCompDisclosureInfoDTO ExecutiveCompDisclosureInfo { get; set; }
        public List<CompanyBrokerSettingsDTO> CompanyBrokers { get; set; }

        public FixSettingsDTO FixSettings { get; set; }
        public FixExerciseSettingsDTO FixExerciseSettings { get; set; }

        public ParticipantPortalConfigurationDTO ParticipantPortalConfiguration { get; set; }

        public string ClientCompanyId { get; set; }
        public DateTime? SetupPeriodEndDate { get; set; }
        public int ChannelPartnerId { get; set; }
        public bool IsProxyCompany { get; set; }
        public bool IsBamlOrFidelity { get; set; }
        public bool IsActive { get; set; }
        public bool DisplayBrokerAccountNumberOnReports { get; set; }
        public long CompanyLevelNextGrantNumber { get; set; }
    }
}
