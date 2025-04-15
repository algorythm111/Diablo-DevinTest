namespace settings.bulkAccountingUpdate {

    export class BulkAccountingService {

        public static readonly $inject = [
            "bulkAccountingGateway",
            "$q",
            "$localStorage",
            "$sessionStorage",

        ];
        public awardOptions = {
            plans: [],
            vestingTemplates: [] as Array<admin.grants.IVestingTemplateDTO>,
            singleSegmentVestingTemplates: [],
            grantPackageCodes: [],
            performanceSchedules: [],
            awardLabels: [],
            grantTypes: ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"],
            grantActionSetup: ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required"],
            performanceTypes: [],
            RSEventTypes: [],
            performanceEventTypes: [],
            piuEventTypes: [],
            divEquivalentConfigs: [],
            specialInstructions: ["None", "Bypass", "No Reporting", "Special Process"],
            performanceTreatmentTypes: ["Market", "Performance"],
            cancellationReasons: ["Termination", "Performance", "Expiration", "Modification"],
            terminationActions: ["Forfeit", "Accelerate", "Continue Vest"],
            performanceAwardTypes: ["Multiplier", "Banking", "Hybrid"],
            isoddSources: ["At Exercise (SDS)", "At Exercise (WHTC)", "At Exercise (SDS/WHTC)", "Sale", "Gift", "Other"],
            piuVestingTypes: ["Time Based", "Performance Based"],
            piuDistributionMethods: ["Cash", "Stock"],
            overrideAcctEffectiveDateTypes: [],
            crmPlans: [],
            basePlans: [],
            nonBankingVestingTemplates: [],
            cancelReplacePerformanceSchedules: [],
        };
        public showPIU = this.$localStorage.userProfileLocal.showPIU;
        public companyCurrencySettings = this.$localStorage.userProfileLocal.companyCurrencySettings;
        public sharePrecision = this.$localStorage.userProfileLocal.sharePrecision;
        public grant = {} as admin.grants.IGrant;
        public selectedGrantIds;
        public isPerformanceHybridEnabled: boolean = false;
        public fasOrIrsfExpenseRewrite: boolean = false;
        categories: ICategoryDetails[];
        grantAttributeCategories: ICategoryDetails[];
        participantAttributes: IParticipantAttributes[];
        participantAttributesCopy: IParticipantAttributes[];
        grantAttributes: IGrantAttributes[];
        grantAttributesCopy: IGrantAttributes[];
        constructor(private readonly bulkAccountingGateway: BulkAccountingGateway, private readonly $q: ng.IQService,
            private readonly $localStorage: LocalStorageService,
            private readonly $sessionStorage: ngStorage.StorageService) {
            if (this.showPIU) {
                this.awardOptions.grantTypes.push("PIU");
            }

            if (!$localStorage.userProfileLocal.enabledHybridModel) {
                this.awardOptions.performanceAwardTypes = ["Multiplier", "Banking"];
            }
            this.isPerformanceHybridEnabled = this.$localStorage.userProfileLocal.enabledHybridModel;
            this.fasOrIrsfExpenseRewrite = this.$localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;

            // entry point init
            this.createDefaultGrant();

        }
        public maskingRestrictions = this.$localStorage.userProfileLocal.maskingRestrictions;

        public getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll) {
            return this.bulkAccountingGateway.getAllGrantsList(pageSize, grantsLoaded, awardsLoaded, asOfDate, filters, sort, loadAll);
        }

        public getExperienceGroup() {
            return this.bulkAccountingGateway.getExperienceGroup();
        }

        public loadParticipantAttributes() {
            const loadParticipantAttributesPromise = this.bulkAccountingGateway.loadParticipantAttributes();
            return loadParticipantAttributesPromise;
        }
        public getCategoryNames() {
            const getCategoryNamesPromise = this.bulkAccountingGateway.getCategoryNames();
            return getCategoryNamesPromise;
        }
        public getGrantAttributeCategoryNames() {
            const getGrantAttributeCategoryNamesPromise = this.bulkAccountingGateway.getGrantAttributeCategoryNames();
            return getGrantAttributeCategoryNamesPromise;
        }
        public getSelectedCategoryValues({ id }) {
            let getSelectedCategorValuesPromise = this.bulkAccountingGateway.getSelectedCategoryValues(id);
            return getSelectedCategorValuesPromise;
        }
        public getSelectedGrantAttributeCategoryValues({ id }) {
            let getSelectedGrantAttributeCategorValuesPromise = this.bulkAccountingGateway.getSelectedGrantAttributeCategoryValues(id);
            return getSelectedGrantAttributeCategorValuesPromise;
        }

        public getExpenseOverrides(grantIds) {
            const getExpenseOverridePromise = this.bulkAccountingGateway.getExpenseOverrides(grantIds);
            return getExpenseOverridePromise;
        }

        public getCancellationExpenseTreatment(grantIds) {
            const getCancellationExpenseTreatmentPromise = this.bulkAccountingGateway.getCancellationExpenseTreatmentPromise(grantIds);
            return getCancellationExpenseTreatmentPromise;
        }

        public getForfeitureRateOverride(grantIds) {
            const getForfeitureRateOverridePromise = this.bulkAccountingGateway.getForfeitureRateOverridePromise(grantIds);
            return getForfeitureRateOverridePromise;
        }

        public getServicePeriodOverrides(grantIds) {
            return this.bulkAccountingGateway.getServicePeriodOverrides(grantIds);
        }

        public getFairValueOverrides(grantIds) {
            return this.bulkAccountingGateway.getFairValueOverrides(grantIds);
        }

        public addFairValueOverrides(fairValueOverrides) {
            return this.bulkAccountingGateway.addFairValueOverrides(fairValueOverrides);
        }

        public updateFairValueOverrides(fairValueOverrides) {
            return this.bulkAccountingGateway.updateFairValueOverrides(fairValueOverrides);
        }

        public createServicePeriodOverrides(servicePeriodOverrides) {
            return this.bulkAccountingGateway.createServicePeriodOverrides(servicePeriodOverrides);
        }

        public updateServicePeriodOverrides(servicePeriodOverrides) {
            return this.bulkAccountingGateway.updateServicePeriodOverrides(servicePeriodOverrides);
        }

        public createForfeitureRateOverrides(forfeitureRateOverrides) {
            return this.bulkAccountingGateway.createForfeitureRateOverrides(forfeitureRateOverrides);
        }

        public updateForfeitureRateOverrides(forfeitureRateOverrides) {
            return this.bulkAccountingGateway.updateForfeitureRateOverrides(forfeitureRateOverrides);
        }

        public deleteServicePeriodOverridesPromise(servicePeriodOverridesToDelete) {
            return this.bulkAccountingGateway.deleteServicePeriodOverridesPromise(servicePeriodOverridesToDelete);
        }

        public deleteFairValueOverrides(fairValueOverridesToDelete) {
            return this.bulkAccountingGateway.deleteFairValueOverrides(fairValueOverridesToDelete);
        }

        public deleteForfeitureRateOverridesPromise(forfeitureRateOverridesToDelete) {
            return this.bulkAccountingGateway.deleteForfeitureRateOverridesPromise(forfeitureRateOverridesToDelete);
        }

        public getGrantInfo(grantIds) {
            const getGrantInfoPromise = this.bulkAccountingGateway.getGrantInfo(grantIds);
            return getGrantInfoPromise;
        }

        public createExpensePeriodOverrides(expensePeriodOverrides) {
            const createExpensePeriodOverridesPromise = this.bulkAccountingGateway.createExpensePeriodOverrides(expensePeriodOverrides);
            return createExpensePeriodOverridesPromise;
        }
        public updateExpensePeriodOverrides(updateexpensePeriodOverrides) {
            const updateExpensePeriodOverridesPromise = this.bulkAccountingGateway.updateExpensePeriodOverrides(updateexpensePeriodOverrides);
            return updateExpensePeriodOverridesPromise;
        }
        public deleteExpenseOverrides(expenseOverridesToDelete) {
            const deleteExpenseOverridesPromise = this.bulkAccountingGateway.deleteExpenseOverrides(expenseOverridesToDelete);
            return deleteExpenseOverridesPromise;
        }

        public UpdateGrantInfo(grantIds) {
            return this.bulkAccountingGateway.UpdateGrantInfo(grantIds);
        }

        public UpdateCancellationExpenseTreatment(grantIds) {
            return this.bulkAccountingGateway.UpdateCancellationExpenseTreatment(grantIds);
        }

        public propToArray(data) {
            return this.bulkAccountingGateway.propToArray(data);
        }

        public formatShareNumber() {
            return 'formatNumberLocale:' + this.sharePrecision;
        }
        public get useMulticurrencyLayout() {
            // Per requirements, the multicurrency layout is applicable for ISO/NQSO/PNQ, 
            // that is StockOptions excluding SSAR and CSAR.
            return ["ISO", "NQSO", "PNQ"].indexOf(this.grant.awardType) >= 0
                && this.grant.stockExchangeCurrency // security currency
                && this.isMultiCurrencyEnabled;
        }

        public get isMultiCurrencyEnabled() {
            return this.$localStorage.userProfileLocal.foreignExchangeRateEnabled
                && this.$localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
                && this.$localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
        }


        private createDefaultGrant() {
            this.grant = {} as admin.grants.IGrant;
            if (this.isMultiCurrencyEnabled) {
                this.grant.stockExchangeCurrency = '';
                this.grant.grantPriceInput = {} as admin.grants.CurrencyInput;
            }
            this.grant.accountingCreateDate = null;
            this.grant.awardComment = '';
            this.grant.awardLabels = [];
            this.grant.awardNumber = '';
            this.grant.awardProcessingDefaults = [];
            this.grant.awardStatus = "Pending";
            this.grant.awardSuspensionType = "None";
            this.grant.awardType = null;
            this.grant.cancelledShares = 0;
            this.grant.deferCertificateUntilPurchase = false;
            this.grant.dividendEquivalentType = '';
            this.grant.employeeAwardAccountingMethod = "Fixed";
            this.grant.equityHolder = {} as admin.participants.IEquityHolder;
            this.grant.exerciseRequiresApproval = false;
            this.grant.exercisableSharesVested = 0;
            this.grant.expenseOverrides = [];
            this.grant.expenseStartType = "Grant Date";
            this.grant.fairValueOverrides = [];
            this.grant.filingDate83b = null;
            this.grant.fmVatGrant = 0;
            this.grant.forfeitureRateOverrides = [];
            this.grant.grantActionSetup = "None";
            this.grant.grantActionStatus = "None";
            this.grant.grantDate = null;
            this.grant.grantPackageCode = null;
            this.grant.grantPrice = 0;
            this.grant.grantStatus = "Pending";
            this.grant.id = 0;
            this.grant.grantIdModified = 0;
            this.grant.incrementalShares = 0;
            this.grant.linkedGAAPModifiedCancelledOptions = [];
            this.grant.linkedCancelledGrant = "";
            this.grant.linkedRegrant = "";
            this.grant.marketPrice = 0;
            this.grant.marketPriceAtAward = 0;
            this.grant.minimumPerformanceFactor = 0;
            this.grant.maximumPerformanceFactor = 150;
            this.grant.opted83bElection = false;
            this.grant.optionExpirationDate = null;
            this.grant.performanceMetricSegments = [];
            this.grant.performanceSchedule = null;
            this.grant.performanceTreatmentType = "";
            this.grant.planId = 0;
            this.grant.planProvisionOverride = {
                allowEarlyExercise: false,
                requireExerciseApproval: false,
                terminationOverrides: []
            };
            this.grant.purchasePrice = 0;
            this.grant.releaseAtTermination = false;
            this.grant.releaseDateAfterDeferral = null;
            this.grant.retirementEligibilityDate = null;
            this.grant.servicePeriodOverrides = [];
            this.grant.shareBalance = 0;
            this.grant.vestedUnreleased = 0;
            this.grant.sharesCancelled = 0;
            this.grant.sharesGranted = 0;
            this.grant.sharesCancelledDueToPerformance = 0;
            this.grant.sharesScheduledToVest = 0;
            this.grant.sharesWithheldForTaxes = 0;
            this.grant.specialInstructions = "None";
            this.grant.supportsEarlyExercise = false;
            this.grant.suspenseEffectiveDate = null;
            this.grant.suspenseReleaseDate = null;
            this.grant.systemEntryDate = new Date();
            this.grant.targetSharesGranted = 0;
            this.grant.treatmentOfUnvestedSharesOnTerm = {};
            this.grant.vestingScheduleId = 0;
            this.grant.vestingStartDate = null;
            this.grant.vestingTemplateId = 0;
            this.grant.performanceAwardType = ""; // for new grant
            this.grant.validationMessage = "";
            this.grant.originalSharesGranted = 0;
            this.grant.originalSharesAwarded = 0;
            this.grant.piuVestingType = "";
            this.grant.piuReq100PctVesting = false;
            this.grant.piuDistributionMethod = "";
            this.grant.isHybridModel = false;
            this.grant.taxationRetirementEligible = false;
            this.grant.ruleUid = null;
            this.grant.taxationRuleUid = null;
            this.grant.taxGroup = "";
        };
    }

    angular.module('settings.bulkAccountingUpdate').service('bulkAccountingService', BulkAccountingService);
}
