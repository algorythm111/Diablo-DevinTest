using EM.DTO.Brokers;
using EM.DTO.Companies;
using EM.DTO.FieldLevelRestriction;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace EM.DTO.Users
{
    public enum UserProfileFeatures
    {
        ExerciseAgreementTypeSelection,
        PlanExercisePackageForTransaction,
    }

    public class UserProfileDTO
    {
        public string UserName { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int BrokerId { get; set; }
        public int ProxyCompanyId { get; set; }
        public int ProxyEquityholderId { get; set; }
        public string Suid { get; set; }
        public BasicCompanyDTO Company { get; set; }
        public string ConfigCompanyName { get; set; }
        public int CompanyCount { get; set; } // how many companies the user has access to
        public int RoleCount { get; set; } // how many roles the user has access to
        public string Version { get; set; }
        public DateTime? RefreshTimestamp { get; set; }
        public int SecurityLevel { get; set; }
        public List<string> AccessibleMenus { get; set; }
        public bool ShowClassicExperienceSwitcher { get; set; }
        public bool ShowChangePasswordLink { get; set; }
        public List<string> ReadonlyMenusForRole { get; set; }
        public string DefaultSchema { get; set; }
        public bool CertentEmployee { get; set; }
        public bool EnableSeedCapital { get; set; }
        public bool EnableTotango { get; set; }
        public int SharePrecision { get; set; }
        public BrokerPartnerDTO BrokerPartner { get; set; }
        public bool CertentSupport { get; set; }
        public bool EnableAuditUI { get; set; }
        public bool ShowPIU { get; set; }
        public bool EnableStatisticalVolatality { get; set; }
        public bool ForeignExchangeRateEnabled { get; set; }
        public bool EnhancedAccountingEnabled { get; set; }
        public bool MergingAndAcquisationEnabled { get; set; }
        public bool GrantTransfersEnabled { get; set; }
        public bool DividendProcessingNextgenEnabled { get; set; }
        public bool PreClearanceEnabled { get; set; }
        public bool EsppTradeRestrictionsEnabled { get; set; }
        public bool CapTableAnalyticsEnabled { get; set; }
        public string ExerciseAgreementType { get; set; }
        public bool UtxEnabled { get; set; }
        public bool OnBoardingEnabled { get; set; }
        public bool FasOrIrsfExpenseRewrite { get; set; }
        public bool EnableDocumentManagement { get; set; }
        public bool SetFMVWithDBJob { get; set; }
        public bool EnabledHybridModel { get; set; }
        public bool ENABLE_PERIOD_END_CLOSE { get; set; }
        public bool EnableCustomExpensingDate { get; set; }
        public bool FungibleSharePoolActivityTracking { get; set; }
        public bool EnabledTaxGroup { get; set; }
        public bool EnabledTaxRateDriver { get; set; }
        public bool EnableRetirementEligibilityRule { get; set; }
        public bool EnableEnhancedTermination { get; set; }
        public bool EnhancedFinancialModelling { get; set; }
        /// <summary>
        /// Whether or not the enhanced ISO $100K split feature is enabled.
        /// </summary>
        public bool EnableEnhancedIsoAdjustment { get; set; }
        public bool EnableBrokerFIXAwardConnection { get; set; }
        public bool EnableUseAlternateOutstandingForTransfers { get; set; }
        [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
        public List<UserProfileFeatures> EnabledFeatures { get; set; }
        public List<string> MaskingRestrictions { get; set; }
        public List<AccessRestrictionConfigurationDTO> AccessRestrictionConfigurations { get; set; }
    }
}
