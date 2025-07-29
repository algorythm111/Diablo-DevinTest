(function () {

    angular.module("settings.esppplans").service("esppPlansService", svcFn);

    svcFn.$inject = ["esppPlansGateway", "$q", "$localStorage"];
    
    const routeMapping = [
        { url: 'Profile', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.PROFILE'},
        { url: 'Accounting', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.ACCOUNTING'},
        { url: 'FMV', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.FMV'},
        { url: 'ElectionSettings', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.ELECTIONSETTINGS'},
        { url: 'ReserveShares', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.RESERVESHARES'}
    ];

    function svcFn(esppPlansGateway, $q, $localStorage) {

        var me = this;
        // we track which plan ID we are on
        me.planId = 0;
        // data structures of the whole plan
        me.isInitialized = { initialized: false };
        me.esppSecurityList = [];
        me.esppPlanDetail = {};
        me.planReserveShares = [];
        me.planFMVDefinitions = [];
        // shared validation context
        me.validationContext = {};
        me.validationContext.activeForm = "Profile"; // which form are we looking at?
        me.validationContext.persistTabErrors = false;
        me.validationContext.profileForm = true;
        me.validationContext.fmvForm = true;
        me.validationContext.reserveSharesForm = true;
        me.validationContext.electionSettingsForm = true;
        me.validationContext.accountingForm = true;        
        me.accessibleMenus = $localStorage["userProfileLocal"]["accessibleMenus"];
        me.accessRestrictionConfigurations = $localStorage.userProfileLocal.accessRestrictionConfigurations;
        me.isTaxGroupEnabled = $localStorage.userProfileLocal.enabledTaxGroup;

        me.isMultiCurrencyEnabled = (): boolean => {
            return $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
        };

        me.validationContext.isValid = function () {
            return me.validationContext.profileForm && me.validationContext.fmvForm && me.validationContext.reserveSharesForm && me.validationContext.electionSettingsForm && me.validationContext.accountingForm;
        }

        // api calls
        me.getEsppSecurityList = function () {
            var esppSecurityListPromise = esppPlansGateway.getEsppSecurityListPromise();
            return esppSecurityListPromise;
        }

        me.getesppPlanList = function () {
            var esppPlanListPromise = esppPlansGateway.getEsppPlanListPromise();
            return esppPlanListPromise;
        }

        me.getEsppPlanDetail = function (planId) {
            var esppplanDetailPromise = esppPlansGateway.getEsppPlanDetailPromise(planId);
            return esppplanDetailPromise;
        }

        me.getPlanReserveShares = function (planId) {
            var planReserveSharesPromise = esppPlansGateway.getPlanReserveSharesPromise(planId);
            return planReserveSharesPromise;
        }

        me.getPlanFMVDefinitions = function (planId) {
            var planFmvDefinitionsPromise = esppPlansGateway.getPlanFMVDefinitionsPromise(planId);
            return planFmvDefinitionsPromise;
        }

        me.createEsppPlan = function (plan) {
            var createPromise = esppPlansGateway.createPlan(plan);
            return createPromise;
        }

        me.updateEsppPlan = function (plan, planId) {
            var updatePromise = esppPlansGateway.updatePlan(plan, planId);
            return updatePromise;
        }

        me.deletePlan = function (planId) {
            var deletePromise = esppPlansGateway.deletePlan(planId);
            return deletePromise;
        }

        // data initialization
        var initializeSecurityList = function () {
            var promise = me.getEsppSecurityList();
            promise.then(function (result) {
                var sortedResults = _.sortBy(result, 'securityName');
                me.esppSecurityList = sortedResults;
                if (!me.esppPlanDetail.security) {
                    me.esppPlanDetail.security = me.esppSecurityList[0];
                }
            });
            return promise;
        }

        var initializeEsppPlanDetail = function () {
            var promise = me.getEsppPlanDetail(me.planId);
            promise.then(function (result) {
                me.esppPlanDetail = result;
                if (me.isMultiCurrencyEnabled()) {
                    me.esppPlanDetail.planCurrency = result.planCurrency ?? $localStorage.userProfileLocal.companyCurrencySettings?.companyCurrency;
                }
                me.esppPlanDetail.effectiveDate = new Date(result.effectiveDate);
                me.esppPlanDetail.expirationDate = new Date(result.expirationDate);               
                me.esppPlanDetail.amountContribMin = result.amountContribMin;
                me.esppPlanDetail.amountContribMax =  result.amountContribMax;
                me.esppPlanDetail.percentContribMin = result.percentContribMin;
                me.esppPlanDetail.percentContribMax = result.percentContribMax;
                me.esppPlanDetail.lockoutPriortoPP = result.lockoutPriortoPP;
                me.esppPlanDetail.allowLockoutWithdrawal = result.allowLockoutWithdrawal;
                me.esppPlanDetail.incSuspendAsDecrease = result.incSuspendAsDecrease;
                me.esppPlanDetail.showIncAndDec = result.showIncAndDec;
                if (result.offeringShareLimit === 0) { me.esppPlanDetail.offeringShareLimit = null; }
                if (result.purchasesShareLimit === 0) { me.esppPlanDetail.purchasesShareLimit = null; }
                if (result.totalCashContributionLimit === 0) { me.esppPlanDetail.totalCashContributionLimit = null; }
                if (result.singleContributionLimit === 0) { me.esppPlanDetail.singleContributionLimit = null; }
                if (result.companyLimitPerPurchase === 0) { me.esppPlanDetail.companyLimitPerPurchase = null; }
                if (result.annualCashContributionLimit === 0) { result.annualCashContributionLimit = null; }
                if (result.annualSharesLimit === 0) { result.annualSharesLimit = null; }
                if (result.lockoutPriortoPP > 0) {
                    me.esppPlanDetail.enableLockout = true;
                }
                else { me.esppPlanDetail.enableLockout = false; }
            });
            return promise;
        }

        var initializePlanReserveShares = function () {
            var promise = me.getPlanReserveShares(me.planId);
            promise.then(function (result) {
                me.planReserveShares = result.data;
                // maybe remove this check?
                if (!me.planReserveShares && me.planReserveShares.length === 0) {
                    me.planReserveShares = [];
                }
                me.planReserveShares.forEach(function (item) {
                    // fix the date formatting from .net
                    item.reserveDate = new Date(item.reserveDate);
                });
            });
            return promise;
        }

        var initializePlanFmvDefinitions = function () {
            var promise = me.getPlanFMVDefinitions(me.planId);
            promise.then(function (result) {
                me.planFMVDefinitions = result.data;
            });
            return promise;
        }

        // synchronizer that will wait for all async promises to resolve
        var initializeData = function () {
            var deferredValue = $q.defer();

            var promise1 = initializeEsppPlanDetail();
            var promise2 = initializeSecurityList();
            var promise3 = initializePlanReserveShares();
            var promise4 = initializePlanFmvDefinitions();

            // everything in here will run after all data loads have finished
            $q.all([promise1, promise2, promise3, promise4]).then(function () {
                // done!
                me.isInitialized.initialized = true;
                deferredValue.resolve();
            });

            return deferredValue.promise;
        }

        me.getAuthorizedTab = function() {
            for (let x of routeMapping) {
                console.log(x.route);
                if (me.accessibleMenus.indexOf(x.route) > -1) {
                    return x.url;
                }
            }

            return '';
        }

        // initialization entry point
        me.initializeData = function (planId) {
            if (me.isInitialized.initialized === true) {
                return true;
            }

            me.planId = planId;
            me.securityList = [];
            me.planDetail = {};
            me.planReserveShares = [];
            me.planFMVDefinitions = [];

            if (planId === 0) {
                me.loadDefaults();
                return true;
            } else {
                var promise = initializeData();
                window.location.href = '/em/Settings/EsppPlans/Detail/' + planId + '#/' + me.getAuthorizedTab();;
                return promise;
            }
        };


        // load default data for new plans
        me.loadDefaults = function () {
            if (me.isInitialized.initialized === true) {
                return;
            }
            initializeSecurityList();

            me.planId = -1;
            me.securityList = [];
            me.esppPlanDetail = {};           
            me.esppPlanDetail.blackScholesCalcType = "Type A";
            me.esppPlanDetail.accountingChoice = "Graded Amortization";
            me.esppPlanDetail.esppPurchasePriceBasis = "Lookback (lower Grant or Purchase Date FMV)";
            me.esppPlanDetail.esppPlanGrantDateDefiniton = "Beginning of Offering Period";
            me.esppPlanDetail.fractionRefund = "Refund";
            me.esppPlanDetail.overlimitRefund = "Refund";
            me.esppPlanDetail.terminationContribType = "Refund";
            me.esppPlanDetail.midcycleIncreases = "No Increases Allowed";
            me.esppPlanDetail.midcycleDecreases = "No Decreases Allowed";
            me.esppPlanDetail.showIncAndDec = "Y";
            me.esppPlanDetail.midcycleChanges = "No Changes Allowed";
            me.esppPlanDetail.participantWdContribSuspendOption = "Withdraw";
            me.esppPlanDetail.enrollmentsRollForward = "N";
            me.esppPlanDetail.allow25KforNotApprovedPlan = "N";
            me.esppPlanDetail.ExportOpenEnrollmentElections = false;
            me.esppPlanDetail.useShareWithholding = "N";
            if (me.isMultiCurrencyEnabled()) {
                me.esppPlanDetail.planCurrency = $localStorage.userProfileLocal.companyCurrencySettings?.companyCurrency;
            }

            me.planFMVDefinitions = [
               { fmvType: "Grant Date FMV", fmvBasis: "Close", fmvDayRule: "Transaction Day", fmvClosedMarketRule: "First Business Day Prior" },
               { fmvType: "Purchase Date FMV", fmvBasis: "Close", fmvDayRule: "Transaction Day", fmvClosedMarketRule: "First Business Day Prior" },
               { fmvType: "Begin of Offering Period FMV", fmvBasis: "Close", fmvDayRule: "Transaction Day", fmvClosedMarketRule: "First Business Day Prior" }
            ];
            me.esppPlanDetail.offeringPeriodUnits = "D";
            me.esppPlanDetail.rollForwardOn = "P";
            me.esppPlanDetail.applyMidcycleChangeTo = "O";
            me.isInitialized.initialized = true;
        }

    }
})();