using System;
using System.Collections.Generic;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Companies
{
    public class Company : BaseEntity, IFuncClass
    {
        #region new Company
        public Company()
        {
            CompanyAddress = new Address();
            PrimaryContactInfo = new ContactInfo();
            SecondaryContactInfo = new ContactInfo();
            FtpProfile = new FtpProfile();
            ExecutiveCompDisclosureInfo = new ExecutiveCompDisclosureInfo();
            CompanyBrokers = new List<CompanyBrokerSettings>();
            FixSettings = new FixSettings();
            FixExerciseSettings = new FixExerciseSettings();
            ParticipantPortalConfiguration = new ParticipantPortalConfiguration();
        }

        public string CompanyName { get; set; }
        public string WebAddress { get; set; }
        public bool PubliclyTradedFlag { get; set; }

        public string President { get; set; }
        public string Secretary { get; set; }
        public DateFormatEnum DateFormat { get; set; }
        public string Currency { get; set; }
        public int TransferAgentId { get; set; }
        public string DTCIdentifier { get; set; }
        public string CUSIP { get; set; }
        public decimal? StateOfIncorporation { get; set; }
        public bool UseBankingForIncremental { get; set; }
        public bool RevertSSOonTermination { get; set; }
        public bool UseAlternateOutstandingTransfers { get; set; }
        public bool CreateZeroLimitReached { get; set; }
        public bool EnableIsoSplitJob { get; set; }

        public string TaxId { get; set; }
        public int BrokerId { get; set; }
        public int DedicatedFixBrokerId { get; set; }
        public string FiscalYearEnd { get; set; }
        public string ReportParametersOnCsv { get; set; }
        public bool ShowParametersOnReports { get; set; }
        public bool EnableResidualCarryForward { get; set; }

        public Address CompanyAddress { get; set; }
        public ContactInfo PrimaryContactInfo { get; set; }
        public ContactInfo SecondaryContactInfo { get; set; }

        public CurrencySettings CurrencySettings { get; set; }
        public FtpProfile FtpProfile { get; set; }
        public LabelInfo GrantLabelInfo { get; set; }
        public LabelInfo ParticipantLabelInfo { get; set; }
        public ExecutiveCompDisclosureInfo ExecutiveCompDisclosureInfo { get; set; }
        public List<CompanyBrokerSettings> CompanyBrokers { get; set; }

        public FixSettings FixSettings { get; set; }
        public FixExerciseSettings FixExerciseSettings { get; set; }

        public ParticipantPortalConfiguration ParticipantPortalConfiguration { get; set; }
        
        // meta-data
        public string ClientCompanyId { get; set; }
        public DateTime? SetupPeriodEndDate { get; set; }
        public int ChannelPartnerId { get; set; }
        public bool IsProxyCompany { get; set; }
        public int ParticipantPortalChoice { get; set; } 
        public bool HasBoxApiKey { get; set; }
        public bool IsActive { get; set; }
        public List<string> ConnectorTypes { get; set; }
        public bool LegacyHRPC { get; set; }
        public bool ShowBrokerJurisdiction { get; set; }
        public int  DeuPrecision { get; set; }
        public string HideEquityholderCode { get; set; }
        public bool IsCapTableAnalyticsCompany { get; set; }
        public bool IsBamlOrFidelity { get; set; }

        public bool ShowChat { get; set; }
        public int NetsuiteInternalId { get; set; }
        public string HideInteractive { get; set; }
        public string HideInteractiveV1 { get; set; }

        public bool EnablePGV { get; set; }

        public bool EnableLongShares { get; set; }

        public bool DisplayBrokerAccountNumberOnReports { get; set; }

        public bool EsppReleaseDateLabelFlag { get; set; }
        public bool CompLevelGrantNumGenFlag { get; set; }
        public long CompanyLevelNextGrantNumber { get; set; }

        #endregion

        [Trace]
        public ValidationResult Validate(ICompanyValidationRepository repo)
        {
            var validator = new CompanyValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
        
    }
}
