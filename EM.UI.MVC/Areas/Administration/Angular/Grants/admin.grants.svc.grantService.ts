class GrantService {

    // #region "These properties are set in AdminGrantsNewGrantConfirmController. Bad design, must refactor."
    public selectedPlan: any;
    public selectedTemplate: any;
    public grantType: string;
    public newGrants: Array<any>;
    public awardLabels: Array<any>;
    public planId: number;
    public isValidNewGrants = false;
    public securityName: string;
    public validateAndCreate: (isValidateOnly: boolean, isCancelReplace: boolean, alsoValidateIRC422: boolean) => void;
    // #endregion

    public grant = {} as admin.grants.IGrant;
    public grantAttributes = Array<admin.grants.GrantAttribute>;
    public originalGrantAttributes = Array<admin.grants.GrantAttribute>;
    public grantAttributeDataType = settings.utilities.GrantAttributeDataTypeEnum;
    public grantId = 0;

    public isInitialized = {
        /**
         * @deprecated THIS PROPERTY IS SPELLED INCORRECTLY! Use 'initialized' instead.
         */
        get intialized(): boolean {
            return this.initialized;
        },
        /**
         * @deprecated THIS PROPERTY IS SPELLED INCORRECTLY! Use 'initialized' instead.
         */
        set intialized(value: boolean) {
            this.initialized = value;
        },
        initialized: false
    };
    public isAward = false;
    public isPerformanceAward = false;
    public isOption = false;
    public isPerformanceOption = false;
    public isLoadingDetails = true;
    public isLoadingGrid = { active: true };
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
    public termOptions = {
        terminationActions: [
            { id: 'A', value: 'Accelerate Options and Awards' },
            { id: 'C', value: 'Cancel Unvested and Vested Unreleased (as of Effective Date)' },
            { id: 'F', value: 'Cancel Unvested' },
            { id: '7', value: 'Prorate Unvested and Cancel Balance' },
            { id: 'V', value: 'Do Nothing' }
        ],
        periodicUnits: [
            { id: 'days', value: 'Days' },
            { id: 'months', value: 'Months' },
            { id: 'years', value: 'Years' }
        ]
    };

    public grantPackageModels = {};
    public retirementEligibilityDateHolder = null;
    public piuPlanDistributionMethod = null;
    public enablePiu = null;
    public showPIU = this.$localStorage.userProfileLocal.showPIU;
    public enhancedTerminationEnabled = this.$localStorage.userProfileLocal.enableEnhancedTermination;
    public companyCurrencySettings = this.$localStorage.userProfileLocal.companyCurrencySettings;
    public isPiuDistributionDisabled = false;
    public isPerformanceTrueupProcessed = false;
    public grantLastVestDate = null;

    public schedule = {} as any;
    public sharePrecision = this.$localStorage.userProfileLocal.sharePrecision;
    public shareMin = Math.pow(10, this.sharePrecision * -1);
    public shareStep = this.shareMin;

    // new grant variables
    public totalAvailableRows = 0;
    public currentDisplayedRows = [];
    public preselectedGrantees = { rows: [] };
    public isGranteeListTouched = false;

    public processAward = {};

    public processPerformanceAward = {};
    public processEventsFilters = {};
    public processInterimSelectedAward = {};
    public selectedEventType = "";
    public selectedModel = null;
    public performanceFactor = null;

    public processPerfAwardFilters = {};

    public perfSchedulesOverrides: admin.grants.PerformanceCycle[] = [];
    public vestDatesOverrides: Date[] = [];
    // for Performance NQ Vesting (1), vest with release (2), vest with deferral (3), CPSU Payout with Release 
    public vestBeginDate = new Date("1/1/1990");
    public vestEndDate = new Date();

    // for Performance Banking (0), vest with deferral, vest with release, CPSU Payout with Release (4), deferred release (5)
    public grantTypes = "";

    // for Performance Banking
    public beginDate = new Date("1/1/1990");
    public endDate = new Date();
    //for Performance OverrideCancellation Date 
    public overridecancellationDate = "";
    // for performance view records
    public perfGrantNumber = null;

    public enableRetirementEligibilityRule = this.$localStorage.userProfileLocal.enableRetirementEligibilityRule;
    public isHybridModelEnabled = this.$localStorage.userProfileLocal.enabledHybridModel;
  //  public enableCustomExpensingDate = this.$localStorage.userProfileLocal.enableCustomExpensingDate;
    public enableResidualCarryForward = this.$localStorage.userProfileLocal.enableResidualCarryForward;

    public enableDividendProcessingNextgen = this.$localStorage.userProfileLocal.dividendProcessingNextgenEnabled;

    public maskingRestrictions = this.$localStorage.userProfileLocal.maskingRestrictions;
    public accessRestrictions = this.$localStorage.userProfileLocal.accessRestrictionConfigurations;

    static readonly $inject = [
        "grantGateway",
        "gatewaySvc",
        "$q",
        "$localStorage",
        "$sessionStorage",
    ];

    constructor(
        private readonly grantGateway: GrantGateway,
        private readonly gatewaySvc: GatewayService,
        private readonly $q: ng.IQService,
        private readonly $localStorage: LocalStorageService,
        private readonly $sessionStorage: ngStorage.StorageService
    ) {
        if (this.showPIU) {
            this.awardOptions.grantTypes.push("PIU");
        }

        if (!$localStorage.userProfileLocal.enabledHybridModel) {
            this.awardOptions.performanceAwardTypes = ["Multiplier", "Banking"];
        }

        // entry point init
        this.createDefaultGrant();
    }

    public get useMulticurrencyLayout() {
        // Per requirements, the multicurrency layout is applicable for ISO/NQSO/PNQ, 
        // that is StockOptions excluding SSAR and CSAR.
        return ["ISO", "NQSO", "PNQ"].indexOf(this.grant.awardType) >= 0
            && this.grant.stockExchangeCurrency // security currency
            && this.isMultiCurrencyEnabled;
    }

    public get IsPerformanceHybridEnabled() {
        return this.grant.isPerformanceHybridEnabled;
    }

    public get isMultiCurrencyEnabled() {
        return this.$localStorage.userProfileLocal.foreignExchangeRateEnabled
            && this.$localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
            && this.$localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
    }
    public get isGrantTransferEnabled() {
        return this.$localStorage.userProfileLocal.grantTransfersEnabled;
    }

    public isComponentMasked(componentName) {
        return this.maskingRestrictions.includes(componentName);
    }

    public isTabReadOnly(groupId) {
        return this.accessRestrictions.readonlyGroups.includes(groupId);
    }

    public isFieldReadonly(fieldId) {
        return this.accessRestrictions.readonlyFields.includes(fieldId);
    }

    public isGroupMasked(groupId) {
        return this.accessRestrictions.maskedGroups.includes(groupId);
    }

    public translateLongTimeUnit(code: string) {
        switch (code) {
            case 'D':
                code = "DAY(S)";
                break;
            case 'M':
                code = "MONTH(S)";
                break;
            case 'Q':
                code = "QUARTER(S)";
                break;
            case 'Y':
                code = "YEAR(S)"
                break;
        }

        return code;
    }

    public initOptionsFn(isNew) {

        const optionsPromise = this.grantGateway.getAwardOptions();
        optionsPromise.then((result) => {

            this.awardOptions.plans = result.plans;
            this.awardOptions.crmPlans = angular.copy(result.plans);
            this.awardOptions.basePlans = angular.copy(result.plans);
            this.awardOptions.vestingTemplates = [];
            this.awardOptions.singleSegmentVestingTemplates = [];
            this.awardOptions.nonBankingVestingTemplates =
                []; // vesting templates for cancel/replace grant page, for non-banking performance grant type 
            this.awardOptions.grantPackageCodes = [];
            this.awardOptions.performanceSchedules = [];
            this.awardOptions.cancelReplacePerformanceSchedules =
                []; // used to store the performance schedules for cancel/replace 
            this.awardOptions.awardLabels = [];
            this.awardOptions.vestingTemplates = result.vestingTemplates;

            this.checkCustomVestingTemplate(isNew);

            // this will be overridden by singleSegmentVestingTemplates if performance grant type is banking, so deep copy it.
            this.awardOptions.nonBankingVestingTemplates = angular.copy(result.vestingTemplates);

            this.awardOptions.vestingTemplates.forEach((template) => {

                if (template.vestingTemplateSegments &&
                    template.vestingTemplateSegments.length === 1 &&
                    template.vestingTemplateSegments[0].vestFrequency === 'Once at End') {
                    this.awardOptions.singleSegmentVestingTemplates.push(template);
                }
            });

            let gpcItems = this.gatewaySvc.propToArray(result.grantPackageCodes);
            //sort alphabetically
            gpcItems = _.sortBy(gpcItems, 'value');
            gpcItems.forEach((item) => {
                item.id = parseInt(item.id);
                this.awardOptions.grantPackageCodes.push(item);
            });
            const perfItems = result.performanceSchedules;
            perfItems.forEach((item) => {
                item.id = parseInt(item.id);
                item.value = item.cycleScheduleName;
                this.awardOptions.performanceSchedules.push(item);
            });

            this.awardOptions.cancelReplacePerformanceSchedules =
                angular.copy(this.awardOptions.performanceSchedules);
            this.awardOptions.awardLabels = result.awardLabels;
            this.isLoadingDetails = false;
        });
        return optionsPromise;
    }

    private taxGroupsOptionsCache = [] as LookupValue[];
    private cacheTaxGroupsForEmptySearchTerm() {
        return this.getAvailableTaxGroups().then(x => this.taxGroupsOptionsCache = x);
    }

    public getperfSchedulesOverrides(perfCycleSegments: any[]): any[] {
        const uniquePerfScheduleIds = Array.from(new Set(perfCycleSegments.map(item => ({id: item.performanceScheduleId, vestDate: item.vestDate}))));

        const customPerfSchedules = uniquePerfScheduleIds
            .map((uniquePerfSchedule: any) => { 
                const perfSchedule = this.awardOptions.performanceSchedules.find(schedule => schedule.id === uniquePerfSchedule.id);
                return perfSchedule ? { ...perfSchedule, vestDate: uniquePerfSchedule.vestDate}: null;
            })
            .filter(schedule => schedule !== null)
            .map((perfSchedule) => ({
                id: perfSchedule.id,
                cycleScheduleName: perfSchedule.cycleScheduleName,
                vestDate: perfSchedule.vestDate,
            }));

        return customPerfSchedules;
    }

    public getvestDatesOverrides(vestingSegments: any[]): any[] {
        const allVestingSegments = this.grant.vestingSchedules.flatMap(schedule => schedule.vestingSegments);
        return Array.from(new Set(allVestingSegments.map(segment => segment.vestDate)));
    }

    public initialize() {

        if (this.isInitialized.initialized === true) {
            return null;
        }

        this.initOptionsFn(false);
        const dataPromises = {} as admin.grants.IGrantPromise;
        if (this.isPerformanceAward) {

            dataPromises.grant = this.grantGateway.getPerformanceAward(this.grantId);
            dataPromises.taxableEvents = this.grantGateway.getTaxableEvents(this.grantId);
            dataPromises.securityTransactions = this.grantGateway.getSecurityTransactions(this.grantId);
            dataPromises.dividendEquivalents = this.grantGateway.getDividendEquivalents(this.grantId);
            dataPromises.piuRepurchaseEvents = this.grantGateway.getPiuRepurchaseEvents(this.grantId);
            dataPromises.dividendEquivalentsCashAccrued = this.grantGateway.getDividendEquivalentsCashAccrued(this.grantId);

        } else if (this.isAward) {

            dataPromises.grant = this.grantGateway.getAward(this.grantId);
            dataPromises.taxableEvents = this.grantGateway.getTaxableEvents(this.grantId);
            dataPromises.securityTransactions = this.grantGateway.getSecurityTransactions(this.grantId);
            dataPromises.dividendEquivalents = this.grantGateway.getDividendEquivalents(this.grantId);
            dataPromises.piuRepurchaseEvents = this.grantGateway.getPiuRepurchaseEvents(this.grantId);
            dataPromises.dividendEquivalentsCashAccrued = this.grantGateway.getDividendEquivalentsCashAccrued(this.grantId);

        } else if (this.isPerformanceOption) {

            dataPromises.grant = this.grantGateway.getPerformanceGrant(this.grantId);
            dataPromises.exercises = this.grantGateway.getExercises(this.grantId);

        } else if (this.isOption) {

            dataPromises.grant = this.grantGateway.getGrant(this.grantId);
            dataPromises.exercises = this.grantGateway.getExercises(this.grantId);
            dataPromises.isodds = this.grantGateway.getISODDs(this.grantId);

        } else {
            // default empty object
            this.createDefaultGrant();
            this.isInitialized.initialized = true;
            return null;
        }

        dataPromises.transfers = this.grantGateway.getTransferGrants(this.grantId);
        dataPromises.taxGroups = this.cacheTaxGroupsForEmptySearchTerm();

        const getListOfValues = (grantAttribute) => {
            let listOfValues = grantAttribute.listOfValues;
            if (grantAttribute.listValue && grantAttribute.value) {
                listOfValues = grantAttribute.listOfValues.find(item => item.value === grantAttribute.value)
                    ? grantAttribute.listOfValues
                    : [...grantAttribute.listOfValues, { id: 0, value: grantAttribute.value }];
            }
            if (grantAttribute.listValue && grantAttribute.dataTypeId === this.grantAttributeDataType.Number) {

                return listOfValues.sort((a, b) => parseFloat(a.value) - parseFloat(b.value))
            }
            if (grantAttribute.listValue && grantAttribute.dataTypeId === this.grantAttributeDataType.Text) {

                return listOfValues.sort();
            }
            return listOfValues;
        }

        this.$q.all(dataPromises).then((results: any) => {

            // store grant
            this.grant = results.grant;
            this.originalGrantAttributes = angular.copy(results.grant.grantAttributes);
            if (results.grant.grantAttributes) {
                this.grantAttributes = results.grant.grantAttributes.map(grantAttribute => {
                    return {
                        ...grantAttribute,
                        listOfValues: getListOfValues(grantAttribute),
                        value: grantAttribute.dataTypeId === this.grantAttributeDataType.Date &&
                            grantAttribute.value !== undefined ? new Date(grantAttribute.value) : grantAttribute.value,
                        isDirty: false
                    };
                });
            }
            this.grant.cancellations.forEach((item) => {
                item.displayCancellationDate = item.cancellationDate;
                item.cancellationDate = new Date(item.cancellationDate);
                item.displaySysEntryDate = item.systemEntryDate;
                item.systemEntryDate = new Date(item.systemEntryDate);
                item.displayEffectiveDate = item.effectiveDate;
                item.effectiveDate = new Date(item.effectiveDate);
            });
            if (this.grant.performanceCycleSegments) {
                this.grant.performanceCycleSegments.forEach((item) => {
                    if (item.datePerformanceFactorApplied) {
                        item.datePerformanceFactorApplied = moment(new Date(item.datePerformanceFactorApplied))
                            .format('MM/DD/YYYY');
                    } else {
                        item.datePerformanceFactorApplied = "";
                    }

                });
                if (this.grant.isHybridModel && !this.grant.performanceCycleSegmentsHybridCopy) {
                    this.grant.performanceCycleSegmentsHybridCopy = angular.copy(this.grant.performanceCycleSegments);
                    this.grant.performanceCycleSegmentsHybridCopy.forEach(value => {
                        value.vestDate = new Date(value.vestDate);
                        value.unit = this.translateLongTimeUnit(value.unit);
                        value.cycleBeginDate = new Date(value.cycleBeginDate);
                        value.cycleEndDate = new Date(value.cycleEndDate);
                    });
                }
                this.perfSchedulesOverrides = this.grant.isHybridModel ? this.getperfSchedulesOverrides(this.grant.performanceCycleSegments) : null;
            }
            this.grant.accountingCreateDate = new Date(this.grant.accountingCreateDate);
            if (this.grant.piuPerformanceTrueUpProcessedDate) {
                this.grant.piuPerformanceTrueUpProcessedDate = new Date(this.grant.piuPerformanceTrueUpProcessedDate);
                this.isPerformanceTrueupProcessed = true;
            } else {
                this.isPerformanceTrueupProcessed = false;
            }
            this.grant.grantDate = new Date(this.grant.grantDate);
            this.grant.dividenEquivalentIsStockDeuAvailable = false;
            if (this.grant.grantActionStatusChangedByDate) {
                this.grant.grantActionStatusChangedByDate =
                    moment(new Date(this.grant.grantActionStatusChangedByDate)).format('MM/DD/YYYY h:mm a');
            }
            if (this.grant.grantActionDate) {
                this.grant.grantActionDate = new Date(this.grant.grantActionDate);
            }
            if (this.grant.exerciseExpirationDate) {
                this.grant.exerciseExpirationDate = new Date(this.grant.exerciseExpirationDate);
            }
            if (!this.grant.dividendEquivalentType) {
                this.grant.dividendEquivalentType = 'N/A';
            }
            if (this.grant.dividendEquivalentType === 'Cash Payout') {
                this.grant.dividendEquivalentType = 'Cash';
            }

            if (['CPSU', 'CPSUM', 'CPSUB', 'CRSU', 'PSU', 'PSUM', 'PSUB', 'RSU'].indexOf(this.grant.awardType) >=
                0) {
                const promise = this.grantGateway.getDividendEquivalentOptions(this.grant.planId);
                promise.then((divConfig) => {
                    let awardType;

                    if (divConfig.data.length > 0) {
                        divConfig.data.forEach((item) => {
                            if (item.hasOwnProperty('dividendEquivalentType') &&
                                !angular.isUndefined(item['dividendEquivalentType']) &&
                                item['dividendEquivalentType'] === 'Cash Payout') {
                                item['dividendEquivalentType'] = 'Cash';
                            }
                        });
                    }

                    if (this.grant.awardType === 'CPSUM' || this.grant.awardType === 'CPSUB') {
                        awardType = 'CPSU';
                    } else if (this.grant.awardType === 'PSUM' || this.grant.awardType === 'PSUB') {
                        awardType = 'PSU';
                    } else {
                        awardType = this.grant.awardType;
                    }

                    const planDivEquiSetting =
                        _.find(divConfig.data,
                            (item: any) => { return item.awardType === awardType; });

                    if (planDivEquiSetting) {
                        const divOptions = [];
                        if (planDivEquiSetting.dividendEquivalentType === 'N/A') {
                            divOptions.push('N/A');
                            if (this.grant.dividendEquivalentType !== planDivEquiSetting.dividendEquivalentType) {
                                divOptions.push(this.grant.dividendEquivalentType);
                            }
                        } else if (planDivEquiSetting.dividendEquivalentType === 'Cash') {
                            divOptions.push('N/A');
                            if (this.grant.dividendEquivalentType === 'Either Cash Or Stock') {
                                divOptions.push('Either Cash Or Stock');
                            }
                            divOptions.push('Cash');
                            if (this.grant.dividendEquivalentType === 'Stock') {
                                divOptions.push('Stock');
                            }
                        } else if (planDivEquiSetting.dividendEquivalentType === 'Stock') {
                            divOptions.push('N/A');
                            if (this.grant.dividendEquivalentType === 'Either Cash Or Stock') {
                                divOptions.push('Either Cash Or Stock');
                            }
                            if (this.grant.dividendEquivalentType === 'Cash') {
                                divOptions.push('Cash');
                            }
                            divOptions.push('Stock');
                        } else {
                            divOptions.push('N/A');
                            divOptions.push('Either Cash Or Stock');
                            divOptions.push('Cash');
                            divOptions.push('Stock');
                        }

                        this.awardOptions.divEquivalentConfigs = divOptions;
                    }

                    const isStockDeu = this.grant.dividendEquivalents.some((item) => {
                        return item.payoutType === 'Stock';
                    });
                    this.grant.dividenEquivalentIsStockDeuAvailable =
                        this.grant.dividendEquivalents.length === 0 || isStockDeu;
                });
            } else {
                this.awardOptions.divEquivalentConfigs = [];
                this.awardOptions.divEquivalentConfigs.push('N/A');
            }

            // If there are no grant code labels then defines the default labels 
            if (this.grant.grantCodes) {
                const grantCodes = [];
                for (let i = 1; i <= 10; i++) {
                    let grantItem = null;
                    for (let k = 0; k < this.grant.grantCodes.length; k++) {
                        if (this.grant.grantCodes[k].objectKey &&
                            this.grant.grantCodes[k].objectKey === "GRANTCODE" + i) {
                            grantItem = this.grant.grantCodes[k];
                            break;
                        }
                    }
                    if (grantItem === null) {
                        grantItem = {
                            objectKey: "GRANTCODE" + i,
                            controlType: "text",
                            isChecked: false,
                            isRequired: false,
                            objectValue: "GRANT FIELD " + i
                        };
                    }
                    grantCodes.push(grantItem);
                }
                this.grant.grantCodes = grantCodes;
            }

            if (this.grant.connectorKeyValues) {
                const connectorKeyValues = [];
                let grantItem = null;
                for (let k = 0; k < this.grant.connectorKeyValues.length; k++) {
                    if (this.grant.connectorKeyValues[k].objectKey.length > 0) {
                        grantItem = this.grant.connectorKeyValues[k];
                        connectorKeyValues.push(grantItem);
                    }
                }
                this.grant.connectorKeyValues = connectorKeyValues;
            }

            if (this.grant.optionExpirationDate) {
                this.grant.optionExpirationDate = new Date(this.grant.optionExpirationDate);
            }
            if (this.grant.awardExpirationDate) {
                this.grant.awardExpirationDate = new Date(this.grant.awardExpirationDate);
            }
            if (this.grant.systemEntryDate) {
                this.grant.systemEntryDate = new Date(this.grant.systemEntryDate);
            }
            if (this.grant.vestingStartDate) {
                this.grant.vestingStartDate = new Date(this.grant.vestingStartDate);
            }
            if (this.grant.doNotExpense) {
                this.grant.doNotExpense = this.grant.doNotExpense;
            }
            if (this.grant.filingDate83b) {
                this.grant.filingDate83b = new Date(this.grant.filingDate83b);
            }
            if (this.grant.retirementEligibilityDate) {
                this.grant.retirementEligibilityDate = new Date(this.grant.retirementEligibilityDate);
            }
            if (this.grant.taxationREDate) {
                this.grant.taxationREDate = new Date(this.grant.taxationREDate);
            }
            if (this.grant.suspenseEffectiveDate) {
                this.grant.suspenseEffectiveDate = new Date(this.grant.suspenseEffectiveDate);
            }
            if (this.grant.suspenseReleaseDate) {
                this.grant.suspenseReleaseDate = new Date(this.grant.suspenseReleaseDate);
            }
            if (this.grant.releaseDateAfterDeferral) {
                this.grant.releaseDateAfterDeferral = new Date(this.grant.releaseDateAfterDeferral);
            }
            if (this.grant.equityHolder.equityHolderCompanyInfo.terminationDate) {
                this.grant.equityHolder.equityHolderCompanyInfo.terminationDate =
                    new Date(this.grant.equityHolder.equityHolderCompanyInfo.terminationDate);
            }
            if (this.grant.equityHolder.equityHolderCompanyInfo.hireDate) {
                this.grant.equityHolder.equityHolderCompanyInfo.hireDate =
                    new Date(this.grant.equityHolder.equityHolderCompanyInfo.hireDate);
            }
            if (this.grant.piuDistributionMethod) {
                this.piuPlanDistributionMethod = this.grant.piuDistributionMethod;
            }
            if (this.grant.enablePiu) {
                this.enablePiu = this.grant.enablePiu;
            }

            // store taxableEvent
            if (results.taxableEvents) {
                this.grant.taxableEvents = results.taxableEvents.data;
            }

            // store security transaction
            if (results.securityTransactions) {
                this.grant.securityTransactions = results.securityTransactions.data;
            }

            // store dividend 
            if (results.dividendEquivalents) {
                this.grant.dividendEquivalents = results.dividendEquivalents.data;
            }

            if (results.dividendEquivalentsCashAccrued) {
                this.grant.dividendEquivalentsCashAccrued = results.dividendEquivalentsCashAccrued.data;
            }

            // PIU repurchase events
            if (results.piuRepurchaseEvents) {
                this.grant.piuRepurchaseEvents = results.piuRepurchaseEvents.data;
            }

            // store exercise
            if (results.exercises) {
                this.grant.exercises = results.exercises.data;
            }

            // store transfers
            if (results.transfers) {
                this.grant.transfers = results.transfers.data;
            }

            // store ISODDs
            if (results.isodds) {
                results.isodds.data.forEach((item) => {

                    item.exerciseDate = item.exerciseDate ? new Date(item.exerciseDate) : null;
                    item.dispositionDate = item.dispositionDate ? new Date(item.dispositionDate) : null;
                });
                this.grant.isoDisqualifyingDispositions = results.isodds.data;

            }

            if (this.grant.vestingSchedules) {

                this.schedule.effectiveDate = new Date();
                this.schedule.awardNumber = this.grant.awardNumber;
                this.schedule.vestingSchedules = [];

                this.grant.vestingSchedules.forEach((itemSchedule) => {
                    const vestingSchedule = {} as admin.grants.IVestingSchedule;
                    vestingSchedule.id = itemSchedule.id;
                    vestingSchedule.awardId = itemSchedule.awardId;
                    vestingSchedule.shares = itemSchedule.shares;
                    vestingSchedule.vestingStart = itemSchedule.vestingStart;
                    vestingSchedule.isOriginal = itemSchedule.isOriginal;
                    vestingSchedule.isGAAPModified = itemSchedule.isGAAPModified;
                    vestingSchedule.isISONonComplicance = itemSchedule.isISONonComplicance;
                    vestingSchedule.isAwardLocked = itemSchedule.isAwardLocked;
                    vestingSchedule.isPerformanceStockOptionsLocked =
                        itemSchedule.isPerformanceStockOptionsLocked;
                    vestingSchedule.lockAll = itemSchedule.lockAll;
                    vestingSchedule.grantType = itemSchedule.grantType;
                    vestingSchedule.vestingSegments = [];

                    if (itemSchedule.vestingSegments) {
                        itemSchedule.vestingSegments.forEach((itemSegment) => {
                            const segment = {} as admin.grants.IVestingSegment;
                            segment.segmentNumber = itemSegment.segmentNumber;
                            segment.shares = itemSegment.shares;
                            segment.retirementEligibleShares = itemSegment.retirementEligibleShares;
                            segment.vestDate = new Date(itemSegment.vestDate);
                            segment.vestFrequency = itemSegment.vestFrequency;
                            segment.datePerformanceFactorApplied = itemSegment.datePerformanceFactorApplied;
                            segment.processed = itemSegment.processed;
                            segment.cancelledShares = itemSegment.cancelledShares;
                            segment.noDeleteRequired = false;
                            this.grantLastVestDate = segment.vestDate;
                            vestingSchedule.vestingSegments.push(segment);
                        });
                    }
                    this.schedule.vestingSchedules.push(vestingSchedule);
                });

                this.vestDatesOverrides = this.getvestDatesOverrides(this.grant.vestingSchedules).map(dateStr => new Date(dateStr));
            }

            // set up data for vesting templates 
            if (this.grant.performanceAwardType) {

                if (this.grant.performanceAwardType === 'Banking' && !this.grant.isHybridModel || this.grant.awardType === 'PNQ') {
                    this.awardOptions.vestingTemplates =
                        angular.copy(this.awardOptions.singleSegmentVestingTemplates);
                } else if (this.grant.performanceAwardType === 'Multiplier') {
                    this.grant.originialPerformanceScheduleId = this.grant.performanceScheduleId;

                    this.awardOptions.performanceSchedules = angular.copy(this.awardOptions.vestingTemplates);
                    this.grant.performanceScheduleId = this.grant.vestingTemplateId;

                    this.awardOptions.performanceSchedules.forEach((performanceSchedule) => {
                        performanceSchedule.value = performanceSchedule.scheduleName;
                    });
                    this.awardOptions.performanceSchedules.unshift({
                        id: 0,
                        value: "-- Custom --",
                        scheduleName: "-- Custom --"
                    });
                }
            }

            this.checkCustomVestingTemplate(false);

            if (this.grant.awardType === 'PIU' && (this.grant.repurchases.length > 0 || (this.grant.taxableEvents.length > 0 && this.grant.taxableEvents.find(x => x.taxEventType != '83b') !== undefined))) {
                this.isPiuDistributionDisabled = true;
            }

            // Initialize mobility settings
            this.grant.mobilitySetting = this.grant.mobilitySetting < 1 ? 1 : this.grant.mobilitySetting;
            this.isInitialized.initialized = true;
        });

        return dataPromises;
    }

    public showResidualsForDEU = () => {
        if (this.grant.awardType === admin.grants.AwardType.CRSU || this.grant.awardType === admin.grants.AwardType.RSU
            || this.grant.awardType === admin.grants.AwardType.PSU || this.grant.awardType === admin.grants.AwardType.PSUM
            || this.grant.awardType === admin.grants.AwardType.PSUB)
            return true;
        else
            return false;
    }

    public assignAwardType(awardType, isPerformance) {
        switch (awardType) {
            case 'CPSUB':
                this.updateGrantSettings(true, true, false, false, false);
                break;
            case 'CPSUM':
                this.updateGrantSettings(true, true, false, false, false);
                break;
            case 'CPSUH':
                this.updateGrantSettings(true, true, false, false, true);
                break;
            case 'CRSU':
                this.updateGrantSettings(true, false, false, false, false);
                break;
            case 'CSAR':
                this.updateGrantSettings(false, false, true, false, false);
                break;
            case 'ISO':
                this.updateGrantSettings(false, false, true, false, false);
                break;
            case 'NQSO':
                this.updateGrantSettings(false, false, true, false, false);
                break;
            case 'PNQ':
                this.updateGrantSettings(false, false, true, true, false);
                break;
            case 'PSSB':
                this.updateGrantSettings(true, true, false, false, false);
                break;
            case 'PSSM':
                this.updateGrantSettings(true, true, false, false, false);
                break;
            case 'PSSH':
                this.updateGrantSettings(true, true, false, false, true);
                break;
            case 'PSUB':
                this.updateGrantSettings(true, true, false, false, false);
                break;
            case 'PSUM':
                this.updateGrantSettings(true, true, false, false, false);
                break;
            case 'PSUH':
                this.updateGrantSettings(true, true, false, false, true);
                break;
            case 'A':
            case 'RSA':
                this.updateGrantSettings(true, false, false, false, false);
                break;
            case 'RSP':
                this.updateGrantSettings(true, false, false, false, false);
                break;
            case 'U':
            case 'RSU':
                this.updateGrantSettings(true, false, false, false, false);
                break;
            case 'SSAR':
                this.updateGrantSettings(false, false, true, false, false);
                break;
            case 'PIU':
            case 'PPIU':
                this.updateGrantSettings(true, isPerformance, false, false, false);
                break;
            default:
                this.updateGrantSettings(false, false, false, false, false);
        }
    }

    /**
     * @deprecated Use 'companyShare' filter, see @type{IFilterCompanyShare}
     */
    public formatShareNumber() {
        return 'formatNumberLocale:' + this.sharePrecision;
    }

    public get priceCellFilter() {
        return this.grant.stockExchangeCurrency
            ? `customCurrency | suffix:'${this.grant.stockExchangeCurrency}'`
            : 'customCurrency';
    }
    public get priceCellFilterwithdecimalPrecision() {
        return this.grant.stockExchangeCurrency
            ? `number: 2 | customCurrency | suffix:'${this.grant.stockExchangeCurrency}'`
            : 'number: 2 | customCurrency';
    }

    // get participant list
    public getParticipantList(pageSize, pageNum, asOfDate, filters, sort) {
        const participantListPromise =
            this.grantGateway.getParticipantListPromise(pageSize, pageNum, asOfDate, filters, sort);
        return participantListPromise;
    }

    public getGrantAttributesForAutocomplete() {
        return this.grantGateway.getGrantAttributesForAutocomplete();
    }

    public getResidenceAddressHistory(equityHolderId) {
        const getPromise = this.grantGateway.getResidenceAddressHistory(equityHolderId);
        return getPromise;
    }

    public getDocuments(grantPackageCodeId) {
        const getPromise = this.grantGateway.getDocuments(grantPackageCodeId);
        return getPromise;
    }

    public getDocumentFile(documentId, viewGrantPackage, grantId, grantType) {
        const getPromise = this.grantGateway.getDocumentFile(documentId, viewGrantPackage, grantId, grantType);
        return getPromise;
    }

    public initializeForNewGrant() {
        this.initOptionsFn(true);
        this.createDefaultGrant();
        //set the following properties to empty for required field validations
        this.grant.planId = "";
        this.grant.vestingTemplateId = "";
    }

    public initForRSViewProcessEvents() {
        this.isInitialized.intialized = false;

        const getOptionPromise = this.grantGateway.getEventOptionsForRS();
        getOptionPromise.then((result) => {
            const eventItems = this.gatewaySvc.propToArray(result.eventTypes);
            eventItems.forEach((item) => {
                item.id = item.id;
                this.awardOptions.RSEventTypes.push(item);
            });

            this.isInitialized.intialized = true;

        });
    }

    public initForPerformanceEvents() {
        this.isInitialized.intialized = false;

        const getOptionPromise = this.grantGateway.getEventTypesForPerf();
        getOptionPromise.then((result) => {
            const eventItems = this.gatewaySvc.propToArray(result.eventTypes);
            eventItems.forEach((item) => {
                item.id = Number(item.id);
                if (!this.isHybridModelEnabled && item.id === 0) item.value = 'Performance Banking'
                this.awardOptions.performanceEventTypes.push(item);
            });

            var modelItems = this.gatewaySvc.propToArray(result.performanceModel);
            this.awardOptions.performanceAwardTypes = [];
            modelItems.forEach((item) => {
                item.id = Number(item.id);
                this.awardOptions.performanceAwardTypes.push(item);
            });

            var modelItems = this.gatewaySvc.propToArray(result.overrideAcctEffectiveDateTypes);
            this.awardOptions.overrideAcctEffectiveDateTypes = [];
            modelItems.forEach((item) => {
                item.id = Number(item.id);
                this.awardOptions.overrideAcctEffectiveDateTypes.push(item);
            });

            this.isInitialized.intialized = true;

        });
    }

    initPiuEvents = () => {
        this.isInitialized.intialized = false;
        this.processAward = {};
        this.processPerformanceAward = {};

        this.selectedEventType;

        const getOptionPromise = this.grantGateway.getEventTypesForPiu();
        getOptionPromise.then((result) => {
            const eventItems = this.gatewaySvc.propToArray(result.eventTypes);
            eventItems.forEach((item) => {
                item.id = Number(item.id);
                this.awardOptions.piuEventTypes.push(item);
            });

            var modelItems = this.gatewaySvc.propToArray(result.performanceModel);
            this.awardOptions.performanceAwardTypes = [];
            modelItems.forEach((item) => {
                item.id = Number(item.id);
                this.awardOptions.performanceAwardTypes.push(item);
            });

            var modelItems = this.gatewaySvc.propToArray(result.overrideAcctEffectiveDateTypes);
            this.awardOptions.overrideAcctEffectiveDateTypes = [];
            modelItems.forEach((item) => {
                item.id = Number(item.id);
                this.awardOptions.overrideAcctEffectiveDateTypes.push(item);
            });

            this.isInitialized.intialized = true;
        });
    }

    public getAwardSharesOutstanding(awardId, asOfDate) {
        const sharesOutstandingPromise = this.grantGateway.getAwardSharesOutstanding(awardId, asOfDate);
        return sharesOutstandingPromise;
    }

    public getOptionsSharesOutstanding(awardId, asOfDate) {
        const sharesOutstandingPromise = this.grantGateway.getOptionsSharesOutstanding(awardId, asOfDate);
        return sharesOutstandingPromise;
    }

    public getMarketPrice(asOfDate, stockOptionPlanId, grantType) {
        const marketPricePromise = this.grantGateway.getMarketPrice(asOfDate, stockOptionPlanId, grantType);
        return marketPricePromise;
    }

    public getPlan(planId) {
        const getPromise = this.grantGateway.getPlan(planId);
        return getPromise;
    }

    private updateGrantSettings(isAward, isPerformanceAward, isOption, isPerformanceOption, isHybridModel) {
        this.isAward = isAward;
        this.isPerformanceAward = isPerformanceAward;
        this.isOption = isOption;
        this.isPerformanceOption = isPerformanceOption;
        this.grant.isHybridModel = isHybridModel;
    }

    private checkCustomVestingTemplate(isNew) {
        const isCustomTemplate = !_.any(this.awardOptions.vestingTemplates,
            (item: any) => { return item.id === this.grant.vestingTemplateId; }) || (this.grant.vestingTemplateId === 0);
        if ((this.awardOptions.vestingTemplates.length === 0 || isCustomTemplate) && !isNew) {
            this.grant.originaVestingTemplateId = 0;
            if (this.awardOptions.vestingTemplates.length === 0 || (this.awardOptions.vestingTemplates.length > 0 && this.awardOptions.vestingTemplates[0].id !== 0))
                this.awardOptions.vestingTemplates.unshift({
                    id: 0,
                    value: "-- Custom --",
                    scheduleName: "-- Custom --"
                } as any);
        }
        else {
            if (this.awardOptions.vestingTemplates.length > 0 && this.awardOptions.vestingTemplates[0].id === 0)
                this.awardOptions.vestingTemplates.shift();
            this.grant.originaVestingTemplateId = angular.copy(this.grant.vestingTemplateId);
        }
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
        this.grant.forfeitureMethod = '';
        this.grant.equityHolder = {} as any;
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
        this.grant.mobilityEnabled = false;
        this.grant.mobilitySetting = 1;
        this.grant.opted83bElection = false;
        this.grant.optionExpirationDate = null;
        this.grant.awardExpirationDate = null;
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
        this.grant.useCustomExpensingDate = false;
        this.grant.doNotExpense = false;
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
        this.grant.customExpensingDates = this.grant.customExpensingDates || [];
        this.grant.expenseAllocation = "";
        this.grant.straightLineExpensingMethod = "";
        this.grant.terminationDetails = {
            terminationDate: null,
            terminationAction: null,
            terminationReason: null,
            gracePeriod: null,
            gracePeriodUnit: null,
            expiration: null,
            expirationUnit: null
        };
    }

    public showTaxGroups = () => {
        return this.taxGroupsOptionsCache?.length || this.grant?.taxGroup;
    }

    public getTaxGroups = (searchText: string) => {
        const promise = searchText
            ? this.getAvailableTaxGroups(searchText)
            : this.$q.resolve(this.taxGroupsOptionsCache);
        return promise;
    };

    public getAvailableTaxGroups(searchText?: string) {
        return this.getLookUpCategoryValues(38 /*LookupCategory.TaxGroup*/, searchText, 10).then(res => {
            return res.data.lookupValues;
        });
    };

    public getLookUpCategoryValues(categoryId: number, searchText?: string, limit?: number) {
        var getLookUpCategoryValuesPromise = this.grantGateway.getLookUpCategoryValues(categoryId, searchText, limit);
        return getLookUpCategoryValuesPromise;
    }

    public validateIso422d(grantId) {
        const isValidPromise = this.grantGateway.validateIso422d(grantId);
        return isValidPromise;
    }

    // create new stock options
    public createISO(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
        const createPromise =
            this.grantGateway.createISO(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422);
        return createPromise;
    }

    public createNQSO(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createNQSO(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createSSAR(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createSSAR(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createCSAR(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createCSAR(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    // create new restricted awards
    public createRSU(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createRSU(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createRSA(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createRSA(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createRSP(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createRSP(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createCRSU(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createCRSU(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createPIU(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPIU(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    // create new performance awards
    public createCPSUB(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createCPSUB(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createCPSUM(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createCPSUM(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createPSSB(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPSSB(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createPSSM(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPSSM(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createPSUB(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPSUB(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createPSUM(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPSUM(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    public createPPIU(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPPIU(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    // Delete grants
    public deleteOption(grantId) {
        const deletePromise = this.grantGateway.deleteOption(grantId);
        return deletePromise;
    }

    public deletePerformanceOption(grantId) {
        const deletePromise = this.grantGateway.deletePerformanceOption(grantId);
        return deletePromise;
    }

    public deleteRestrictedAward(grantId) {
        const deletePromise = this.grantGateway.deleteRestrictedAward(grantId);
        return deletePromise;
    }

    public deletePerformanceAward(grantId) {
        const deletePromise = this.grantGateway.deletePerformanceAward(grantId);
        return deletePromise;
    }

    public deleteProfitInterest = (grantId, performanceAwardType) => {
        let deletePromise;
        if (["Multiplier", "Banking"].indexOf(performanceAwardType) >= 0) {
            deletePromise = this.grantGateway.deletePpiuAward(grantId);
        } else {
            deletePromise = this.grantGateway.deletePiuAward(grantId);
        }
        return deletePromise;
    }

    // create performance options
    public createPNQ(newGrantDTO, isValidateOnly, isCancelReplace = void 0) {
        const createPromise = this.grantGateway.createPNQ(newGrantDTO, isValidateOnly, isCancelReplace);
        return createPromise;
    }

    // isodd CRUD
    public createISODD(awardId, isoddDTO) {
        const createPromise = this.grantGateway.createISODD(awardId, isoddDTO);
        return createPromise;
    }

    public getISODDs(awardId) {
        const getPromise = this.grantGateway.getISODDs(awardId);
        return getPromise;
    }

    public updateISODD(awardId, isoddId, isoddDTO) {
        const updatePromise = this.grantGateway.updateISODD(awardId, isoddId, isoddDTO);
        return updatePromise;
    }

    public deleteISODD(awardId, isoddId) {
        const deletePromise = this.grantGateway.deleteISODD(awardId, isoddId);
        return deletePromise;
    }

    // grant udpate functions
    // performance option update
    public updatePNQ(grantId, pnqObj) {
        const updatePromise = this.grantGateway.updatePNQ(grantId, pnqObj);
        return updatePromise;
    }

    // restricted awards update
    public updateRSU(grantId, rsuObj) {
        const updatePromise = this.grantGateway.updateRSU(grantId, rsuObj);
        return updatePromise;
    }

    public updateRSA(grantId, rsaObj) {
        const updatePromise = this.grantGateway.updateRSA(grantId, rsaObj);
        return updatePromise;
    }

    public updateRSP(grantId, rspObj) {
        const updatePromise = this.grantGateway.updateRSP(grantId, rspObj);
        return updatePromise;
    }

    public updateCRSU(grantId, crsuObj) {
        const updatePromise = this.grantGateway.updateCRSU(grantId, crsuObj);
        return updatePromise;
    }

    public updatePIU(grantId, piuObj) {
        let updatePromise;
        if (this.grant.piuVestingType === "Performance Based") {
            updatePromise = this.grantGateway.updatePPIU(grantId, piuObj);
        } else {
            updatePromise = this.grantGateway.updatePIU(grantId, piuObj);
        }
        return updatePromise;
    }

    // performance award update
    public updateCPSUB(grantId, cpsubObj) {
        const updatePromise = this.grantGateway.updateCPSUB(grantId, cpsubObj);
        return updatePromise;
    }

    public updateCPSUM(grantId, cpsumObj) {
        const updatePromise = this.grantGateway.updateCPSUM(grantId, cpsumObj);
        return updatePromise;
    }

    public updatePSSB(grantId, pssbObj) {
        const updatePromise = this.grantGateway.updatePSSB(grantId, pssbObj);
        return updatePromise;
    }

    public updatePSSM(grantId, pssmObj) {
        const updatePromise = this.grantGateway.updatePSSM(grantId, pssmObj);
        return updatePromise;
    }

    public updatePSUB(grantId, psubObj) {
        const updatePromise = this.grantGateway.updatePSUB(grantId, psubObj);
        return updatePromise;
    }

    public updatePSUM(grantId, psumObj) {
        const updatePromise = this.grantGateway.updatePSUM(grantId, psumObj);
        return updatePromise;
    }

    public updatePPIU(grantId, piuObj) {
        const updatePromise = this.grantGateway.updatePIU(grantId, piuObj);
        return updatePromise;
    }

    // options update 
    public updateISO(grantId, isoObj) {
        const updatePromise = this.grantGateway.updateISO(grantId, isoObj);
        return updatePromise;
    }

    public updateNQSO(grantId, nqsoObj) {
        const updatePromise = this.grantGateway.updateNQSO(grantId, nqsoObj);
        return updatePromise;
    }

    public updateSSAR(grantId, ssarObj) {
        const updatePromise = this.grantGateway.updateSSAR(grantId, ssarObj);
        return updatePromise;
    }

    public updateCSAR(grantId, csarObj) {
        const updatePromise = this.grantGateway.updateCSAR(grantId, csarObj);
        return updatePromise;
    }

    // Cancellations
    public cancelOptions(grantId, cancellationDate) {
        const cancelPromise = this.grantGateway.cancelOptions(grantId, cancellationDate);
        return cancelPromise;
    }

    public cancelPerformanceOptions(grantId, cancellationDate) {
        const cancelPerformanceOptions = this.grantGateway.cancelPerformanceOptions(grantId, cancellationDate);
        return cancelPerformanceOptions;
    }

    public cancelRestrictedAwards(grantId, sharesToCancel, cancellationDate) {
        const cancelRestrictedAwards =
            this.grantGateway.cancelRestrictedAwards(grantId, sharesToCancel, cancellationDate);
        return cancelRestrictedAwards;
    }

    public cancelPerformanceAwards(grantId, sharesToCancel, cancellationDate) {
        const cancelPerformanceAwards =
            this.grantGateway.cancelPerformanceAwards(grantId, sharesToCancel, cancellationDate);
        return cancelPerformanceAwards;
    }

    public modifyVestingSchedule(schedule) {
        const modifyPromise = this.grantGateway.modifyVestingSchedule(schedule);
        return modifyPromise;
    }

    public createNewVestingSchedule(schedule) {
        const createNewSchedulePromise = this.grantGateway.createNewVestingSchedule(schedule);
        return createNewSchedulePromise;
    }

    public deleteVestingSchedule(vestingScheduleid, vestingStart) {
        const deletePromise = this.grantGateway.deleteVestingSchedule(vestingScheduleid, vestingStart);
        return deletePromise;
    }

    // activate RS and Options
    public activateAllRS() {
        const activatePromise = this.grantGateway.activateAllRS();
        return activatePromise;
    }

    public activateAllOptions() {
        const activatePromise = this.grantGateway.activateAllOptions();
        return activatePromise;
    }

    public activateRS(grantId) {
        const activatePromise = this.grantGateway.activateRS(grantId);
        return activatePromise;
    }

    public activateRsAwards(grantIds) {
        const activatePromise = this.grantGateway.activateRsAwards(grantIds);
        return activatePromise;
    }

    public activateOption(grantId) {
        const activatePromise = this.grantGateway.activateOption(grantId);
        return activatePromise;
    }

    // view/process event for RS
    public getEventOptionsForRS() {
        const getPromise = this.grantGateway.getEventOptionsForRS();
        return getPromise;
    }

    public getAwardsForRs(eventFilters) {
        const getPromise = this.grantGateway.getAwardsForRS(eventFilters);
        return getPromise;
    }

    public processAwardsForRS(processInterimSelectedAward) {
        const savePromise = this.grantGateway.processAwardsForRS(processInterimSelectedAward);
        return savePromise;
    }

    //vm.deleteEventsForRS(awardTypeCode, fromDate, toDate, grantPackageCodeId, dateType) {
    //    const deletePromise = this.grantGateway.deleteEventsForRS(awardTypeCode, fromDate, toDate, grantPackageCodeId, dateType);
    //    return deletePromise;
    //}

    // view/process event for performance
    public getEventTypesForPerf() {
        const getPromise = this.grantGateway.getEventTypesForPerf();
        return getPromise;
    }

    public getRecordsForPerfEvents(processPerfAwardFilters) {
        const getPromise = this.grantGateway.getRecordsForPerfEvents(processPerfAwardFilters);
        return getPromise;
    }

    public processPerfEvents(processPerformanceAward,
        performanceEventType,
        performanceAwardType,
        performanceFactor, overridecancellationDate) {
        const getPromise = this.grantGateway.processPerfEvents(processPerformanceAward,
            performanceEventType,
            performanceAwardType,
            performanceFactor,
            overridecancellationDate);
        return getPromise;
    }

    // view/process event for PIU
    public getEventTypesForPiu = () => {
        const getPromise = this.grantGateway.getEventTypesForPiu();
        return getPromise;
    }

    public getRecordsForPerfPiuEvents(eventFilters) {
        const getPromise = this.grantGateway.getRecordsForPerfPiuEvents(eventFilters);
        return getPromise;
    }

    public processPerfPiuEvents = (processInterimSelectedAward, performanceEventType, performanceAwardType, performanceFactor) => {
        const savePromise = this.grantGateway.processPerfPiuEvents(processInterimSelectedAward, performanceEventType, performanceAwardType, performanceFactor);
        return savePromise;
    }

    public getRecordsForPiuEvents = (eventFilters) => {
        const getPromise = this.grantGateway.getRecordsForPiuEvents(eventFilters);
        return getPromise;
    }

    public processPiuEvents = (processInterimSelectedAward) => {
        const savePromise = this.grantGateway.processPiuEvents(processInterimSelectedAward);
        return savePromise;
    }


    public getRecordsForPiuRepurchase = (eventFilters) => {
        const getPromise = this.grantGateway.getRecordsForPiuRepurchase(eventFilters);
        return getPromise;
    }

    public processPiuRepurchase = (processInterimSelectedAward) => {
        const savePromise = this.grantGateway.processPiuRepurchase(processInterimSelectedAward);
        return savePromise;
    }


    public deleteTaxableEvents(taxableEventId) {
        const deletePromise = this.grantGateway.deleteTaxableEvents(taxableEventId);
        return deletePromise;
    }

    public deleteExercise(exerciseId) {
        const deletePromise = this.grantGateway.deleteExercise(exerciseId);
        return deletePromise;
    };

    public deletePiuRepurchase = (repurchaseEventId: number): ng.IPromise<any> => {
        return this.grantGateway.deletePiuRepurchase(repurchaseEventId);
    }

    // update grant status 
    public updateGrantActionStatusForRs(awardId, specialInstructionsCode, statusCode) {
        const putPromise =
            this.grantGateway.updateGrantActionStatusForRs(awardId, specialInstructionsCode, statusCode);
        return putPromise;
    }

    public updateGrantActionStatusForOption(grantId, specialInstructionsCode, statusCode) {
        const putPromise =
            this.grantGateway.updateGrantActionStatusForOption(grantId, specialInstructionsCode, statusCode);
        return putPromise;
    }

    public getGrantPackageResponseForOption(grantId) {
        const getPromise = this.grantGateway.getGrantPackageResponseForOption(grantId);
        return getPromise;
    }

    public getGrantPackageResponseForRs(awardId) {
        const getPromise = this.grantGateway.getGrantPackageResponseForRs(awardId);
        return getPromise;
    }

    // delete grant function switcher
    public deleteMethodCaller = grantee => {
        switch (grantee.awardType) {
            case 'ISO':
            case 'NQSO':
            case 'SSAR':
            case 'CSAR':
                return this.deleteOption(grantee.id);
            case 'RSA':
            case 'RSP':
            case 'RSU':
            case 'CRSU':
                return this.deleteRestrictedAward(grantee.id);
            case 'PSS':
            case 'PSSM':
            case 'PSSB':
            case 'PSSH':
            case 'PSU':
            case 'PSUM':
            case 'PSUB':
            case 'PSUH':
            case 'CPSU':
            case 'CPSUM':
            case 'CPSUB':
            case 'CPSUH':
                return this.deletePerformanceAward(grantee.id);
            case 'PNQ':
                return this.deletePerformanceOption(grantee.id);
            case 'PIU':
                return this.deleteProfitInterest(grantee.id, grantee.performanceAwardType);
        }
        return null;
    };

    // update grant function switcher
    public updateMethodCaller(grantId: number, grantObj: admin.grants.IGrant) {
        switch (grantObj.awardType) {
            case 'ISO':
                return this.updateISO(grantId, grantObj);
            case 'NQSO':
                return this.updateNQSO(grantId, grantObj);
            case 'SSAR':
                return this.updateSSAR(grantId, grantObj);
            case 'CSAR':
                return this.updateCSAR(grantId, grantObj);
            case 'RSA':
                return this.updateRSA(grantId, grantObj);
            case 'RSP':
                return this.updateRSP(grantId, grantObj);
            case 'RSU':
                return this.updateRSU(grantId, grantObj);
            case 'CRSU':
                return this.updateCRSU(grantId, grantObj);
            case 'PSSM':
                return this.updatePSSM(grantId, grantObj);
            case 'PSSB':
                return this.updatePSSB(grantId, grantObj);
            case 'PSUM':
                return this.updatePSUM(grantId, grantObj);
            case 'PSUB':
                return this.updatePSUB(grantId, grantObj);
            case 'CPSUM':
                return this.updateCPSUM(grantId, grantObj);
            case 'CPSUB':
                return this.updateCPSUB(grantId, grantObj);
            case 'PNQ':
                return this.updatePNQ(grantId, grantObj);
            case 'PIU':
                return this.updatePIU(grantId, grantObj);
        }
        return null;
    }

    public getGrantPriceForISO(models) {
        const postPromise = this.grantGateway.getGrantPriceForISO(models);
        return postPromise;
    }

    public propToArray(objects) {
        return this.gatewaySvc.propToArray(objects);
    }

    public isOptionGrant(grantType) {
        return ["ISO", "PNQ", "NQSO", "SSAR", "CSAR"].indexOf(grantType) > -1;
    }

    // deu vesting schedule
    public getDEUVestingScheduleDetails(divEquivId) {
        const getPromise = this.grantGateway.getDEUVestingScheduleDetails(divEquivId);
        return getPromise;
    }

    public getDEVestingSegments(divEquivId, asOfDate, deVestingSegments) {
        const getPromise = this.grantGateway.getDEVestingSegments(divEquivId, asOfDate);
        return getPromise;
    }

    //get deu cancellation details for cancellation screen
    public getDeuCancellationDetails(awardId, asOfDate) {
        const getPromise = this.grantGateway.getDeuCancellationDetails(awardId, asOfDate);
        return getPromise;
    }

    public updateDEUVestingScheduleDetails(deVestingScheduleDetails) {
        const putPromise = this.grantGateway.updateDEUVestingScheduleDetails(deVestingScheduleDetails);
        return putPromise;
    }


    public getAvailableSharesToCancelForAwards(awardId, cancellationDate) {
        const promise = this.grantGateway.getAvailableSharesToCancelForAwards(awardId, cancellationDate);
        return promise;
    }


    public updateAwardCancellationDetails(awardId, simpleCancellationDto) {
        const promise = this.grantGateway.updateAwardCancellationDetails(awardId, simpleCancellationDto);
        return promise;
    }


    public cancelAward(awardId, cancellation) {
        const promise = this.grantGateway.cancelAward(awardId, cancellation);
        return promise;
    }


    public updatePerformanceRsCancellationDetails(awardId, simpleCancellationDto) {
        const promise = this.grantGateway.updatePerformanceRsCancellationDetails(awardId, simpleCancellationDto);
        return promise;
    }


    public cancelPerformanceAward(awardId, cancellation) {
        const promise = this.grantGateway.cancelPerformanceAward(awardId, cancellation);
        return promise;
    }


    public updateOptionCancellationDetails(grantId, simpleCancellationDto) {
        const promise = this.grantGateway.updateOptionCancellationDetails(grantId, simpleCancellationDto);
        return promise;
    }

    public cancelOption(grantId, cancellation) {
        const promise = this.grantGateway.cancelOption(grantId, cancellation);
        return promise;
    }


    public cancelPerformanceOption(grantId, cancellation) {
        const promise = this.grantGateway.cancelPerformanceOption(grantId, cancellation);
        return promise;
    }

    // performance cycle segment
    public updateVestingSchedPromise(vestSchedObj, vestingSchedId) {
        const promise = this.grantGateway.updateVestingSchedPromise(vestSchedObj, vestingSchedId);
        return promise;
    }

    public deleteAwardCancellations(awardId, cancellationId) {
        const promise = this.grantGateway.deleteAwardCancellations(awardId, cancellationId);
        return promise;
    }

    public deletePerformanceAwardCancellations(awardId, cancellationId) {
        const promise = this.grantGateway.deletePerformanceAwardCancellations(awardId, cancellationId);
        return promise;
    }

    public deleteOptionCancellations(grantId, cancellationId) {
        const promise = this.grantGateway.deleteOptionCancellations(grantId, cancellationId);
        return promise;
    }

    // build data for the view grant package modal page.
    // It is to make the data independent in the modal so that any unsaved change in the grant detail will bind
    // to the fields in the modal.
    public buildModelsForViewPackageModal() {
        const price = this.grant.marketPriceAtAward;

        return {
            displayName: this.grant.equityHolder.displayName,
            equityHolderCode: this.grant.equityHolder.equityHolderCode,
            awardNumber: this.grant.awardNumber,
            awardType: this.grant.awardType,
            grantDate: this.grant.grantDate,
            grantPrice: price || price === 0 ? price : this.grant.grantPrice,
            sharesGranted: this.grant.sharesGranted,
            grantActionSetup: this.grant.grantActionSetup,
            grantActionStatus: this.grant.grantActionStatus,
            grantActionStatusChangedBy: this.grant.grantActionStatusChangedBy,
            grantActionStatusChangedByName: this.grant.grantActionStatusChangedByName,
            grantActionStatusChangedByDate: this.grant.grantActionStatusChangedByDate,
            specialInstructions: this.grant.specialInstructions,
            shouldUpdatePackageData: false
        }
    }

    // returning a new isodd
    public getEmptyISODD() {

        return {
            exerciseSequenceNumber: null,
            clientDispositionNumber: null,
            exerciseDate: new Date(),
            fairMarketPriceOnExercise: null,
            dispositionDate: null,
            marketPriceOnDispositionDate: null,
            sharesDisposed: null,
            source: null,
            ordinaryIncome: null,
            transactionAmount: null
        }
    }

    /** On grantPriceInput change */
    public changeGrantPriceInput(grant: admin.grants.IGrant) {
        const id = grant.equityHolder.id;
        const price = grant.grantPriceInput?.value;
        const fromCurrency = grant.grantPriceInput?.currency?.toUpperCase();
        const toCurrency = grant.stockExchangeCurrency?.toUpperCase();
        const date = grant.grantDate as Date;

        if (!(fromCurrency && toCurrency && date)) return this.$q.reject();

        // TODO cache the exchange rate so that it is not requested on every keystroke 

        grant.grantPrice = null;
        grant.grantPriceInput.exchangeRate = null;
        return this.getExchangeRate(fromCurrency, toCurrency, date, id)
            .then(rate => {
                grant.grantPrice = price * rate // TODO handle rounding once requirements are defined!
                grant.grantPriceInput.exchangeRate = rate;
            });
    }

    public calculateGrantPrice(grant: admin.grants.IGrant) {
        if (!this.useMulticurrencyLayout) return;
        grant.grantPrice = +(grant.grantPriceInput.value * grant.grantPriceInput.exchangeRate).toPrecision(16);
    }

    public calculateExchangeRate(grant: admin.grants.IGrant) {
        if (!this.useMulticurrencyLayout) return;
        grant.grantPriceInput.exchangeRate = +(grant.grantPrice / grant.grantPriceInput.value).toPrecision(16);
    }

    private _getRateResources: { [key: number | string]: ng.resource.IResourceArray<Primitive<number>> } = {};
    public getExchangeRate(from: string, to: string, date: Date, key = 0): IPromise<number> {
        if (this._getRateResources[key]) {
            this._getRateResources[key].$cancelRequest();
            delete this._getRateResources[key];
        }

        if (from === to) {
            return this.$q.resolve(1);
        }

        const res = this.grantGateway.getCurrencyExchangeRateResourse(from, to, date);
        this._getRateResources[key] = res;
        return res.$promise.then((x: any) => x.value);
    }

    public setREForGrants(grantIds, planId, grantType) {

        let grantRetirementEligibility: admin.grants.IGrantRetirementEligibility = { grantIds: grantIds, planId: planId, isAward: this.getIsAward(grantType), isTaxRe: false };

        const setREForGrantsPromise = this.grantGateway.setREForGrants(grantRetirementEligibility);
        return setREForGrantsPromise;
    }

    public getCalculatedREDate(grantId, planId, grantType, isTaxRe) {

        let grantRetirementEligibility: admin.grants.IGrantRetirementEligibility = { grantIds: [grantId], planId: planId, isAward: this.getIsAward(grantType), isTaxRe: isTaxRe };

        const getREForGrantsPromise = this.grantGateway.getCalculatedGrantREDate(grantRetirementEligibility);
        return getREForGrantsPromise;
    }
    public getGrantNumbersPostTransfer(data) {
        const getGrantNumbersPostTransferPromise = this.grantGateway.getCreatedChildGrantNumbersPostTransfer(data);
        return getGrantNumbersPostTransferPromise;
    }

    public getTransactionIdsForChild(id) {
        const transactionIds = this.grantGateway.getTransactionIdsForChild(id);
        return transactionIds;
    }

    public getNewTransferTransactionId() {
        const getPromise = this.grantGateway.getTransferTransactionId();
        return getPromise;
    }

    //As grantTypes are defined in FE so setting isAward accordingly
    private getIsAward(val) {
        switch (val) {
            case 'ISO':
            case 'NQSO':
            case 'SSAR':
            case 'CSAR':
            case 'PNQ':
                return false;
            case 'RSA':
            case 'RSP':
            case 'RSU':
            case 'CRSU':
            case 'PSS':
            case 'PSU':
            case 'CPSU':
            case 'PIU':
            case 'CPSUB':
            case 'CPSUM':
            case 'PSSB':
            case 'PSSM':
            case 'PSUB':
            case 'PSUM':
                return true;
        }
        return null;
    }

    public getDisplayAwardType() {
        const award = this.grant.awardType;
        if (!this.grant.isHybridModel) {
            return award;
        }

        switch (award) {
            case "PSSB":
                return "PSSH";
            case "PSUB":
                return "PSUH";
            case "CPSUB":
                return "CPSUH";
            default:
                return award;
        }
    }

        public getTerminationActionLabel(): string {
            const term = this.grant.terminationDetails;
            if (!term?.terminationAction) return "";

            const skipSuffixActions = ['Continue Vest'];

            const actionEntry = this.termOptions.terminationActions.find(a => a.id === term.terminationAction);
            const baseLabel = actionEntry ? actionEntry.value : term.terminationAction;

            let graceLabel = "";
            if (!skipSuffixActions.includes(baseLabel) && term.gracePeriod && term.gracePeriodUnit) {
                const unitEntry = this.termOptions.periodicUnits.find(u => u.id.toLowerCase() === term.gracePeriodUnit.toLowerCase());
                const unitLabel = unitEntry ? unitEntry.value : '';
                graceLabel = ` - ${term.gracePeriod} ${unitLabel}`;
            }

            return baseLabel + graceLabel;
        }


}

angular.module('admin.grants').service('grantService', GrantService);
