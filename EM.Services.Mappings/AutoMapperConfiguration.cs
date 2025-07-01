using AutoMapper;
using Datadog.Trace.Annotations;
using EM.Services.Mappings.FromDTO;
using EM.Services.Mappings.FromDTO.Accounting;
using EM.Services.Mappings.FromDTO.Analytics;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Brokers;
using EM.Services.Mappings.FromDTO.BulkAccountingUpdate;
using EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides;
using EM.Services.Mappings.FromDTO.Common;
using EM.Services.Mappings.FromDTO.Communications;
using EM.Services.Mappings.FromDTO.Companies;
using EM.Services.Mappings.FromDTO.Connectors;
using EM.Services.Mappings.FromDTO.CustomImports;
using EM.Services.Mappings.FromDTO.Dividend;
using EM.Services.Mappings.FromDTO.EquityHolderAttribute;
using EM.Services.Mappings.FromDTO.Equityholders;
using EM.Services.Mappings.FromDTO.ESPP;
using EM.Services.Mappings.FromDTO.ESPPProvider;
using EM.Services.Mappings.FromDTO.FieldLevelRestriction;
using EM.Services.Mappings.FromDTO.FxRates;
using EM.Services.Mappings.FromDTO.GrantAttribute;
using EM.Services.Mappings.FromDTO.Home;
using EM.Services.Mappings.FromDTO.LongShares;
using EM.Services.Mappings.FromDTO.Lookup;
using EM.Services.Mappings.FromDTO.Notifications;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Services.Mappings.FromDTO.ReportRestriction;
using EM.Services.Mappings.FromDTO.Reports;
using EM.Services.Mappings.FromDTO.Securities;
using EM.Services.Mappings.FromDTO.Taxes;
using EM.Services.Mappings.FromDTO.Termination;
using EM.Services.Mappings.FromDTO.TransactionAttribute;
using EM.Services.Mappings.FromDTO.Transactions;
using EM.Services.Mappings.FromDTO.Users;
using EM.Services.Mappings.FromDTO.Workflow;
using EM.Services.Mappings.ToDTO;
using EM.Services.Mappings.ToDTO.Accounting;
using EM.Services.Mappings.ToDTO.Accounting.Enums;
using EM.Services.Mappings.ToDTO.Analytics;
using EM.Services.Mappings.ToDTO.Analytics.Enums;
using EM.Services.Mappings.ToDTO.Audits;
using EM.Services.Mappings.ToDTO.Awards;
using EM.Services.Mappings.ToDTO.Awards.Enums;
using EM.Services.Mappings.ToDTO.Brokers;
using EM.Services.Mappings.ToDTO.Brokers.Enums;
using EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override;
using EM.Services.Mappings.ToDTO.CapControls;
using EM.Services.Mappings.ToDTO.Common;
using EM.Services.Mappings.ToDTO.Common.Enums;
using EM.Services.Mappings.ToDTO.Communications;
using EM.Services.Mappings.ToDTO.Companies;
using EM.Services.Mappings.ToDTO.Companies.Enums;
using EM.Services.Mappings.ToDTO.Connectors;
using EM.Services.Mappings.ToDTO.Connectors.Enums;
using EM.Services.Mappings.ToDTO.CustomImports;
using EM.Services.Mappings.ToDTO.Dividend;
using EM.Services.Mappings.ToDTO.EquityHolderAttribute;
using EM.Services.Mappings.ToDTO.Equityholders;
using EM.Services.Mappings.ToDTO.Equityholders.Enums;
using EM.Services.Mappings.ToDTO.ESPP;
using EM.Services.Mappings.ToDTO.ESPP.Enums;
using EM.Services.Mappings.ToDTO.ESPPProvider;
using EM.Services.Mappings.ToDTO.FieldLevelRestrictionFilter;
using EM.Services.Mappings.ToDTO.FxRates;
using EM.Services.Mappings.ToDTO.GrantAttribute;
using EM.Services.Mappings.ToDTO.Home;
using EM.Services.Mappings.ToDTO.Home.Enum;
using EM.Services.Mappings.ToDTO.Integrations;
using EM.Services.Mappings.ToDTO.Integrations.Enums;
using EM.Services.Mappings.ToDTO.InvestorView;
using EM.Services.Mappings.ToDTO.LongShares;
using EM.Services.Mappings.ToDTO.Lookup;
using EM.Services.Mappings.ToDTO.Menu;
using EM.Services.Mappings.ToDTO.Merge.Enums;
using EM.Services.Mappings.ToDTO.Notifications;
using EM.Services.Mappings.ToDTO.PartnerIntegration;
using EM.Services.Mappings.ToDTO.Plans;
using EM.Services.Mappings.ToDTO.Plans.Enums;
using EM.Services.Mappings.ToDTO.Preclearance;
using EM.Services.Mappings.ToDTO.ReportRestriction;
using EM.Services.Mappings.ToDTO.Reports;
using EM.Services.Mappings.ToDTO.Reports.Enums;
using EM.Services.Mappings.ToDTO.Section16;
using EM.Services.Mappings.ToDTO.Securities;
using EM.Services.Mappings.ToDTO.Securities.Enums;
using EM.Services.Mappings.ToDTO.Taxes;
using EM.Services.Mappings.ToDTO.Taxes.Enums;
using EM.Services.Mappings.ToDTO.Termination;
using EM.Services.Mappings.ToDTO.TransactionAttribute;
using EM.Services.Mappings.ToDTO.Transactions;
using EM.Services.Mappings.ToDTO.Transasctions;
using EM.Services.Mappings.ToDTO.Transasctions.Enums;
using EM.Services.Mappings.ToDTO.Users;
using EM.Services.Mappings.ToDTO.Workflow;
using EM.Services.Mappings.ToDTO.Workflow.Enums;
using ToBulkForfeitureRateOverrideDTOProfile = EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override.ToForfeitureRateOverrideDTOProfile;
using ToAwardForfeitureRateOverrideDTOProfile = EM.Services.Mappings.ToDTO.Awards.ToForfeitureRateOverrideDTOProfile;
using FromBulkForfeitureRateOverrideDTOProfile = EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides.FromForfeitureRateOverrideCreateDTOProfile;
using FromAwardForfeitureRateOverrideDTOProfile = EM.Services.Mappings.FromDTO.Awards.FromForfeitureRateOverrideDTOProfile;
using EM.Services.Mappings.ToDTO.PourOver;
using EM.Services.Mappings.FromDTO.PourOver;

namespace EM.Services.Mappings
{
    /// <summary>
    /// Global automapper configuration
    /// </summary>
    public static class AutoMapperConfiguration
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext(typeof(AutoMapperConfiguration));

