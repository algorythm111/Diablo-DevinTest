namespace settings.plans {

    (function() {
        angular.module("settings.plans")
            .service("planSvc", svcFn);

        //Injection notation needed for proper minification
        svcFn.$inject = ["planGatewaySvc", "$q", "$localStorage"];

        function svcFn(planGatewaySvc, $q, $localStorage) {
            var me = this;

            // we track which plan ID we are on
            me.planId = 0;

            // data structures of the whole plan
            me.isInitialized = { initialized: false };
            me.securityList = [];
            me.planDetail = {};
            me.planReserveShareParameters = [];
            me.planReserveShares = [];
            me.planGrantNamingRules = [];
            me.planProvisions = [];
            me.planFMVDefinitions = [];
            me.planRoundingRules = [];
            me.planTaxPaymentConfigs = [];
            me.planDEUConfigs = [];
            me.planTerminationConfigs = [];
            me.planExercisePaymentShareElections = [];
            me.planExercisePackageList = [];

            // shared validation context
            me.validationContext = {};
            me.validationContext.activeForm = "Profile"; // which form are we looking at?
            me.validationContext.persistTabErrors = false; // should the tabs stay an ugly red due to errors?
            me.validationContext.profileForm = true;
            me.validationContext.fmvForm = true;
            me.validationContext.roundingForm = true;
            me.validationContext.transactionsForm = true;
            me.validationContext.accountingForm = true;
            me.validationContext.profitInterestForm = true;
            me.validationContext.rightsForm = true;
            me.validationContext.isValid = function() {
                return me.validationContext.profileForm
                    && me.validationContext.fmvForm
                    && me.validationContext.roundingForm
                    && me.validationContext.transactionsForm
                    && me.validationContext.accountingForm
                    && me.validationContext.profitInterestForm
                    && me.validationContext.rightsForm;
            }
            me.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
            me.formatShareNumber = function() {
                return 'formatNumberLocale:' + me.sharePrecision;
            }

            // selected award types derived from source data
            me.selectedAwardTypes = function() {
                var awardTypes = [];
                me.planDetail.linkedAwardTypes.forEach(function(item) {
                    var exists = awardTypes.indexOf(item);
                    if (exists === -1) {
                        awardTypes.push(item);
                    }
                });

                return awardTypes;
            }

            // reference data
            var terminationAwardTypes = ['ISO', 'NQSO', 'CSAR', 'SSAR', 'RSA', 'RSP', 'RSU', 'PSU', 'PSS', 'PNQ', 'CRSU', 'CPSU', 'PIU'];
            var namingRuleAwardTypes = ['ISO', 'NQSO', 'PNQ', 'SSAR', 'CSAR'];

            // api calls
            me.getSecurityList = function() {
                var securityListPromise = planGatewaySvc.getSecurityListPromise();
                return securityListPromise;
            }

            me.getPlanList = function() {
                var planListPromise = planGatewaySvc.getPlanListPromise();
                return planListPromise;
            }

            me.getPlanDetail = function(planId) {
                var planDetailPromise = planGatewaySvc.getPlanDetailPromise(planId);
                return planDetailPromise;
            }

            me.getPlanReserveShareParameters = function(planId) {
                var planReserveShareParametersPromise = planGatewaySvc.getPlanReserveShareParametersPromise(planId);
                return planReserveShareParametersPromise;
            }

            me.getPlanReserveShares = function(planId) {
                var planReserveSharesPromise = planGatewaySvc.getPlanReserveSharesPromise(planId);
                return planReserveSharesPromise;
            }

            me.getPlanGrantNamingRules = function(planId) {
                var planGrantNamingRulesPromise = planGatewaySvc.getPlanGrantNamingRulesPromise(planId);
                return planGrantNamingRulesPromise;
            }

            me.getPlanProvisions = function(planId) {
                var planProvisionsPromise = planGatewaySvc.getPlanProvisionsPromise(planId);
                return planProvisionsPromise;
            }

            me.getPlanFMVDefinitions = function(planId) {
                var planFMVDefinitionsPromise = planGatewaySvc.getPlanFMVDefinitionsPromise(planId);
                return planFMVDefinitionsPromise;
            }

            me.getPlanRoundingRules = function(planId) {
                var planRoundingRulesPromise = planGatewaySvc.getPlanRoundingRulesPromise(planId);
                return planRoundingRulesPromise;
            }

            me.getPlanTaxPaymentConfigs = function(planId) {
                var planTaxPaymentConfigsPromise = planGatewaySvc.getPlanTaxPaymentConfigsPromise(planId);
                return planTaxPaymentConfigsPromise;
            }

            me.getPlanDEUConfigs = function(planId) {
                var planPlanDEUConfigsPromise = planGatewaySvc.getPlanDEUConfigsPromise(planId);
                return planPlanDEUConfigsPromise;
            }

            me.getPlanTerminationConfigs = function(planId) {
                var planTerminationConfigsPromise = planGatewaySvc.getPlanTerminationConfigsPromise(planId);
                return planTerminationConfigsPromise;
            }

            me.getPlanExercisePaymentShareElections = function(planId) {
                var planExercisePaymentShareElectionsPromise = planGatewaySvc.getPlanExercisePaymentShareElectionsPromise(planId);
                return planExercisePaymentShareElectionsPromise;
            }

            me.getPlanExercisePackageList = function() {
                var getPlanExercisePackageListPromise = planGatewaySvc.getPlanExercisePackageList();
                return getPlanExercisePackageListPromise;
            }

            me.updatePlan = function(plan) {
                var updatePromise = planGatewaySvc.updatePlan(plan);
                return updatePromise;
            }

            me.createPlan = function(plan) {
                var createPromise = planGatewaySvc.createPlan(plan);
                return createPromise;
            }

            me.deletePlan = function(planId) {
                var deletePromise = planGatewaySvc.deletePlan(planId);
                return deletePromise;
            }

            // data initialization
            var initializeSecurityList = function() {
                var promise = me.getSecurityList();
                promise.then(function(result) {
                    var sortedResults = _.sortBy(result, 'securityName');
                    me.securityList = sortedResults;
                    if (!me.planDetail.security) {
                        me.planDetail.security = me.securityList[0];
                    }
                });
                return promise;
            }

            var initializePlanDetail = function() {
                var promise = me.getPlanDetail(me.planId);
                promise.then(function(result) {
                    // do not display 0 for the nextnumber values on page load
                    if (result.grantNumberLevel === "Option Type Level") {
                        result.planLevelNextGrantNumber = "";
                    } else {
                        result.grantNamingRules.forEach(function(item) {
                            item.nextNumber = "";
                        });
                    }
                    me.planDetail = result;
                    me.planDetail.effectiveDate = new Date(result.effectiveDate);
                    if (!me.planDetail.releaseTerm) {
                        me.planDetail.releaseTerm = {};
                        me.planDetail.releaseTerm.releaseDate = new Date();
                    } else {

                        me.planDetail.releaseTerm.releaseDate = me.planDetail.releaseTerm.releaseTermType === "Date" ? new Date(result.releaseTerm.releaseDate) : new Date();
                        me.planDetail.releaseTerm.releaseYears = me.planDetail.releaseTerm.releaseTermType === "Years" ? me.planDetail.releaseTerm.releaseYears : 0;
                    }
                });
                return promise;
            }

            var initializePlanReserveShareParameters = function() {
                var promise = me.getPlanReserveShareParameters(me.planId);
                promise.then(function(result) {
                    me.planReserveShareParameters = result.data;
                    if (!me.planReserveShareParameters) {
                        me.planReserveShareParameters = [];
                    }
                    me.planReserveShareParameters.forEach(function(item) {
                        // fix the date formatting from .net
                        item.asOfDate = new Date(item.asOfDate);
                    });
                });
                return promise;
            }

            var initializePlanReserveShares = function() {
                var promise = me.getPlanReserveShares(me.planId);
                promise.then(function(result) {
                    me.planReserveShares = result.data;
                    if (!me.planReserveShares) {
                        me.planReserveShares = [];
                    }
                    me.planReserveShares.forEach(function(item) {
                        // fix the date formatting from .net
                        item.asOfDate = new Date(item.asOfDate);
                    });
                });
                return promise;
            }

            var initializePlanGrantNamingRules = function() {
                var promise = me.getPlanGrantNamingRules(me.planId);
                promise.then(function(result) {
                    me.planGrantNamingRules = result.data;
                    if (!me.planGrantNamingRules) {
                        me.planGrantNamingRules = [];
                    }
                    namingRuleAwardTypes.forEach(function(awardType) {
                        var found = false;
                        for (var i = 0; i < me.planGrantNamingRules.length; i++) {
                            if (me.planGrantNamingRules[i].awardType === awardType) {
                                found = true;
                                break;
                            }
                        }
                        if (!found) {
                            var rule = generateGrantNamingRule(awardType);
                            me.planGrantNamingRules.push(rule);
                        }

                    });
                });
                return promise;
            }

            var initializePlanProvisions = function() {
                var promise = me.getPlanProvisions(me.planId);
                promise.then(function(result) {
                    me.planProvisions = result.data;
                });
                return promise;
            }

            var initializePlanFMVDefinitions = function(): ng.IPromise<void> {
                var promise: ng.IHttpPromise<FairMarketValueDefinitionDTO[]> = me.getPlanFMVDefinitions(me.planId);
                return promise.then(function(result) {

                    // Ensure there are PIU-related FMV configs in this list
                    for (let defaultFmvConfig of getDefaultPiuFmvDefinitions()) {
                        let found = _.filter(result.data, fc =>
                            fc.fairMarketValueType.valueType === defaultFmvConfig.fairMarketValueType.valueType);

                        if (found.length === 0) {
                            result.data.push(defaultFmvConfig);
                        }
                    }

                    me.planFMVDefinitions = result.data;
                });
            }

            var initializePlanRoundingRules = function(): ng.IPromise<void> {
                var promise: ng.IHttpPromise<RoundingRuleDefinitionDTO[]> = me.getPlanRoundingRules(me.planId);
                return promise.then(function(result) {

                    // Ensure a PIU Stock Distribution Rounding Rule exists
                    let found = _.filter(result.data, rule => rule.roundingPurpose === "PIU Stock Distribution");

                    if (found.length === 0) {
                        result.data.push({
                            roundingPurpose: "PIU Stock Distribution",
                            roundingRule: RoundingRule.Standard54,
                            roundingCategory: RoundingCategory.ShareCalculation,
                            roundingResidualTreatment: RoundingResidualTreatment.Ignore,
                            displayName: ""
                        });
                    }

                    me.planRoundingRules = result.data;
                });
            }

            var initializePlanTaxPaymentConfigs = function(): ng.IPromise<void> {
                var promise: ng.IHttpPromise<TaxPaymentConfigurationDTO[]> = me.getPlanTaxPaymentConfigs(me.planId);
                return promise.then(function(result) {

                    // Ensure there are PIU-related tax configs in this list
                    for (let defaultTaxConfig of getDefaultPiuTaxConfigurations()) {
                        let found = _.filter(result.data, tc =>
                            tc.awardType === defaultTaxConfig.awardType &&
                            tc.taxEvent === defaultTaxConfig.taxEvent &&
                            tc.piuVestingType === defaultTaxConfig.piuVestingType);

                        if (found.length === 0) {
                            result.data.push(defaultTaxConfig);
                        }
                    }

                    me.planTaxPaymentConfigs = result.data;
                });
            }

            var initializePlanDEUConfigs = function() {
                var promise = me.getPlanDEUConfigs(me.planId);
                promise.then(function(result) {
                    me.planDEUConfigs = result.data;

                    me.planDEUConfigs.forEach(function(item) {
                        if (item.hasOwnProperty('dividendEquivalentType') && !angular.isUndefined(item['dividendEquivalentType']) && item['dividendEquivalentType'] === 'Cash Payout') {
                            item['dividendEquivalentType'] = 'Cash';
                        }
                    });

                    if (result.data && me.planDetail.linkedAwardTypes) {
                        me.planDetail.linkedAwardTypes.push('DEU');
                    }
                });
                return promise;
            }

            var initializePlanTerminationConfigs = function() {
                var promise = me.getPlanTerminationConfigs(me.planId);
                promise.then(function(result) {
                    me.planTerminationConfigs = result.data;
                    if (!me.planTerminationConfigs) {
                        me.planTerminationConfigs = [];
                    }

                    // strip out bad award types from legacy crap data
                    var goodConfigs = [];
                    me.planTerminationConfigs.forEach(function(termConfig) {
                        var found = false;
                        terminationAwardTypes.forEach(function(awardType) {
                            if (termConfig.awardType === awardType) {
                                found = true;
                            }
                        });
                        if (found) {
                            goodConfigs.push(termConfig);
                        }
                    });
                    me.planTerminationConfigs = goodConfigs;


                    terminationAwardTypes.forEach(function(awardType) {
                        var found = false;
                        for (var i = 0; i < me.planTerminationConfigs.length; i++) {
                            if (me.planTerminationConfigs[i].awardType === awardType) {
                                found = true;
                                break;
                            }
                        }
                        if (!found) {
                            var termConfig = generateTermConfig(awardType);
                            me.planTerminationConfigs.push(termConfig);
                        }

                    });
                });
                return promise;
            }

            var initializePlanExercisePaymentShareElections = function() {
                var promise = me.getPlanExercisePaymentShareElections(me.planId);
                promise.then(function(result) {
                    me.planExercisePaymentShareElections = result.data;
                    // sanitization of bad oracle data
                    me.planExercisePaymentShareElections.forEach(function(mainItem) {
                        if (mainItem.awardType === 'CSAR') {
                            var index = mainItem.allowedShareElectionMethods.indexOf('Sell All');
                            if (index !== -1) {
                                mainItem.allowedShareElectionMethods.splice(index, 1);
                            }
                        }
                    });

                });
                return promise;
            }

            var initializePlanExercisePackages = function() {
                var promise = me.getPlanExercisePackageList();
                promise.then(function(result) {
                    me.planExercisePackageList = result;
                    me.planExercisePackageList.unshift('-- None --');
                });
                return promise;
            }

            // synchronizer that will wait for all async promises to resolve
            var initializeData = function() {
                var deferredValue = $q.defer();

                var promise1 = initializePlanDetail();
                var promise2 = initializePlanReserveShareParameters();
                var promise3 = initializePlanGrantNamingRules();
                var promise4 = initializePlanProvisions();
                var promise5 = initializePlanFMVDefinitions();
                var promise6 = initializePlanRoundingRules();
                var promise7 = initializePlanTaxPaymentConfigs();
                var promise8 = initializePlanDEUConfigs();
                var promise9 = initializePlanTerminationConfigs();
                var promise10 = initializePlanExercisePaymentShareElections();
                var promise11 = initializeSecurityList();
                var promise12 = initializePlanReserveShares();
                var promise13 = initializePlanExercisePackages();

                // everything in here will run after all data loads have finished
                $q.all([promise1, promise2, promise3, promise4, promise5, promise6, promise7, promise8, promise9, promise10, promise11, promise12, promise13]).then(function() {
                    // done!
                    me.isInitialized.initialized = true;
                    deferredValue.resolve();
                });

                return deferredValue.promise;
            }

            function setAwardGroupings() {
                if (me.hasISO || me.hasNSQO || me.hasCSAR || me.hasSSAR) {
                    me.hasStockOptions = true;
                } else {
                    me.hasStockOptions = false;
                }

                if (me.hasPSS || me.hasPSU || me.hasCPSU || me.hasPNQ) {
                    me.hasPerformanceAwards = true;
                } else {
                    me.hasPerformanceAwards = false;
                }

                if (me.hasRSU || me.hasRSA || me.hasCRSU) {
                    me.hasRestrictedAwards = true;
                } else {
                    me.hasRestrictedAwards = false;
                }
            }

            function clearUIFlags() {
                me.hasISO = false;
                me.hasNQSO = false;
                me.hasSSAR = false;
                me.hasCSAR = false;
                me.hasRSU = false;
                me.hasRSA = false;
                me.hasCSRU = false;
                me.hasPSS = false;
                me.hasPSU = false;
                me.hasCPSU = false;
                me.hasPNQ = false;
            }

            function setUIFlag(awardType) {
                if (awardType === "ISO") {
                    me.hasISO = true;
                }

                if (awardType === "NQSO") {
                    me.hasNQSO = true;
                }

                if (awardType === "SSAR") {
                    me.hasSSAR = true;
                }

                if (awardType === "CSAR") {
                    me.hasCSAR = true;
                }

                if (awardType === "RSU") {
                    me.hasRSU = true;
                }

                if (awardType === "RSA") {
                    me.hasRSA = true;
                }

                if (awardType === "CSRU") {
                    me.hasCSRU = true;
                }

                if (awardType === "PSS") {
                    me.hasPSS = true;
                }

                if (awardType === "PSU") {
                    me.hasPSU = true;
                }

                if (awardType === "CPSU") {
                    me.hasCPSU = true;
                }

                if (awardType === "PNQ") {
                    me.hasPNQ = true;
                }
            }

            function generateTermConfig(awardType): AwardTerminationConfigurationDTO {
                var termConfig: AwardTerminationConfigurationDTO = {
                    awardType: awardType,
                    terminationConfigurations: [
                        { terminationAction: "Forfeit", terminationExercisePeriod: "Days", terminationExercisePeriodUnits: 0, terminationType: "For Cause" },
                        { terminationAction: "Forfeit", terminationExercisePeriod: "Days", terminationExercisePeriodUnits: 0, terminationType: "Voluntary" },
                        { terminationAction: "Forfeit", terminationExercisePeriod: "Days", terminationExercisePeriodUnits: 0, terminationType: "Involuntary" },
                        { terminationAction: "Forfeit", terminationExercisePeriod: "Days", terminationExercisePeriodUnits: 0, terminationType: "Death" },
                        { terminationAction: "Forfeit", terminationExercisePeriod: "Days", terminationExercisePeriodUnits: 0, terminationType: "Disability" },
                        { terminationAction: "Forfeit", terminationExercisePeriod: "Days", terminationExercisePeriodUnits: 0, terminationType: "Retirement" }
                    ]
                };
                return termConfig;
            }

            function generateGrantNamingRule(awardType) {
                var rule = {
                    awardType: awardType,
                    nextNumber: null,
                    prefix: "",
                    suffix: ""
                }
                return rule;
            }

            // initialization entry point
            me.initializeData = function(planId) {
                if (me.isInitialized.initialized === true) {
                    return true;
                }

                me.planId = planId;
                me.securityList = [];
                me.planDetail = {};
                me.planReserveShareParameters = [];
                me.planReserveShares = [];
                me.planGrantNamingRules = [];
                me.planProvisions = [];
                me.planFMVDefinitions = [];
                me.planRoundingRules = [];
                me.planTaxPaymentConfigs = [];
                me.planDEUConfigs = [];
                me.planTerminationConfigs = [];
                me.planExercisePaymentShareElections = [];

                if (planId === 0) {
                    me.loadDefaults();
                    return true;
                } else {
                    var promise = initializeData();
                    return promise;
                }

            };

            // load default data for new plans
            me.loadDefaults = function() {
                if (me.isInitialized.initialized === true) {
                    return;
                }
                initializeSecurityList();

                me.planId = -1;
                me.securityList = [];
                me.planDetail = {};
                me.planDetail.linkedAwardTypes = [];
                me.planDetail.companyPlanId = "";
                me.planDetail.pricingModel = "Black Scholes Model";
                me.planDetail.effectiveDate = new Date();
                me.planDetail.preAdoptionExpenseAllocation = "Straight-Line";
                me.planDetail.postAdoptionExpenseAllocationPerformanceAwards = "Straight-Line";
                me.planDetail.postAdoptionExpenseAllocationNonPerformanceAwards = "Straight-Line";
                me.planDetail.grantLifeModel = "Single Life";
                me.planDetail.straightLineExpensingMethod = "Greater Of Pure Or ModifiedSL";
                me.planDetail.grantNumberLevel = "Plan Level";
                me.planDetail.grantNumberPrefixLevel = "Plan Level";
                me.planDetail.grantNumberSuffixLevel = "Plan Level";
                me.planDetail.planLevelNextGrantNumber = null;
                me.planDetail.planLevelGrantPrefix = "";
                me.planDetail.planLevelGrantSuffix = "";
                me.planDetail.computeFairValueForPerformanceAwardsAsOf = "Grant Date";
                me.planDetail.amortizeExpenseAsOf = "Grant Date";
                me.planDetail.grantDateMarketPriceType = "Prior Day Market Price";
                me.planDetail.defaultGrantActionSetup = "None";
                me.planDetail.whenToApplyDefaultRSTaxPaymentMethod = "Time Of Grant";
                me.planDetail.exercisePackage = '';
                me.planDetail.sharePrecision = 0;
                me.planDetail.releaseTerm = {};
                me.planDetail.releaseTerm.releaseTermType = "On Termination";
                me.planDetail.releaseTerm.releaseDate = new Date();
                me.planDetail.taxElectionText = {};
                me.planDetail.taxElectionText.initialTaxElectionText = "Please select methods for payment of taxes on vesting/release dates and for distribution of shares. These elections will apply to this Restricted Award unless and until they are 1) updated by you or 2) your company determines it must change the elections to comply with statutory requirements or plan provisions.";
                me.planDetail.taxElectionText.changeTaxElectionText = "Your current elections for payment of taxes on vesting/release dates and for distribution of shares from this Restricted Award are shown below.";
                me.planDetail.taxElectionText.submitTaxElectionText = "By selecting Submit Elections, I agree that the company may process tax payments for my restricted awards as shown below.";
                me.planDetail.piuVestingType = PiuVestingType.TimeBased;
                me.planDetail.piuDistributionMethod = PiuDistributionMethod.Unspecified;
                me.planDetail.piuWithholdDistributionAtPayout = false;
                me.planDetail.piuReq100PctVesting = false;
                me.planDetail.piuCashDistAccountingType = PiuDistributionAccountingType.BlackScholesModel;
                me.planDetail.piuCashDistAccountingMethod = PiuDistributionAccountingMethod.Variable;
                me.planDetail.piuStockDistAccountingType = PiuDistributionAccountingType.BlackScholesModel;
                me.planDetail.piuStockDistAccountingMethod = PiuDistributionAccountingMethod.Variable;

                me.planProvisions = [
                    { awardType: "NQSO", expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: "ISO", expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: "PNQ", expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: "SSAR", expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: "CSAR", expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false }
                ];


                me.planReserveShareParameters = [];

                me.planGrantNamingRules = [];
                namingRuleAwardTypes.forEach(function(awardType) {
                    var rule = generateGrantNamingRule(awardType);
                    me.planGrantNamingRules.push(rule);
                });

                let planFMVDefinitions: FairMarketValueDefinitionDTO[] = [
                    { fairMarketValueType: { valueType: "Grant Price", fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Payment Shares for Withhold to Cover and Stock Swap", fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "SAR Appreciation", fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Taxable Compensation", fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Grant Date FMV", fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Tax Payment Shares", fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Taxable Compensation", fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "CRSU Gross Cash Value", fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "CPSU Gross Cash Value", fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Executive Compensation Disclosure Transaction Gain Price", fairMarketValueCategory: FmvCategory.Proxy }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior }
                ];

                planFMVDefinitions.push(...getDefaultPiuFmvDefinitions());

                me.planFMVDefinitions = planFMVDefinitions;

                let planRoundingRules: RoundingRuleDefinitionDTO[] = [
                    { roundingPurpose: "Vesting", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Performance - Cancelled Shares", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Performance - Incremental Shares", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Performance Banking Model w/out Carry Forward", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Dividend Equivalent Shares", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "SAR Appreciation Shares", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Taxable Events with Fractional Shares/Units/DEUs", roundingRule: RoundingRule.Standard54, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "PIU Stock Distribution", roundingRule: RoundingRule.Standard54, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Option Grant Price Payment:  Withhold to Cover", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Option/SARs Tax Payment: Withhold to Cover", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Option Grant Price Payment: Stock Swap", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Option Tax Payment:  Stock Swap", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: "" },
                    { roundingPurpose: "Handling of DOWN Exercise Residual Amounts", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Collect, displayName: "Round Down and Collect" },
                    { roundingPurpose: "Handling of UP Exercise Residual Amounts", roundingRule: RoundingRule.Up, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.PayOut, displayName: "Round Up and Pay Out" },
                    { roundingPurpose: "Restricted Awards Tax Payment: Withhold to Cover", roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Collect, displayName: "Round Down and Collect" }
                ];

                me.planRoundingRules = planRoundingRules;

                me.planTerminationConfigs = [];
                terminationAwardTypes.forEach(function(awardType) {
                    var termConfig = generateTermConfig(awardType);
                    me.planTerminationConfigs.push(termConfig);
                });


                me.planDEUConfigs = [
                    { awardType: "RSU", dividendEquivalentType: "N/A", dividendEquivalentVestingMethod: "Entire Schedule" },
                    { awardType: "CRSU", dividendEquivalentType: "N/A", dividendEquivalentVestingMethod: "Entire Schedule" },
                    { awardType: "PSU", dividendEquivalentType: "N/A", dividendEquivalentVestingMethod: "Entire Schedule" },
                    { awardType: "CPSU", dividendEquivalentType: "N/A", dividendEquivalentVestingMethod: "Entire Schedule" }
                ];

                let planTaxPaymentConfigs: TaxPaymentConfigurationDTO[] = [
                    { awardType: "RSA", taxEvent: TaxEventType.RSAPSSRSP83bElection, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "PSS", taxEvent: TaxEventType.RSAPSSRSP83bElection, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "CPSU", taxEvent: TaxEventType.CPSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "CRSU", taxEvent: TaxEventType.CRSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSA", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSP", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "PSS", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "PSU", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSU", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "PSU", taxEvent: TaxEventType.VestingWithDeferral, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSU", taxEvent: TaxEventType.VestingWithDeferral, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "PSU", taxEvent: TaxEventType.DeferredRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSU", taxEvent: TaxEventType.DeferredRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSU", taxEvent: TaxEventType.RSUDSURetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSU", taxEvent: TaxEventType.RSUDSUVestWithDeferralAfterRetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: "RSU", taxEvent: TaxEventType.RSUDSUVestWithReleaseAfterRetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused }
                ];

                planTaxPaymentConfigs.push(...getDefaultPiuTaxConfigurations());

                me.planTaxPaymentConfigs = planTaxPaymentConfigs;

                me.planExercisePaymentShareElections = [
                    { awardType: "ISO", allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: "NQSO", allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: "CSAR", allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: "SSAR", allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: "PNQ", allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] }
                ];

                clearUIFlags();
                setAwardGroupings();
                me.isInitialized.initialized = true;
            }

            function getDefaultPiuTaxConfigurations(): TaxPaymentConfigurationDTO[] {
                return [
                    // PIU Tax default configurations
                    { awardType: "PIU", taxEvent: TaxEventType.CPSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.PerformanceBased },
                    { awardType: "PIU", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.PerformanceBased },
                    { awardType: "PIU", taxEvent: TaxEventType.CRSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.TimeBased },
                    { awardType: "PIU", taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: "", defaultTaxPaymentMethodDuringBlackout: "", participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.TimeBased }
                ];
            }

            function getDefaultPiuFmvDefinitions(): FairMarketValueDefinitionDTO[] {
                return [
                    // PIU FMV default configurations
                    { fairMarketValueType: { valueType: "PIU Grant Date FMV", fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "PIU Tax Payment Shares", fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "PIU Taxable Compensation", fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "PIU Gross Cash Value", fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: "Performance PIU Gross Cash Value", fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior }
                ];
            }

        };
    })();
}