        /// <summary>
        /// Call this on app start
        /// </summary>
        [Trace]
        public static void Configure()
        {
            log.Information("AutoMapper is initializing...");

            Mapper.Initialize(config =>
            {
                //
                // wire up BO to DTO maps
                //

                //Fx rates
                config.AddProfile(new ToFxRateViewResultDTOProfile());

                // analytics
                config.AddProfile(new ToCarveOutBasisDTOProfile());
                config.AddProfile(new ToPayoutBasisDTOProfile());
                config.AddProfile(new ToEquityDetailDTOProfile());
                config.AddProfile(new ToManagementCarveOutDTOProfile());
                config.AddProfile(new ToOutcomeScenarioDTOProfile());
                config.AddProfile(new ToDTO.Analytics.ToProposedSeriesDTOProfile());
                config.AddProfile(new ToScenarioAdjustmentDTOProfile());
                config.AddProfile(new ToCarveOutAllocationDTOProfile());
                config.AddProfile(new ToWaterfallAnalysisOptionsDTOProfile());
                config.AddProfile(new ToOutcomeScenarioOptionsDTOProfile());
                config.AddProfile(new ToProposedSeriesTypeDTOProfile());
                config.AddProfile(new ToPIUExitReportDTOProfile());
                config.AddProfile(new ToPIUExitDataRowDTOProfile());

                // accounting
                config.AddProfile(new ToFiscalPeriodDTOProfile());
                config.AddProfile(new ToAccountingOptionsDTOProfile());
                config.AddProfile(new ToForfeiturePercentageDTOProfile());
                config.AddProfile(new ToDividendRateDTOProfile());
                config.AddProfile(new ToAccountingSetupDTOProfile());
                config.AddProfile(new ToAPICPoolCalculationMethodEnumDTOProfile());
                config.AddProfile(new ToDTAReversalCalculationEnumDTOProfile());
                config.AddProfile(new ToFiscalPeriodFrequencyEnumDTOProfile());
                config.AddProfile(new ToPre123RForfeitureMethodEnumDTOProfile());
                config.AddProfile(new ToPreAdoptionExpenseMethodEnumDTOProfile());
                config.AddProfile(new ToTransitionMethodEnumDTOProfile());
                config.AddProfile(new ToPricingTermExpectedLifeDTOProfile());
                config.AddProfile(new ToAnalyticsPerformanceFactorDTOProfile());
                config.AddProfile(new ToEVFPerformanceFactorDTOProfile());
                config.AddProfile(new ToExpectedPerformanceFactorDTOProfile());
                config.AddProfile(new ToPerformanceFlagDTOProfile());
                config.AddProfile(new ToPeerGroupProfileDTOProfile());
                config.AddProfile(new ToPeerGroupVolatilityDTOProfile());
                config.AddProfile(new ToVolatilityCalculationFrequencyEnumDTOProfile());
                config.AddProfile(new ToPeerGroupCalcTickerDTOProfile());
                config.AddProfile(new ToPerformanceFlagTypeEnumDTOProfile());
                config.AddProfile(new ToStatisticalVolatilityRatePricingDetailsDTOProfile());
                config.AddProfile(new ToPeerGroupTickerPriceDTOProfile());
                config.AddProfile(new ToExerciseMarketValueDTOProfile());
                config.AddProfile(new ToCountryRuleDTOProfile());
                config.AddProfile(new ToLegalEntityDTOProfile());
                config.AddProfile(new ToPeriodEndCloseDtoProfile());
                config.AddProfile(new ToLockDownDtoProfile());

                // audits
                config.AddProfile(new FromAuditJoinInfoDTOProfile());
                config.AddProfile(new FromAuditParamDTOProfile());

                // brokers
                config.AddProfile(new ToBrokerDTOProfile());
                config.AddProfile(new ToAdvisorDTOProfile());
                config.AddProfile(new ToCompanyBrokerSettingsDTOProfile());
                config.AddProfile(new ToScheduleDTOProfile());
                config.AddProfile(new ToBrokerPartnerDTOProfile());
                config.AddProfile(new ToCompanyBrokerTierScheduleDTOProfile());

                // connector
                config.AddProfile(new ToTransferJobDTOProfile());
                config.AddProfile(new ToConnectorCompanyBrokerProfileDTOProfile());
                config.AddProfile(new ToConnectorCompanyIssuerProfileDTOProfile());
                config.AddProfile(new ToConnectorDataFilterDTOProfile());
                config.AddProfile(new ToTransferJobErrorProfile());
                config.AddProfile(new ToExportFileDefinitionDTOProfile());
                config.AddProfile(new ToTransferTypeEnumDTOProfile());
                config.AddProfile(new ToTransferStatusEnumDTOProfile());
                config.AddProfile(new ToConnectorFilterTypeEnumDTOProfile());
                config.AddProfile(new ToConnectorFilterCategoryEnumDTOProfile());
                config.AddProfile(new ToConnectorTypeEnumDTOProfile());
                config.AddProfile(new ToConnectorFileDTOProfile());
                config.AddProfile(new ToFilterConfigurationDTO());
                config.AddProfile(new ToConnectorRelationshipDTOProfile());
                config.AddProfile(new ToConnectorCompanyFileDTOProfile());
                config.AddProfile(new ToTransferErrorRowsDTOProfile());
                config.AddProfile(new ToManualHoldExportOptionDTOProfile());


                // common
                config.AddProfile(new ToDateSensitivePrimitiveDTOProfile());
                config.AddProfile(new ToEquityholderDTOProfile());
                config.AddProfile(new ToFtpProfileDTOProfile());
                config.AddProfile(new ToContactInfoDTOProfile());
                config.AddProfile(new ToEquityHolderBulkUpdateDTOProfile());
                config.AddProfile(new ToCommonDateTypeEnumDTOProfile());

                // custom imports
                config.AddProfile(new ToCustomImportLayoutDTOProfile());

                // communications
                config.AddProfile(new ToDocumentDTOProfile());
                config.AddProfile(new ToDocumentCategoryDTOProfile());
                config.AddProfile(new ToDocumentLinkDTOProfile());
                config.AddProfile(new ToGrantPackageCodeOptionDTOProfile());
                config.AddProfile(new ToGrantPackageAwardCountDTOProfile());
                config.AddProfile(new ToGrantPackageDTOProfile());
                config.AddProfile(new ToNotificationCenterOptionDTOProfile());
                config.AddProfile(new ToWorkflowItemDTOProfile());
                config.AddProfile(new ToNotificationDTOProfile());
                config.AddProfile(new ToNotificationPreferenceDTOProfile());
                config.AddProfile(new ToGrantPackageResponseDTOProfile());
                config.AddProfile(new ToActivationNoticeOptionsDTOProfile());
                config.AddProfile(new ToActivationNoticeTypeDTOProfile());
                config.AddProfile(new ToActivationNoticeTypeTemplateDTOProfile());
                config.AddProfile(new ToActivationNoticeRecipientsDTOProfile());
                config.AddProfile(new ToAutomatedNotificationConfigurationDTOProfile());
                config.AddProfile(new ToNotificationStatusDTOProfile());
                config.AddProfile(new ToNotificationTemplateDTOProfile());
                config.AddProfile(new ToMergeTagInfoDTOProfile());

                // companies 
                config.AddProfile(new ToDateFormatEnumDTOProfile());
                config.AddProfile(new ToEstimatedValueMethodEnumDTOProfile());
                config.AddProfile(new ToFeeDescriptionEnumDTOProfile());
                config.AddProfile(new ToFixTickerSymbolEnumDTOProfile());
                config.AddProfile(new ToMarketPriceDTOProfile());
                config.AddProfile(new ToTreasuryStockAcctMethodEnumDTOProfile());
                config.AddProfile(new ToCompanyDTOProfile());
                config.AddProfile(new ToExerciseRuleDTOProfile());
                config.AddProfile(new ToCompanyTransactionFeesDTOProfile());
                config.AddProfile(new ToExecutiveCompDisclosureInfoDTOProfile());
                config.AddProfile(new ToLegacyPortalOptionsDTOProfile());
                config.AddProfile(new ToParticipantPortalConfigurationDTOProfile());
                config.AddProfile(new ToParticipantTaxLocationDTOProfile());
                config.AddProfile(new ToBasicCompanyDTOProfile());
                config.AddProfile(new ToCompanyOptionsDTOProfile());
                config.AddProfile(new ToDashboardSettingsDTOProfile());
                config.AddProfile(new ToFixExerciseSettingsDTOProfile());
                config.AddProfile(new ToFixSettingsDTOProfile());
                config.AddProfile(new ToOtherSettingsDTOProfile());
                config.AddProfile(new ToStatementsSettingsDTOProfile());
                config.AddProfile(new ToTabsSettingsDTOProfile());
                config.AddProfile(new ToPortfolioColumnsSettingsDTOProfile());
                config.AddProfile(new ToPortfolioPageSettingsDTOProfile());
                config.AddProfile(new ToCompanyExtendedShallowDTOProfile());
                config.AddProfile(new ToLabelInfoDTOProfile());
                config.AddProfile(new ToCompanyQualifierDTOProfile());
                config.AddProfile(new ToParticipantPortalSettingsDTOProfile());
                config.AddProfile(new ToEsppColumnsSettingsDTOProfile());
                config.AddProfile(new ToDecimalizationSettingsDTOProfile());
                config.AddProfile(new ToEquityHolderSliceDTOProfile());
                config.AddProfile(new ToCompanyContactDTOProfile());
                config.AddProfile(new ToCurrencyInfoDTOProfile());
                config.AddProfile(new ToCurrencySettingsDTOProfile());

                //capcontrols
                config.AddProfile(new ToOutcomeScenarioReportResultDTOProfile());
                config.AddProfile(new ToBreakPointDTOProfile());
                config.AddProfile(new ToCapTableInfoDTOProfile());
                config.AddProfile(new ToOutcomeScenarioForReportsDTOProfile());
                config.AddProfile(new ToDTO.CapControls.ToProposedSeriesDTOProfile());
                config.AddProfile(new ToOutcomeScenarioCarveOutDTOProfile());
                config.AddProfile(new ToAdjustmentDTOProfile());
                config.AddProfile(new ToCarveoutRangeDTOProfile());
                config.AddProfile(new ToCarveOutAdjustmentDTOProfile());

                // dividends
                config.AddProfile(new ToDividendDTOProfile());
                config.AddProfile(new ToDividendTransactionDTOProfile());
                config.AddProfile(new ToDEUDTOProfile());
                config.AddProfile(new ToDividendAndDeuDTOProfile());
                config.AddProfile(new ToDEVestingScheduleDetailsDTOProfile());
                config.AddProfile(new ToDEVestingSegmentDTOProfile());
                config.AddProfile(new ToCancellationSegmentDTOProfile());
                config.AddProfile(new ToDeuCancellationDTOProfile());
                config.AddProfile(new ToDEUTransferVestingScheduleDTOProfile());

                // espp
                config.AddProfile(new ToESPPContributionDTOProfile());
                config.AddProfile(new ToESPPContributionTypeDTOProfile());
                config.AddProfile(new ToESPPDataDTOProfile());
                config.AddProfile(new ToESPPDispositionDTOProfile());
                config.AddProfile(new ToESPPDispositionPurchaseLotDTOProfile());
                config.AddProfile(new ToESPPDispositionShallowDTOProfile());
                config.AddProfile(new ToESPPDispositionTypeEnumDTOProfile());
                config.AddProfile(new ToESPPElectionDTOProfile());
                config.AddProfile(new ToESPPElectionSourceEnumDTOProfile());
                config.AddProfile(new ToESPPElectionStatusEnumDTOProfile());
                config.AddProfile(new ToESPPEligibilityDTOProfile());
                config.AddProfile(new ToESPPEligibilityShallowDTOProfile());
                config.AddProfile(new ToESPPEligibilityStatusEnumDTOProfile());
                config.AddProfile(new ToESPPEmployeeEnrollmentShallowDTOProfile());
                config.AddProfile(new ToESPPEmployeeTransactionShallowDTOProfile());
                config.AddProfile(new ToESPPEmployeeTransactionTypeDTOProfile());
                config.AddProfile(new ToESPPEligibilityExerciseTaxTreatmentEnumDTOProfile());
                config.AddProfile(new ToESPPEligibilityRelationshipToCompanyEnumDTOProfile());
                config.AddProfile(new ToESPPEnrollmentDTOProfile());
                config.AddProfile(new ToESPPEnrollmentElectionTypeEnumPTOProfile());
                config.AddProfile(new ToESPPEnrollmentPeriodDTOProfile());
                config.AddProfile(new ToESPPEquityholderPayrollDataDTOProfile());
                config.AddProfile(new ToESPPEquityholderPayrollDataShallowDTOProfile());
                config.AddProfile(new ToESPPFMVTypeEnumDTOProfile());
                config.AddProfile(new ToESPPForfeitureExpPercentDTOProfile());
                config.AddProfile(new ToESPPForfeitureOptionsDTOProfile());
                config.AddProfile(new ToESPPFractionRefundEnumDTOProfile());
                config.AddProfile(new ToESPPLookupCategoriesDTOProfile());
                config.AddProfile(new ToESPPLookupDTOProfile());
                config.AddProfile(new ToESPPOfferingPeriodDTOProfile());
                config.AddProfile(new ToESPPOfferingPeriodElectionSettingsDTOProfile());
                config.AddProfile(new ToESPPOfferingPeriodPurchaseContributionsDTOProfile());
                config.AddProfile(new ToESPPOfferingPeriodShallowDTOProfile());
                config.AddProfile(new ToESPPForfeitureOptionsDTOProfile());
                config.AddProfile(new ToESPPEligibilityOptionsDTOProfile());
                config.AddProfile(new ToESPPDispositionPurchaseLotDTOProfile());
                config.AddProfile(new ToESPPEmployeeTransactionTypeDTOProfile());
                config.AddProfile(new ToESPPContributionTypeDTOProfile());
                config.AddProfile(new ToESPPContributionDTOProfile());
                config.AddProfile(new ToESPPEligibilityDTOProfile());
                config.AddProfile(new ToESPPElectionDTOProfile());
                config.AddProfile(new ToESPPElectionStatusEnumDTOProfile());
                config.AddProfile(new ToESPPElectionSourceEnumDTOProfile());
                config.AddProfile(new ToESPPParticipantPortalConfigDTOProfile());
                config.AddProfile(new ToESPPPayPeriodFrequencyEnumDTOProfile());
                config.AddProfile(new ToESPPPayrollElectionShallowDTOProfile());
                config.AddProfile(new ToESPPPlanAccountingEnumDTOProfile());
                config.AddProfile(new ToESPPPlanBlackScholesCalcTypeEnumDTOProfile());
                config.AddProfile(new ToESPPPlanDTOProfile());
                config.AddProfile(new ToESPPPlanShallowDTOProfile());
                config.AddProfile(new ToESPPPlanFMVClosedMarketRuleEnumDTOProfile());
                config.AddProfile(new ToESPPPlanFMVDayRuleEnumDTOProfile());
                config.AddProfile(new ToESPPPlanFMVDefinitionDTOProfile());
                config.AddProfile(new ToESPPPlanGrantDateDefinitionEnumDTOProfile());
                config.AddProfile(new ToESPPPlanMidCycleDecreaseEnumDTOProfile());
                config.AddProfile(new ToESPPPlanMidCycleIncreaseEnumDTOProfile());
                config.AddProfile(new ToESPPPlanMidCycleChangeEnumDTOProfile());
                config.AddProfile(new ToESPPPlanReserveDTOProfile());
                config.AddProfile(new ToESPPPurchaseDTOProfile());
                config.AddProfile(new ToESPPPurchaseShallowDTOProfile());
                config.AddProfile(new ToESPPPurchasePeriodDTOProfile());
                config.AddProfile(new ToESPPSaleRestrictionDTOProfile());
                config.AddProfile(new ToESPPPurchasePeriodShallowDTOProfile());
                config.AddProfile(new ToESPPPurchasePriceBasisEnumDTOProfile());
                config.AddProfile(new ToESPPLookupCategoriesDTOProfile());
                config.AddProfile(new ToESPPLookupDTOProfile());
                config.AddProfile(new ToESPPForfeitureOptionsDTOProfile());
                config.AddProfile(new ToESPPEligibilityOptionsDTOProfile());
                config.AddProfile(new ToESPPEquityholderPayrollDataDTOProfile());
                config.AddProfile(new ToESPPSimplePlanDTOProfile());
                config.AddProfile(new ToESPPVolatilityRateDTOProfile());
                config.AddProfile(new ToESPPTransactionsMoneyAmountDTOProfile());
                config.AddProfile(new ToPrimitiveDTOProfile());

                // espp provider
                config.AddProfile(new ToESPPProviderDTOProfile());
                config.AddProfile(new ToESPPTransferFileDTOProfile());
                config.AddProfile(new ToESPPTransferStatusEventDTOProfile());

                //fieldlevel restrictionsfilter
                config.AddProfile(new ToParentAttributeCategoryDTOProfile());
                config.AddProfile(new ToPartciapantAttributeCategoryDTOProfile());
                config.AddProfile(new ToStatictAttributeCategoryDTOProfile());
                config.AddProfile(new ToStatictAttributeCategoryValuesDTOProfile());
                config.AddProfile(new ToParticipantAttributeValuesDTOProfile());
                config.AddProfile(new FromFieldLevelRestrictionFilterDTOProfile());
                config.AddProfile(new FromFieldLevelRestrictionFilterParAttributesDTOProfile());
                config.AddProfile(new FromFieldLevelRestrictionFilterFieldValuesDTOProfile());
                config.AddProfile(new ToFieldLevelFiltersDTOProfile());
                config.AddProfile(new ToFieldLevelRestrictionFilterDTOProfile());
                config.AddProfile(new ToFieldLevelRestrictionFilterParAttributesDTOProfile());
                config.AddProfile(new ToFieldLevelRestrictionFilterFieldValuesDTOProfile());



                // awards
                config.AddProfile(new ToBulkAccountingDTOProfile());
                config.AddProfile(new ToBaseAwardDTOProfile());
                config.AddProfile(new ToStockOptionDTOProfile());
                config.AddProfile(new ToPerformanceStockOptionDTOProfile());
                config.AddProfile(new ToRestrictedAwardDTOProfile());
                config.AddProfile(new ToPerformanceRestrictedAwardDTOProfile());
                config.AddProfile(new ToDividendEquivalentConfigurationDTOProfile());
                config.AddProfile(new ToExpenseOverrideDTOProfile());
                config.AddProfile(new ToAwardForfeitureRateOverrideDTOProfile());
                config.AddProfile(new ToServicePeriodOverrideDTOProfile());
                config.AddProfile(new ToPlanProvisionOverrideDTOProfile());
                config.AddProfile(new ToOptionFairValueOverrideDTOProfile());
                config.AddProfile(new ToPerformanceMetricSegmentDTOProfile());
                config.AddProfile(new ToPerformanceCycleSegmentDTOProfile());
                config.AddProfile(new ToAwardProcessingDefaultDTOProfile());
                config.AddProfile(new ToAwardFairValueOverrideDTOProfile());
                config.AddProfile(new ToTerminationOverrideDTOProfile());
                config.AddProfile(new ToAwardOptionsDTOProfile());
                config.AddProfile(new ToAwardPlanDTOProfile());
                config.AddProfile(new ToISODisqualifyingDispositionDTOProfile());
                config.AddProfile(new ToCPSUBDTOProfile());
                config.AddProfile(new ToCPSUMDTOProfile());
                config.AddProfile(new ToCRSUDTOProfile());
                config.AddProfile(new ToCSARDTOProfile());
                config.AddProfile(new ToISODTOProfile());
                config.AddProfile(new ToNQSODTOProfile());
                config.AddProfile(new ToPNQDTOProfile());
                config.AddProfile(new ToPSSBDTOProfile());
                config.AddProfile(new ToPSSMDTOProfile());
                config.AddProfile(new ToPSUBDTOProfile());
                config.AddProfile(new ToPSUMDTOProfile());
                config.AddProfile(new ToRSADTOProfile());
                config.AddProfile(new ToRSPDTOProfile());
                config.AddProfile(new ToRSUDTOProfile());
                config.AddProfile(new ToSSARDTOProfile());
                config.AddProfile(new ToPIUDTOProfile());
                config.AddProfile(new ToPPIUDTOProfile());
                config.AddProfile(new ToStockOptionCancellationDTOProfile());
                config.AddProfile(new ToRestrictedAwardCancellationDTOProfile());
                config.AddProfile(new ToRestrictedAwardRepurchaseDTOProfile());
                config.AddProfile(new ToDividendEquivalentDTOProfile());
                config.AddProfile(new ToVestingScheduleDTOProfile());
                config.AddProfile(new ToVestingScheduleSegmentDTOProfile());
                config.AddProfile(new ToVestingTemplateSegmentDTOProfile());
                config.AddProfile(new ToVestingTemplateDTOProfile());
                config.AddProfile(new ToAwardPaymentMethodEnumDTOProfile());
                config.AddProfile(new ToAwardTypeEnumDTOProfile());
                config.AddProfile(new ToDividendEquivalentTypeEnumDTOProfile());
                config.AddProfile(new ToDividendEquivalentVestingMethodEnumDTOProfile());
                config.AddProfile(new ToShareElectionMethodEnumDTOProfile());
                config.AddProfile(new ToElectionMethodEnumDTOProfile());
                config.AddProfile(new ToEmployeeAwardAccountingMethodEnumDTOProfile());
                config.AddProfile(new ToGrantActionStatusEnumDTOProfile());
                config.AddProfile(new ToSpecialInstructionsEnumDTOProfile());
                config.AddProfile(new ToAwardSuspensionTypeEnumDTOProfile());
                config.AddProfile(new ToGrantStatusEnumDTOProfile());
                config.AddProfile(new ToPerformanceTypeEnumDTOProfile());
                config.AddProfile(new ToPerformanceAwardTypeEnumDTOProfile());
                config.AddProfile(new ToDispositionSourceEnumDTOProfile());
                config.AddProfile(new ToVestFrequencyEnumDTOProfile());
                config.AddProfile(new ToCancellationReasonEnumDTOProfile());
                config.AddProfile(new ToExpenseTreatmentEnumDTOProfile());
                config.AddProfile(new ToForfeitureMethodEnumDTOProfile());
                config.AddProfile(new ToPerformanceTypeEnumDTOProfile());
                config.AddProfile(new ToPerformanceCycleParameterDTOProfile());
                config.AddProfile(new ToVestingTemplateOptionDTOProfile());
                config.AddProfile(new ToProcessedBankingEventDTOProfile());
                config.AddProfile(new ToProcessedBankingTrueUpEventDTOProfile());
                config.AddProfile(new ToGeneralCodesDTOProfile());
                config.AddProfile(new ToBrokerDataDTOProfile());
                config.AddProfile(new ToTransferDataDTOProfile());
                config.AddProfile(new ToEquityHolderOptionDTOProfile());
                config.AddProfile(new ToEquityHolderRSGrantDTOProfile());
                config.AddProfile(new ToEquityHolderESPPPurchaseDTOProfile());
                config.AddProfile(new ToEquityHolderLongShareDTOProfile());
                config.AddProfile(new ToProfitInterestDTOProfile());
                config.AddProfile(new ToPerformanceProfitInterestDTOProfile());
                config.AddProfile(new ToPreclearanceRequestDTO());
                config.AddProfile(new ToCurrencyInputDTOProfile());
                config.AddProfile(new ToPerformanceCycleDTOProfile());
                config.AddProfile(new ToPerformanceMetricDTOProfile());
                config.AddProfile(new ToCustomExpensingDateDTOProfile());
                config.AddProfile(new ToMobilityTaxItemDTOProfile());
                config.AddProfile(new ToTerminationDetailDTOProfile());
                config.AddProfile(new FromTerminationDetailDTOProfile());

                config.AddProfile(new ToComplexTerminationActionEnumDTOProfile());
                config.AddProfile(new FromComplexTerminationActionEnumDTOProfile());


                // Bulk Accounting Update
                config.AddProfile(new ToBulkExpenseOverrideDTOProfile());
                config.AddProfile(new ToBulkGrantInfoDTOProfile());
                config.AddProfile(new ToServicePeriodDTOProfile());
                config.AddProfile(new ToServicePeriodGetDTOProfile());
                config.AddProfile(new FromServicePeriodDTOProfile());
                config.AddProfile(new ToCancellationExpenseTreatmentDTOProfile());
                config.AddProfile(new ToBulkForfeitureRateOverrideDTOProfile());
                config.AddProfile(new ToFairValueDTOProfile());

                // users
                config.AddProfile(new ToMenuDTOProfile());
                config.AddProfile(new ToRoleDTOProfile());
                config.AddProfile(new ToUserDTOProfile());
                config.AddProfile(new ToFederationMapDTOProfile());
                config.AddProfile(new ToProxyEquityHolderDTOProfile());
                config.AddProfile(new ToCompanyDTOProfile());
                config.AddProfile(new ToUserSessionDTOProfile());
                config.AddProfile(new ToUserSessionUIDetailDTOProfile());
                config.AddProfile(new ToUserMessageDTOProfile());
                config.AddProfile(new ToMenuSearchResultDTOProfile());
                config.AddProfile(new ToSiteSessionConfigDTOProfile());

                // equityholders
                config.AddProfile(new ToAddressDTOProfile());
                config.AddProfile(new ToEquityHolderInfoDTOProfile());
                config.AddProfile(new ToEquityHolderCompanyInfoDTOProfile());
                config.AddProfile(new ToParticipantGroupDTOProfile());
                config.AddProfile(new ToEquityHolderOptionsDTOProfile());
                config.AddProfile(new ToEquityHolderStatusEnumProfile());
                config.AddProfile(new ToEquityHolderRelationshipEnumProfile());
                config.AddProfile(new ToCompensationEntryDTOProfile());
                config.AddProfile(new ToEquityholderStatementHeaderDTOProfile());
                config.AddProfile(new ToUserCodesDTOProfile());
                config.AddProfile(new ToEquityHolderBrokerDataDTOProfile());
                config.AddProfile(new ToEquityHolderDataShallowDTOProfile());
                config.AddProfile(new ToParticipantAdvisorDTOProfile());
                config.AddProfile(new ToTaxDistributionEntryDTOProfile());
                config.AddProfile(new ToEquityHolderGroupDTOProfile());
                config.AddProfile(new ToEquityHolderGroupMemberDTOProfile());
                config.AddProfile(new ToEquityHolderBeneficiaryDTOProfile());

                // securities
                config.AddProfile(new ToStockSplitDTOProfile());
                config.AddProfile(new ToAuthorizedSharesDTOProfile());
                config.AddProfile(new ToMarketPriceDTOProfile());
                config.AddProfile(new ToBlackoutPeriodDTOProfile());
                config.AddProfile(new ToSecurityDTOProfile());
                config.AddProfile(new ToSecurityTransactionDTOProfile());
                config.AddProfile(new ToStockExchangeDTOProfile());
                config.AddProfile(new ToSecurityTypeEnumDTOProfile());
                config.AddProfile(new ToVolatilityRateDTOProfile());
                config.AddProfile(new ToIssueStatusEnumDTOProfile());
                config.AddProfile(new ToIssueTypeEnumDTOProfile());
                config.AddProfile(new ToSecurityOptionsDTOProfile());
                config.AddProfile(new ToSecurityScheduleDTOProfile());
                config.AddProfile(new ToBlackoutAssignmentDTOProfile());
                config.AddProfile(new ToBlackoutTransactionTypeEnumDTOProfile());

                // convertible securities / seed capital
                config.AddProfile(new ToSeedCapitalDtoProfile());
                config.AddProfile(new ToSeedCapitalOptionsDtoProfile());
                config.AddProfile(new ToAccrualDaysTypeProfile());
                config.AddProfile(new ToFractionalPayoutMethodTypeProfile());
                config.AddProfile(new ToInterestCalculationFrequencyTypeProfile());
                config.AddProfile(new ToInterestPaymentMethodTypeProfile());
                config.AddProfile(new ToInterestRateDtoProfile());
                config.AddProfile(new ToInterestRateScheduleDtoProfile());
                config.AddProfile(new ToSeedCapitalIssuanceDtoProfile());
                config.AddProfile(new ToSeedCapitalSecurityTransactionDTOProfile());
                config.AddProfile(new ToSeedCapitalSecurityTransactionWithOptionsDTOProfile());
                config.AddProfile(new ToSeedCapitalConversionDtoProfile());
                config.AddProfile(new ToSeedCapitalPaymentDtoProfile());

                // plans
                config.AddProfile(new ToExercisePaymentShareElectionConfigurationDTOProfile());
                config.AddProfile(new ToFairMarketValueDefinitionDTOProfile());
                config.AddProfile(new ToFairMarketValueTypeDTOProfile());
                config.AddProfile(new ToGrantNamingRuleDTOProfile());
                config.AddProfile(new ToReserveSharesParameterDTOProfile());
                config.AddProfile(new ToPlanProvisionDTOProfile());
                config.AddProfile(new ToReleaseTermDTOProfile());
                config.AddProfile(new ToRoundingRuleDefinitionDTOProfile());
                config.AddProfile(new ToStockIncentivePlanDTOProfile());
                config.AddProfile(new ToAwardTerminationConfigurationDTOProfile());
                config.AddProfile(new ToTerminationConfigurationDTOProfile());
                config.AddProfile(new ToReserveSharesDTOProfile());
                config.AddProfile(new ToTaxElectionTextDTOProfile());
                config.AddProfile(new ToPricingModelEnumDTOProfile());
                config.AddProfile(new ToExchangeClosedRuleEnumDTOProfile());
                config.AddProfile(new ToExpenseAllocationEnumDTOProfile());
                config.AddProfile(new ToFairMarketValueCategoryEnumDTOProfile());
                config.AddProfile(new ToGrantActionSetupEnumDTOProfile());
                config.AddProfile(new ToGrantDateMarketPriceTypeEnumDTOProfile());
                config.AddProfile(new ToGrantLifeModelEnumDTOProfile());
                config.AddProfile(new ToGrantNumberLevelEnumDTOProfile());
                config.AddProfile(new ToExpenseStartTypeDTOProfile());
                config.AddProfile(new ToPriceDayEnumDTOProfile());
                config.AddProfile(new ToReleaseTermTypeEnumDTOProfile());
                config.AddProfile(new ToRoundingCategoryEnumDTOProfile());
                config.AddProfile(new ToRoundingResidualTreatmentEnumDTOProfile());
                config.AddProfile(new ToRoundingRuleEnumDTOProfile());
                config.AddProfile(new ToRSTaxPaymentMethodTimingEnumDTOProfile());
                config.AddProfile(new ToStraightLineExpensingMethodEnumDTOProfile());
                config.AddProfile(new ToTerminationActionEnumDTOProfile());
                config.AddProfile(new ToTerminationTypeEnumDTOProfile());
                config.AddProfile(new ToPiuVestingTypeEnumDTOProfile());
                config.AddProfile(new ToPiuDistributionMethodEnumDTO());
                config.AddProfile(new ToPiuDistributionAccountingMethodEnumDTOProfile());
                config.AddProfile(new ToPiuDistributionAccountingTypeEnumDTOProfile());

                // reports

                config.AddProfile(new ToReportDTOProfile());
                config.AddProfile(new ToReportDetailsDTOProfile());
                config.AddProfile(new ToReportFilterDTOProfile());
                config.AddProfile(new ToReportFilterGraphDTOProfile());
                config.AddProfile(new ToReportFilterItemDTOProfile());
                config.AddProfile(new ToReportAudienceDTOProfile());
                config.AddProfile(new ToReportOptionsDTOProfile());
                config.AddProfile(new ToReportCriteriaDTOProfile());
                config.AddProfile(new ToReportFrequencyDTOProfile());
                config.AddProfile(new ToScheduleFrequencyEnumDTOProfile());
                config.AddProfile(new ToReportSourceEnumDTOProfile());
                config.AddProfile(new ToFilterTypeEnumDTOProfile());
                config.AddProfile(new ToReportSubcategoryDTOProfile());
                config.AddProfile(new ToBatchReportQueueEntryDTOProfile());
                config.AddProfile(new ToBatchReportDTOProfile());
                config.AddProfile(new ToBatchReportJobDTOProfile());
                config.AddProfile(new ToBatchReportScheduleDTOProfile());
                config.AddProfile(new ToBatchReportEntryDTOProfile());
                config.AddProfile(new ToSubmitBatchOptionsDTOProfile());
                config.AddProfile(new ToExternalUserFlagEnumDTOProfile());
                config.AddProfile(new ToFtpFlagEnumDTOProfile());
                config.AddProfile(new ToIntervalEnumDTOProfile());
                config.AddProfile(new ToStateEnumDTOProfile());
                config.AddProfile(new ToBatchScheduleEventDTOProfile());
                config.AddProfile(new ToScheduleBatchOptionsDTOProfile());
                config.AddProfile(new ToSimpleReportDTOProfile());
                config.AddProfile(new ToInteractiveDataDTOProfile());
                config.AddProfile(new ToInteractiveReportDTOProfile());
                config.AddProfile(new ToInteractiveReportResultDTOProfile());
                config.AddProfile(new ToReportColumnInformationDTOProfile());
                config.AddProfile(new ToReportResultDTOProfile());
                config.AddProfile(new ToFormReportDataDTOProfile());
                config.AddProfile(new ToFormReportDTOProfile());
                config.AddProfile(new ToFormReportGraphDTOProfile());
                config.AddProfile(new ToFormReportFilterDTOProfile());
                config.AddProfile(new ToReportParameterDTOProfile());
                config.AddProfile(new ToReportPoolingResultDTOProfile());
                config.AddProfile(new ToInteractiveReportDTOProfile());
                config.AddProfile(new ToInteractiveReportResultDTOProfile());
                config.AddProfile(new ToLogiReportDTOProfile());
                config.AddProfile(new ToReportCategoryDTOProfile());

                // Report Restriction
                config.AddProfile(new ToReportRestrictonEntitiesDTOProfile());
                config.AddProfile(new ToReportRestrictionCategoryDTOProfile());
                config.AddProfile(new ToUserRestrictionResponseDTOProfile());

                //cap table analytics
                config.AddProfile(new ToCapTableInfoDTOProfile());
                config.AddProfile(new ToTransferDataResultDTOProfile());
                config.AddProfile(new ToDownloadDataResultDTOProfile());
                config.AddProfile(new ToSharesNotSentDTOProfile());
                config.AddProfile(new ToCommonOwnershipDTOProfile());
                config.AddProfile(new ToCommonSeriesDTOProfile());
                config.AddProfile(new ToInvestorDataObjectDTOProfile());
                config.AddProfile(new ToOptionPlanExerciseDTOProfile());
                config.AddProfile(new ToOptionPlanOwnershipDTOProfile());
                config.AddProfile(new ToOptionPlanSeriesDTOProfile());
                config.AddProfile(new ToPreferredConvertibleSeriesDTOProfile());
                config.AddProfile(new ToPreferredNonConvertibleSeriesDTOProfile());
                config.AddProfile(new ToPreferredOwnershipDTOProfile());
                config.AddProfile(new ToVestingSchedulesObjectDataDTOProfile());
                config.AddProfile(new ToWarrantPlanExerciseDTOProfile());
                config.AddProfile(new ToWarrantPlanOwnershipDTOProfile());
                config.AddProfile(new ToWarrantPlanSeriesDTOProfile());

                // workflow
                config.AddProfile(new ToImportDataDTOProfile());
                config.AddProfile(new ToImportDataRowDTOProfile());
                config.AddProfile(new ToImportRunLogDTOProfile());
                config.AddProfile(new ToImportErrorDTOProfile());
                config.AddProfile(new ToJobPriorityEnumDTOProfile());
                config.AddProfile(new ToImportErrorTypeEnumDTOProfile());
                config.AddProfile(new ToImportStatusLogDTOProfile());

                // taxes
                config.AddProfile(new ToTaxPaymentConfigurationDTOProfile());
                config.AddProfile(new ToTaxEntityDTOProfile());
                config.AddProfile(new ToTaxPaymentMethodEnumDTOProfile());
                config.AddProfile(new ToTaxWithholdingDTOProfile());
                config.AddProfile(new ToTaxItemDTOProfile());
                config.AddProfile(new ToTaxEntityRateDTOProfile());
                config.AddProfile(new ToTaxEventTypeEnumProfile());
                config.AddProfile(new ToTaxableEventDTOProfile());
                config.AddProfile(new ToTaxItemRateDTOProfile());
                config.AddProfile(new ToTaxItemTransactionsDTOProfile());
                config.AddProfile(new ToExerciseTaxItemDTOProfile());

                // transactions
                config.AddProfile(new ToOptionExerciseDTOProfile());
                config.AddProfile(new ToTransferDetailsDTOProfile());
                config.AddProfile(new ToChildTransferDetailsDTOProfile());
                config.AddProfile(new ToOrderDTOProfile());
                config.AddProfile(new ToExerciseSubmissionDTOProfile());
                config.AddProfile(new ToExerciseStatusEnumDTOProfile());
                config.AddProfile(new ToTransactionTypeEnumDTOProfile());
                config.AddProfile(new ToOrderTypeEnumDtoProfile());
                config.AddProfile(new ToOrderStatusEnumDTOProfile());
                config.AddProfile(new ToOrderActionTypeEnumDTOProfile());
                config.AddProfile(new ToOrderCancellationReasonEnumDTOProfile());
                config.AddProfile(new ToCommissionBasisEnumDTOProfile());
                config.AddProfile(new ToStockSwapMethodEnumDTOProfile());
                config.AddProfile(new ToInterimAwardDTOProfile());
                config.AddProfile(new ToAwardTempTaxableEventDTOProfile());
                config.AddProfile(new ToAwardTempSecurityIssueDTOProfile());
                config.AddProfile(new ToAwardTempRsuDeferralDTOProfile());
                config.AddProfile(new ToAwardTempDataDTOProfile());
                config.AddProfile(new ToProcessInterimAwardDTOProfile());
                config.AddProfile(new ToProcessAwardOptionsDTOProfile());
                config.AddProfile(new ToExerciseCancellationReasonEnumDTOProfile());
                config.AddProfile(new ToInterimPerformanceAwardDTOProfile());
                config.AddProfile(new ToProcessInterimPerformanceAwardDTOProfile());
                config.AddProfile(new ToProcessPerformanceAwardOptionsDTOProfile());
                config.AddProfile(new ToGrantTempOptionNumDTOProfile());
                config.AddProfile(new ToGrantTempPerformanceOptionDTOProfile());
                config.AddProfile(new ToPerformanceAwardTempDataDTOProfile());
                config.AddProfile(new ToRestrictedStockEventDTOProfile());
                config.AddProfile(new ToPiuRepurchaseEventDTOProfile());
                config.AddProfile(new ToWarrantDTOProfile());
                config.AddProfile(new ToPendingExerciseApprovalDTOProfile());
                config.AddProfile(new ToSecurityTransferDTOProfile());
                config.AddProfile(new ToProcessEventsFiltersDTOProfile());
                config.AddProfile(new ToFixOrderDTOProfile());
                config.AddProfile(new ToExerciseAndEventDTOProfile());
                config.AddProfile(new ToProcessPerfAwardFiltersDTOProfile());
                config.AddProfile(new ToLongSharesLotDTOProfile());
                config.AddProfile(new ToLongSharesLotDetailDTOProfile());
                config.AddProfile(new ToLongSharesTransactionDTOProfile());
                config.AddProfile(new ToTaLetterDTOProfile());
                config.AddProfile(new ToTaLetterLogDTOProfile());

                //user accounts
                config.AddProfile(new ToUserAccountDTOProfile());
                config.AddProfile(new ToUserAccountOptionsDTOProfile());

                // section 16
                config.AddProfile(new ToSection16EventDTOProfile());

                //lookup
                config.AddProfile(new ToLookupCategoryDTOProfile());
                config.AddProfile(new ToLookupValueDTOProfile());
                config.AddProfile(new ToLookupCategoryValueDTOProfile());
                config.AddProfile(new ToLookupStateDTOProfile());
                config.AddProfile(new ToLookupOptionsDTOProfile());
                config.AddProfile(new ToLookupExchangeRateDetailDTOProfile());
                config.AddProfile(new ToLookupExchangeRateDTOProfile());
                config.AddProfile(new ToLookupExchangeRateDateDTOProfile());

                //lookup - exchange rates
                config.AddProfile(new ToExchangeRateOptionsDTOProfile());

                // integrations
                config.AddProfile(new ToIntegrationStatusEnumDTOProfile());
                config.AddProfile(new ToIntegrationTypeEnumDTOProfile());
                config.AddProfile(new ToIssuerIntegrationTransferStatusErrorDTOProfile());
                config.AddProfile(new ToIssuerIntegrationTransferStatusDTOProfile());
                config.AddProfile(new ToIssuerIntegrationImportFilterOptionsDTOProfile());

                //home 
                config.AddProfile(new ToWidgetEnumDTOProfile());
                config.AddProfile(new ToDashboardMessageDTOProfile());

                //
                // wire up DTO to BO maps
                //

                //Fx rates
                config.AddProfile(new FromFxRateToCreateDTOProfile());
                config.AddProfile(new FromFxRateToUpdateDTOProfile());

                // Participant Attribute
                config.AddProfile(new FromEquityHolderAttributeCreateDtoProfile());
                config.AddProfile(new FromEquityHolderAttributeMappingDtoProfile());
                config.AddProfile(new FromEquityHolderAttributeUpdateDtoProfile());
                config.AddProfile(new FromEquityHolderAttributeDisplayOrderUpdateDtoProfile());
                config.AddProfile(new FromEquityHolderAttributeMappingHistoryDtoProfile());


                // Grant Attribute
                config.AddProfile(new FromGrantAttributeCreateDtoProfile());
                config.AddProfile(new FromGrantAttributeListValueProfile());
                config.AddProfile(new FromGrantAttributeUpdateDtoProfile());
                config.AddProfile(new FromGrantAttributeDisplayOrderUpdateDtoProfile());

                // Transaction Attribute
                config.AddProfile(new FromTransactionAttributeCreateDtoProfile());
                config.AddProfile(new FromTransactionAttributeDisplayOrderUpdateDtoProfile());
                config.AddProfile(new FromTransactionAttributeMappingDtoProfile());
                config.AddProfile(new FromTransactionAttributeUpdateDtoProfile());


                // analytics
                config.AddProfile(new FromEquityDetailDTOProfile());
                config.AddProfile(new FromManagementCarveOutDTOProfile());
                config.AddProfile(new FromOutcomeScenarioDTOProfile());
                config.AddProfile(new FromProposedSeriesDTOProfile());
                config.AddProfile(new FromScenarioAdjustmentDTOProfile());
                config.AddProfile(new FromCarveOutAllocationDTOProfile());

                // accounting
                config.AddProfile(new FromFiscalPeriodDTOProfile());
                config.AddProfile(new FromForfeiturePercentageDTOProfile());
                config.AddProfile(new FromDividendRateDTOProfile());
                config.AddProfile(new FromAccountingSetupDTOProfile());
                config.AddProfile(new FromPricingTermExpectedLifeDTOProfile());
                config.AddProfile(new FromAnalyticsPerformanceFactorDTOProfile());
                config.AddProfile(new FromEVFPerformanceFactorDTOProfile());
                config.AddProfile(new FromExpectedPerformanceFactorDTOProfile());
                config.AddProfile(new FromPerformanceFlagDTOProfile());
                config.AddProfile(new FromStatisticalVolatilityRateCalculationValuesDTOProfile());
                config.AddProfile(new FromPeerGroupProfileDTOProfile());
                config.AddProfile(new FromPeerGroupVolatilityDTOProfile());
                config.AddProfile(new FromPeerGroupCalcTickerDTOProfile());
                config.AddProfile(new FromExerciseMarketValueDTOProfile());
                config.AddProfile(new FromCountryRuleDTOProfile());
                config.AddProfile(new FromLegalEntityDTOProfile());
                config.AddProfile(new FromPeriodEndCloseDtoProfile());
                config.AddProfile(new FromLockDownDtoProfile());

                // brokers
                config.AddProfile(new FromBrokerDTOProfile());
                config.AddProfile(new FromCompanyBrokerSettingsDTOProfile());
                config.AddProfile(new FromScheduleDTOProfile());
                config.AddProfile(new FromBrokerPartnerDTOProfile());
                config.AddProfile(new FromCompanyBrokerTierScheduleDTOProfile());

                //Bulk Accounting Update
                config.AddProfile(new FromBulkExpenseOverrideDTOProfile());
                config.AddProfile(new FromBulkExpenseOverrideDeleteDTOProfile());
                config.AddProfile(new FromServicePeriodOverrideDTOProfile());
                config.AddProfile(new FromServicePeriodUpdateDTOProfile());
                config.AddProfile(new FromFairValueOverrideDeleteDTOProfile());
                config.AddProfile(new FromBulkGrantInfoUpdateTOProfile());
                config.AddProfile(new FromBulkCancellationExpenseTreatmentUpdateDTOProfile());
                config.AddProfile(new FromFairValueOverrideAddDTOProfile());
                config.AddProfile(new FromFairValueOverrideUpdateDTOProfile());
                config.AddProfile(new FromForfeitureRateOverrideUpdateDTOProfile());
                config.AddProfile(new FromBulkForfeitureRateOverrideDTOProfile());

                // connectors
                config.AddProfile(new FromTransferJobDTOProfile());
                config.AddProfile(new FromConnectorCompanyBrokerProfileDTOProfile());
                config.AddProfile(new FromConnectorCompanyIssuerProfileDTOProfile());
                config.AddProfile(new FromConnectorDataFilterDTOProfile());
                config.AddProfile(new FromExportFileDefinitionDTOProfile());
                config.AddProfile(new FromAdvisorDTOProfile());
                config.AddProfile(new FromFilterConfigurationDTO());
                config.AddProfile(new FromConnectorRelationshipDTOProfile());
                config.AddProfile(new FromTransferRowsDTOProfile());

                // custom imports
                config.AddProfile(new FromCustomImportFileDTO());
                config.AddProfile(new FromCustomImportLayoutDTO());

                // common
                config.AddProfile(new FromAddressDTOProfile());
                config.AddProfile(new FromFtpProfileDTOProfile());
                config.AddProfile(new FromContactInfoDTOProfile());
                config.AddProfile(new FromDateSensitivePrimitiveDTOProfile());
                config.AddProfile(new FromEquityHolderBulkUpdateDTOProfile());

                // communications
                config.AddProfile(new FromDocumentDTOProfile());
                config.AddProfile(new FromDocumentCategoryDTOProfile());
                config.AddProfile(new FromDocumentLinkDTOProfile());
                config.AddProfile(new FromOgcNotificationDTOProfile());
                config.AddProfile(new FromWorkflowItemDTOProfile());
                config.AddProfile(new FromNotificationDTOProfile());
                config.AddProfile(new FromNotificationPreferenceDTOProfile());
                config.AddProfile(new FromGrantPackageResponseDTOProfile());
                config.AddProfile(new FromAutomatedNotificationConfigurationDTOProfile());


                // companies
                config.AddProfile(new FromCompanyDTOProfile());
                config.AddProfile(new FromCompanyTransactionFeesDTOProfile());
                config.AddProfile(new FromExecutiveCompDisclousreInfoDTOProfile());
                config.AddProfile(new FromExercisePaymentShareElectionConfigurationDTOProfile());
                config.AddProfile(new FromLegacyPortalOptionsDTOProfile());
                config.AddProfile(new FromParticipantPortalConfigurationDTOProfile());
                config.AddProfile(new FromCompanyOptionsDTOProfile());
                config.AddProfile(new FromDashboardSettingsDTOProfile());
                config.AddProfile(new FromFixExerciseSettingsDTOProfile());
                config.AddProfile(new FromFixSettingsDTOProfile());
                config.AddProfile(new FromOtherSettingsDTOProfile());
                config.AddProfile(new FromStatementsSettingsDTOProfile());
                config.AddProfile(new FromTabsSettingsDTOProfile());
                config.AddProfile(new FromPortfolioColumnsSettingsDTOProfile());
                config.AddProfile(new FromPortfolioPageSettingsDTOProfile());
                config.AddProfile(new FromLabelInfoDTOProfile());
                config.AddProfile(new FromParticipantPortalSettingsDTOProfile());
                config.AddProfile(new FromEsppColumnsSettingsDTOProfile());
                config.AddProfile(new FromDecimalizationSettingsDTOProfile());
                config.AddProfile(new FromCompanyContactDTOProfile());
                config.AddProfile(new FromCurrencySettingsDTOProfile());
                config.AddProfile(new FromCurrencyInfoDTOProfile());

                // dividends
                config.AddProfile(new FromDividendDTOProfile());
                config.AddProfile(new FromDividendTransactionDTOProfile());
                config.AddProfile(new FromDEUDTOProfile());
                config.AddProfile(new FromDEUVestingScheduleDetailsDTOProfile());
                config.AddProfile(new FromDEVestingSegmentDTOProfile());
                config.AddProfile(new FromDeuCancellationDTOProfile());
                config.AddProfile(new FromDEUTransferVestingScheduleDTOProfile());

                // awards
                config.AddProfile(new FromBaseAwardDTOProfile());
                config.AddProfile(new FromDividendEquivalentConfigurationDTOProfile());
                config.AddProfile(new FromAwardFairValueOverrideDTOProfile());
                config.AddProfile(new FromAwardProcessingDefaultDTOProfile());
                config.AddProfile(new FromExpenseOverrideDTOProfile());
                config.AddProfile(new FromAwardForfeitureRateOverrideDTOProfile());
                config.AddProfile(new FromOptionFairValueOverrideDTOProfile());
                config.AddProfile(new FromPerformanceCycleSegmentDTOProfile());
                config.AddProfile(new FromPerformanceMetricSegmentDTOProfile());
                config.AddProfile(new FromPerformanceRestrictedAwardDTOProfile());
                config.AddProfile(new FromPerformanceStockOptionDTOProfile());
                config.AddProfile(new FromPlanProvisionOverrideDTOProfile());
                config.AddProfile(new FromTerminationOverrideDTOProfile());
                config.AddProfile(new FromRestrictedAwardDTOProfile());
                config.AddProfile(new FromStockOptionDTOProfile());
                config.AddProfile(new FromISODisqualifyingDispositionDTOProfile());
                config.AddProfile(new FromCPSUBDTOProfile());
                config.AddProfile(new FromCPSUMDTOProfile());
                config.AddProfile(new FromCRSUDTOProfile());
                config.AddProfile(new FromGrantAttributeMappingDTOProfile());
                config.AddProfile(new FromCSARDTOProfile());
                config.AddProfile(new FromISODTOProfile());
                config.AddProfile(new FromNQSODTOProfile());
                config.AddProfile(new FromPNQDTOProfile());
                config.AddProfile(new FromPSSBDTOProfile());
                config.AddProfile(new FromPSSMDTOProfile());
                config.AddProfile(new FromPSUBDTOProfile());
                config.AddProfile(new FromPSUMDTOProfile());
                config.AddProfile(new FromRSADTOProfile());
                config.AddProfile(new FromRSPDTOProfile());
                config.AddProfile(new FromRSUDTOProfile());
                config.AddProfile(new FromSSARDTOProfile());
                config.AddProfile(new FromPIUDTOProfile());
                config.AddProfile(new FromPPIUDTOProfile());
                config.AddProfile(new FromPerformanceCycleParameterDTOProfile());
                config.AddProfile(new FromStockOptionCancellationDTOProfile());
                config.AddProfile(new FromVestingScheduleSegmentDTOProfile());
                config.AddProfile(new FromBasicVestingSegmentDTOProfile());
                config.AddProfile(new FromVestingScheduleDTOProfile());
                config.AddProfile(new FromRestrictedAwardCancellationDTOProfile());
                config.AddProfile(new FromVestingTemplateSegmentDTOProfile());
                config.AddProfile(new FromVestingTemplateDTOProfile());
                config.AddProfile(new FromProcessedBankingEventDTOProfile());
                config.AddProfile(new FromProcessedBankingTrueUpEventDTOProfile());
                config.AddProfile(new FromGeneralCodesDTOProfile());
                config.AddProfile(new FromBrokerDataDTOProfile());
                config.AddProfile(new FromTransferDataDTOProfile());
                config.AddProfile(new FromCancellationSegmentDTOProfile());
                config.AddProfile(new FromCancellationDTOProfile());
                config.AddProfile(new FromBasicCancellationDTOProfile());
                config.AddProfile(new FromProfitInterestDTOProfile());
                config.AddProfile(new FromPerformanceProfitInterestDTOProfile());
                config.AddProfile(new FromRestrictedAwardRepurchaseDTOProfile());
                config.AddProfile(new FromCurrencyInputDTOProfile());
                config.AddProfile(new FromPerformanceCycleDTOProfile());
                config.AddProfile(new FromPerformanceMetricDTOProfile());
                config.AddProfile(new FromCustomExpensingDateDTOProfile());
                config.AddProfile(new FromMobilityTaxItemDTOProfile());

                //user
                config.AddProfile(new FromUserDTOProfile());
                config.AddProfile(new FromFederationMapDTOProfile());

                // equityholders
                config.AddProfile(new FromEquityHolderInfoDTOProfile());
                config.AddProfile(new FromEquityHolderCompanyInfoDTOProfile());
                config.AddProfile(new FromEquityholderDTOProfile());
                config.AddProfile(new FromParticipantGroupDTOProfile());
                config.AddProfile(new FromCompensationEntryDTOProfile());
                config.AddProfile(new FromUserCodesDTOProfile());
                config.AddProfile(new FromEquityHolderBrokerDataDTOProfile());
                config.AddProfile(new FromParticipantAdvisorDTOProfile());
                config.AddProfile(new FromParticipantLongSharesDataDTOProfile());
                config.AddProfile(new FromTaxDistributionEntryDTOProfile());
                config.AddProfile(new FromEquityHolderGroupDTOProfile());
                config.AddProfile(new FromEquityHolderGroupMemberDTOProfile());
                config.AddProfile(new FromEquityHolderBeneficiaryDTOProfile());

                // securities
                config.AddProfile(new FromStockSplitDTOProfile());
                config.AddProfile(new FromAuthorizedSharesDTOProfile());
                config.AddProfile(new FromMarketPriceDTOProfile());
                config.AddProfile(new FromBlackoutPeriodDTOProfile());
                config.AddProfile(new FromSecurityDTOProfile());
                config.AddProfile(new FromSecurityScheduleDTOProfile());
                config.AddProfile(new FromSecurityTransactionDTOProfile());
                config.AddProfile(new FromStockExchangeDTOProfile());
                config.AddProfile(new FromVolatilityRateDTOProfile());
                config.AddProfile(new FromBlackoutAssignmentDTOProfile());

                // convertible securities
                config.AddProfile(new FromSeedCapitalDtoProfile());
                config.AddProfile(new FromInterestRateDtoProfile());
                config.AddProfile(new FromInterestRateScheduleDtoProfile());
                config.AddProfile(new FromSeedCapitalConversionDtoProfile());
                config.AddProfile(new FromSeedCapitalSecurityTransactionDtoProfile());
                config.AddProfile(new FromNewSeedCapitalPaymentsDto());

                // plans
                config.AddProfile(new FromExercisePaymentShareElectionConfigurationDTOProfile());
                config.AddProfile(new FromFairMarketValueDefinitionDTOProfile());
                config.AddProfile(new FromFairMarketValueTypeDTOProfile());
                config.AddProfile(new FromGrantNamingRuleDTOProfile());
                config.AddProfile(new FromReserveSharesParameterDTOProfile());
                config.AddProfile(new FromPlanProvisionDTOProfile());
                config.AddProfile(new FromReleaseTermDTOProfile());
                config.AddProfile(new FromRoundingRuleDefinitionDTOProfile());
                config.AddProfile(new FromStockIncentivePlanDTOProfile());
                config.AddProfile(new FromPlanRetirementEligibilitySettingDTO());
                config.AddProfile(new FromAwardTerminationConfigurationDTOProfile());
                config.AddProfile(new FromTerminationConfigurationDTOProfile());
                config.AddProfile(new FromReserveSharesDTOProfile());
                config.AddProfile(new FromTaxElectionTextDTOProfile());

                // reports
                config.AddProfile(new FromReportDTOProfile());
                config.AddProfile(new FromReportOptionsDTOProfile());
                config.AddProfile(new FromReportAudienceDTOProfile());
                config.AddProfile(new FromReportFrequencyDTOProfile());
                config.AddProfile(new FromReportFilterGraphDTOProfile());
                config.AddProfile(new FromReportFilterDTOProfile());
                config.AddProfile(new FromReportFilterItemDTOProfile());
                config.AddProfile(new FromReportSubcategoryDTOProfile());
                config.AddProfile(new FromBatchReportQueueEntryDTOProfile());
                config.AddProfile(new FromBatchReportDTOProfile());
                config.AddProfile(new FromBatchReportScheduleDTOProfile());
                config.AddProfile(new FromBatchReportEntryDTOProfile());
                config.AddProfile(new FromSubmitBatchOptionsDTOProfile());
                config.AddProfile(new FromBatchScheduleEventDTOProfile());
                config.AddProfile(new FromScheduleBatchOptionsDTOProfile());
                config.AddProfile(new FromFormReportFilterDTOProfile());
                config.AddProfile(new FromLogiReportDTOProfile());

                // Report Restriction
                config.AddProfile(new FromReportRestrictionCreateDTOProfile());
                config.AddProfile(new FromReportRestrictionUpdateDTOProfile());
                config.AddProfile(new FromReportRestrictionCategoriesUpdateDTOProfile());
                config.AddProfile(new FromUserRestrictionRequestDTOProfile());

                // taxes
                config.AddProfile(new FromTaxPaymentConfigurationDTOProfile());
                config.AddProfile(new FromTaxEntityDTOProfile());
                config.AddProfile(new FromTaxWithholdingDTOProfile());
                config.AddProfile(new FromTaxItemDTOProfile());
                config.AddProfile(new FromTaxEntityRateDTOProfile());
                config.AddProfile(new FromTaxItemRateDTOProfile());
                config.AddProfile(new FromTaxItemTransactionDTOProfile());
                config.AddProfile(new FromExerciseTaxItemDTOProfile());

                // transactions
                config.AddProfile(new FromOrderDTOProfile());
                config.AddProfile(new FromOptionExerciseProfile());
                config.AddProfile(new FromExerciseSubmissionDTOProfile());
                config.AddProfile(new FromInterimAwardDTOProfile());
                config.AddProfile(new FromAwardTempTaxableEventDTOProfile());
                config.AddProfile(new FromAwardTempSecurityIssueDTOProfile());
                config.AddProfile(new FromAwardTempRsuDeferralDTOProfile());
                config.AddProfile(new FromAwardTempDataDTOProfile());
                config.AddProfile(new FromProcessInterimAwardDTOProfile());
                config.AddProfile(new FromInterimPerformanceAwardDTOProfile());
                config.AddProfile(new FromProcessInterimPerformanceAwardDTOProfile());
                config.AddProfile(new FromRestrictedStockEventDTOProfile());
                config.AddProfile(new FromPiuRepurchaseEventDTOProfile());
                config.AddProfile(new FromWarrantDTOProfile());
                config.AddProfile(new FromRepurchaseDTOProfile());
                config.AddProfile(new FromSecurityTransferDTOProfile());
                config.AddProfile(new FromProcessEventsFiltersDTOProfile());
                config.AddProfile(new FromProcessInterimSelectedAwardProfile());
                config.AddProfile(new FromProcessSelectedRsAwardProfile());
                config.AddProfile(new FromBaseProcessPerfAwardFiltersDTOProfile());
                config.AddProfile(new FromProcessPerfAwardFiltersDTOProfile());
                config.AddProfile(new FromProcessPiuAwardFiltersDTOProfile());
                config.AddProfile(new FromFixOrderDTOProfile());
                config.AddProfile(new FromSeedCapitalIssuanceDtoProfile());
                config.AddProfile(new FromTaLetterDTOProfile());
                config.AddProfile(new FromTaLetterLogDTOProfile());

                //user accounts
                config.AddProfile(new FromUserAccountDTOProfile());
                config.AddProfile(new FromUserAccountNotificationDTOProfile());

                //lookup
                config.AddProfile(new FromLookupCategoryValueDTOProfile());
                config.AddProfile(new FromLookupExchangeRateChangesChangesetDTOProfile());
                config.AddProfile(new FromLookupExchangeRateChangesDTOProfile());
                config.AddProfile(new FromLookupValueDTOProfile());

                // Pour Over
                config.AddProfile(new FromPourOverCreateDto());

                //home 
                config.AddProfile(new FromDashboardMessageDTOProfile());

                //ESPP
                config.AddProfile(new FromESPPPlanReserveDTOProfile());
                config.AddProfile(new FromESPPOfferingPeriodDTOProfile());
                config.AddProfile(new FromESPPPurchasePeriodDTOProfile());
                config.AddProfile(new FromESPPSaleRestrictionDTOProfile());
                config.AddProfile(new FromESPPEnrollmentPeriodDTOProfile());
                config.AddProfile(new FromESPPOfferingPeriodPurchaseContributionsDTOProfile());
                config.AddProfile(new FromESPPOfferingPeriodElectionSettingsDTOProfile());
                config.AddProfile(new FromESPPPlanFMVDefinitionDTOProfile());
                config.AddProfile(new FromESPPPlanDTOProfile());
                config.AddProfile(new FromESPPEnrollmentDTOProfile());

                config.AddProfile(new FromESPPForfeitureExpPercentDTOProfile());
                config.AddProfile(new FromESPPVolatilityRateDTOProfile());
                config.AddProfile(new FromESPPDispositionDTOProfile());
                config.AddProfile(new FromESPPEquityholderPayrollDataDTOProfile());
                config.AddProfile(new FromESPPContributionDTOProfile());

                config.AddProfile(new FromESPPLookupDTOProfile());
                config.AddProfile(new FromESPPLookupCategoriesDTOProfile());
                config.AddProfile(new FromESPPForfeitureOptionsDTOProfile());
                config.AddProfile(new FromESPPElectionDTOProfile());
                config.AddProfile(new FromESPPEligibilityDTOProfile());
                config.AddProfile(new FromESPPPurchaseDTOProfile());
                config.AddProfile(new FromESPPDispositionPurchaseLotDTOProfile());
                config.AddProfile(new FromESPPParticipantPortalConfigDTOProfile());
                config.AddProfile(new FromESPPSimplePlanDTOProfile());
                config.AddProfile(new FromESPPVolatilityRateDTOProfile());
                config.AddProfile(new ToESPPVolatilityRateOptionsDTOProfile());
                config.AddProfile(new FromESPPTempEnrollmentsDTOProfile());
                config.AddProfile(new ToESPPTempEnrollmentsDTOProfile());
                config.AddProfile(new FromESPPActivationDTOProfile());
                config.AddProfile(new ToESPPActivationDTOProfile());
                config.AddProfile(new FromESPPActivationRefundDTOProfile());
                config.AddProfile(new FromESPPActivationResultDTOProfile());
                config.AddProfile(new ToESPPActivationRefundDTOProfile());
                config.AddProfile(new ToESPPActivationResultDTOProfile());
                config.AddProfile(new FromESPPTransactionsMoneyAmountDTOProfile());
                config.AddProfile(new FromESPPEnrollmentListDTOProfile());
                config.AddProfile(new ToESPPEnrollmentListDTOProfile());
                config.AddProfile(new FromESPPMilestoneDTOProfile());
                config.AddProfile(new ToESPPMilestoneDTOProfile());
                config.AddProfile(new FromESPPUploadStatusDTOProfile());
                config.AddProfile(new ToESPPUploadStatusDTOProfile());
                config.AddProfile(new FromESPPNotificationPreferenceDTOProfile());
                config.AddProfile(new ToESPPNotificationPreferenceDTOProfile());
                config.AddProfile(new FromWorkflowEmailDTOProfile());
                config.AddProfile(new ToWorkflowEmailDTOProfile());

                // ESPPProvider
                config.AddProfile(new FromESPPProviderDTOProfile());

                // LongShares
                config.AddProfile(new FromDepositDTOProfile());
                config.AddProfile(new FromSharesDepositConfirmedDTOProfile());
                config.AddProfile(new FromLotDTOProfile());
                config.AddProfile(new FromRSSalesConfirmationDTOProfile());
                config.AddProfile(new FromRSSalesConfirmationRequestsDTOProfile());
                config.AddProfile(new ToTransactionDTOProfile());
                config.AddProfile(new ToHoldingDTOProfile());
                config.AddProfile(new ToLotDetailsDTOProfile());
                config.AddProfile(new ToRSSalesConfirmationResultDTOProfile());
                config.AddProfile(new ToRSSalesConfirmationResponseDTOProfile());
                config.AddProfile(new ToLongSharesLotPptDtoProfile());
                config.AddProfile(new ToDepositConfResultDTOProfile());
                config.AddProfile(new ToSharesDepositConfirmedResponseDTOProfile());
                config.AddProfile(new ToLongSharesDetailPptDtoProfile());
                config.AddProfile(new ToLotTransactionsPptDto());
                config.AddProfile(new ToCoverDataDTOProfile());
                config.AddProfile(new ToCoverResponseDTOProfile());
                config.AddProfile(new ToLongShareOrderDto());
                config.AddProfile(new ToLongSharesOrderSettingsDto());
                config.AddProfile(new ToUtxLongSharesTransactionPptDto());
                config.AddProfile(new ToUtxLotTransactionDtoProfile());

                //Notifications
                config.AddProfile(new FromNotificationTokenDTOProfile());
                config.AddProfile(new FromNotificationTemplateDTOProfile());
                config.AddProfile(new ToNotificationTokenAttemptResultDTOProfile());
                config.AddProfile(new ToNotificationGroupCodeEnumProfile());

                //Participant Attribute
                config.AddProfile(new ToEquityHolderAttributeGetDtoProfile());
                config.AddProfile(new ToEquityHolderAttributeMappingDtoProfile());
                config.AddProfile(new ToEquityHolderAttributeParticipantMappingDto());
                config.AddProfile(new ToEquityHolderAttributeAutoComplete());
                config.AddProfile(new ToEquityHolderAttributeMappingHistoryDtoProfile());
                config.AddProfile(new ToEquityHolderAttributeNameGetDtoProfile());
                config.AddProfile(new ToEquityHolderParticipantValuesGetDtoProfile());

                // Grant Attribute
                config.AddProfile(new ToGrantAttributeGetDtoProfile());
                config.AddProfile(new ToGrantAttributeDataTypeDtoProfile());
                config.AddProfile(new ToGrantAttributeListValueDtoProfile());
                config.AddProfile(new ToGrantAttributeMappingDTOProfile());
                config.AddProfile(new ToGrantAttributeAutoComplete());
                config.AddProfile(new ToGrantAttributeNameGetDtoProfile());
                config.AddProfile(new ToGrantAttributeValuesGetDtoProfile());

                // Transaction Attribute
                config.AddProfile(new ToTransactionAttributeGetDtoProfile());
                config.AddProfile(new ToTransactionAttributeMappingDtoProfile());
                
                // Merge
                config.AddProfile(new ToTagGroupEnumDTOProfile());

                // Audits
                config.AddProfile(new ToAuditSectionDTOProfile());
                config.AddProfile(new ToAuditTypeDTOProfile());
                config.AddProfile(new ToAuditNodeDTOProfile());
                config.AddProfile(new ToAuditTabCountDTOProfile());

                //Partner Integrations
                config.AddProfile(new ToPartnerDTOProfile());

                //document management
                config.AddProfile(new FromDTO.Documents.FromDocumentDTOProfile());
                config.AddProfile(new FromDTO.Documents.FromEnvelopeEventDTOProfile());
                config.AddProfile(new FromDTO.Documents.FromReleaseSubmissionItemDTOProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.Profile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToBeneficiaryLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToCompanyContactLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToDistributionGroupLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToEquityHolderLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToExerciseLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToGrantPackageCodeLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToPiuRepurchaseLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToPlanLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToRsAwardLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToRsEventLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToSecurityIssueLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToSecurityLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToSeedCapitalIssueLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromLinkDTO.ToStockOptionLinkProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.Profile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToDistributionPackageProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToExerciseAgreementPackageProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToGrantAcceptancePackageProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToCertificateRepresentationPackageProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToSeedCapitalAcceptancePackageProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToSignaturePackageProfile());
                config.AddProfile(new FromDTO.Documents.FromPackageDTO.ToStandAlonePackageProfile());
                config.AddProfile(new FromDTO.Documents.FromRecipientDTO.Profile());
                config.AddProfile(new FromDTO.Documents.FromRecipientDTO.ToCompanyContactRecipientProfile());
                config.AddProfile(new FromDTO.Documents.FromRecipientDTO.ToDynamicRecipientProfile());
                config.AddProfile(new FromDTO.Documents.FromRecipientDTO.ToEquityHolderRecipientProfile());
                config.AddProfile(new FromDTO.Documents.FromRecipientDTO.ToRecipientBase());
                config.AddProfile(new ToDTO.Documents.Enums.ToEnvelopeEventTypeEnumProfile());
                config.AddProfile(new ToDTO.Documents.Enums.ToEnvelopeMessageTypeEnumProfile());
                config.AddProfile(new ToDTO.Documents.ToEnvelopeEventDTOProfile());
                config.AddProfile(new ToDTO.Documents.ToReleaseQueueItemDTOProfile());
                config.AddProfile(new ToDTO.Documents.ToSecuritySliceDTOProfile());
                config.AddProfile(new ToDTO.Documents.ToGrantPackageCodeDTOProfile());
                config.AddProfile(new ToDTO.Documents.ToPlanSliceDTOProfile());
                config.AddProfile(new ToDTO.Documents.ToSecurityTransactionSliceDTOProfile());

                // Investor View
                config.AddProfile(new ToInvestorFirmCompanyLinkDtoProfile());

                // Terminations
                config.AddProfile(new ToComplexTerminationActionEnumDTOProfile());
                config.AddProfile(new ToTerminationRuleOptionsDTOProfile());
                config.AddProfile(new ToTerminationRuleDTOProfile());
                config.AddProfile(new ToTerminationRuleActionDTOProfile());
                config.AddProfile(new ToQualificationDTOProfile());
                config.AddProfile(new ToQualificationConditionDTOProfile());
                config.AddProfile(new ToCriteriaMetadataDTOProfile());
                config.AddProfile(new ToProrationSettingsDTOProfile());
                config.AddProfile(new FromComplexTerminationActionEnumDTOProfile());
                config.AddProfile(new FromTerminationRuleDTOProfile());
                config.AddProfile(new FromTerminationRuleActionDTOProfile());
                config.AddProfile(new FromTerminationRuleOptionsDTOProfile());
                config.AddProfile(new FromQualificationDTOProfile());
                config.AddProfile(new FromQualificationConditionDTOProfile());
                config.AddProfile(new FromCriteriaMetadataDTOProfile());
                config.AddProfile(new FromProrationSettingsDTOProfile());

                // Pour Over
                config.AddProfile(new ToPourOverActivityType());
                config.AddProfile(new ToPourOverGetDto());
            });

            log.Information("AutoMapper initialization complete");
        }
    }
}