(function () {
    angular.module('admin.grants').controller('adminGrantsProfileController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$scope", "validationService", "$timeout", "uiAlertsService", "$uibModal", "$localStorage"];
    function ctrlFn(grantService: GrantService, grantValidationService: GrantValidationService, $scope, validationService: ValidationService, $timeout: ng.ITimeoutService, uiAlertsService: uic.UiAlertsService, $uibModal, $localStorage) {
        var me = this;
        me.grantService = grantService;
        me.grantAttributeTitle = "Grant Attribute";

        const storage: UserProfileLocalStorage = $localStorage["userProfileLocal"];

        me.enableEnhancedIsoAdjustment = storage.enableEnhancedIsoAdjustment;

        me.ACCOUNTING_CREATE_DATE_COMPONENT_ID = AccessRestrictionFieldComponents.GrantDetailsAccountingCreateDate;
        me.RETIREMENT_ELIGIBILITY_COMPONENT_ID = AccessRestrictionFieldComponents.GrantDetailsRetirementEligibility;
        me.FORFEITURE_METHOD_COMPONENT_ID = AccessRestrictionFieldComponents.GrantDetailsForfeitureMethod;
        me.AMORTIZATION_EXPENSE_FROM_COMPONENT_ID = AccessRestrictionFieldComponents.GrantDetailsAmortizationExpenseFrom;
        me.ACCOUNTING_METHOD_COMPONENT_ID = AccessRestrictionFieldComponents.GrantDetailsAccountingMethod;

        currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.PROFILE");
        me.YNValues = [{ value: true, label: 'Yes' }, { value: false, label: 'No' }];

        // accordion controls
        me.profileSection = { open: true };
        me.olgaSection = { open: true };
        me.rsDefaultsSection = { open: true };
        me.pricingDetailsSection = { open: true };
        me.planProvisionSection = { open: true };
        me.brokerSettings = { open: true };
        me.grantCodesSection = { open: true };
        me.grantAttributeSection = { open: false };
        me.grantAttributeValueMaxLength = 100;
        me.connectorKeyValuesSection = { open: true };

        me.expenseTypes = ['Grant Date', 'Vesting Start Date'];
        me.terminationExercisePeriodTypes = ['Days', 'Months'];
        me.terminationActionTypes = ['Forfeit', 'Accelerate', 'Continue Vest'];
        me.oldTaxationREDate = null;
        me.oldTaxationRuleUid = null;
        me.oldTaxationRuleName = null;
        if (['PSU', 'PSUM', 'PSUB'].includes(me.grantService.grant.awardType)) {
            me.terminationActionTypes.push('Prorate with Continue Vest');
        }
        me.loadingREDate = false;
        me.loadingTaxationREDate = false;
        me.toggleAllText = "Collapse All";
        me.AutoCompleteResult = [];
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.profileSection.open =
                    me.olgaSection.open =
                    me.rsDefaultsSection.open =
                    me.pricingDetailsSection.open =
                    me.planProvisionSection.open =
                    me.brokerSettings.open =
                    me.grantCodesSection.open =
                    me.grantAttributeSection.open =
                    me.connectorKeyValuesSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.profileSection.open =
                    me.olgaSection.open =
                    me.rsDefaultsSection.open =
                    me.pricingDetailsSection.open =
                    me.planProvisionSection.open =
                    me.brokerSettings.open =
                    me.grantCodesSection.open =
                    me.grantAttributeSection.open =
                    me.connectorKeyValuesSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        // option lists for ng-options
        me.employeeAwardAccountingMethods = ["Fixed", "Variable"];
        me.performanceTypes = ["Market", "Performance"];
        me.awardSuspensionTypes = ["None", "Termination", "Other"];
        me.grantActionSetups = ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required"];
        me.grantActionStatuses = ["None", "Pending", "Acknowledged", "Accepted", "Declined"];
        me.capTableAnalyticsEnabled = $localStorage["userProfileLocal"].capTableAnalyticsEnabled;
        me.isCurrentProfileReadOnly = $localStorage["userProfileLocal"].securityLevel === 1;
        me.grantTransfersEnabled = $localStorage["userProfileLocal"].grantTransfersEnabled;

        me.showVestedUnreleasedField = (): boolean => ['CPSU', 'CPSUB', 'CPSUM', 'CRSU', 'PSS', 'PSSB', 'PSSM', 'PSUB', 'PSUH', 'PSUM', 'RSA', 'RSP', 'RSU']
            .includes(me.grantService.grant.awardType);

        me.isCustomExpensingDateEnabled = function () {
            return $localStorage["userProfileLocal"].enableCustomExpensingDate;
        }

        me.settingPerformanceCycleForMultiplier = function () {
            if (me.grantService.grant.performanceAwardType === 'Multiplier') {
                me.grantService.grant.performanceScheduleId = me.grantService.grant.vestingTemplateId;
            }
        }

        me.forfeitureMethods = {
            'Blank': "",
            'Hyperbolic': "Hyperbolic (Grant level)",
            'HyperbolicByTranche': "Hyperbolic by Tranche",
            'StaticCompounded': "Static compounded (Annualized)",
            'FlatEstimated': "Flat Estimated",
            'Actual': "Actual"
        };

        me.awardProcessingDefaults = {};

        me.isAward = () => {
            return me.grantService.isAward;
        }

        me.defaultSet_1 = {
            taxEvents: [
                "Normal Vesting w/ Release", "Deferred Release",
                "Vest with Release after 83b",
                "RSU/ DSU - Vest w/Release after Retirement Eligibility Date",
                "RSA - Vest w/Release after Retirement Eligibility Date"
            ],
            electionMethods: ["Hold All", "Sell All", "Sell to Cover", "Withhold to Cover"],
            taxPaymentMethods: [],
            shareElections: [],
            setOptions: function (election) {
                var methods = [];
                var shareElections = [];
                if (!election) {
                    this.taxPaymentMethods = methods;
                    this.shareElections = shareElections;
                    return;
                }

                switch (election) {
                    case "Hold All":
                        methods = ["Cash/Check", "From Account", "Payroll Withholding", "Loan"];
                        shareElections = ["Hold All"];
                        break;
                    case "Sell All":
                        methods = ["From Sale Proceeds"];
                        shareElections = ["Sell All"];
                        break;
                    case "Sell to Cover":
                        methods = ["Sell to Cover"];
                        shareElections = ["Hold Remaining"];
                        break;
                    case "Withhold to Cover":
                        methods = ["Withhold to Cover"];
                        shareElections = ["Hold Remaining", "Sell Remaining"];
                        break;
                    default:
                        methods = [];
                        shareElections = [];
                }
                this.taxPaymentMethods = methods;
                this.shareElections = shareElections;
            }
        }

        me.defaultSet_2 = {
            taxEvents: ["Vesting w/ Deferral",
                "RSA, PSS, RSP 83(b) Election",
            ],
            electionMethods: ["Hold All"],  //see if "" will allow to select empty and get it changed from WHTC to blank
            taxPaymentMethods: [],
            shareElections: [],
            setOptions: function (election) {
                var methods = [];
                var shareElections = [];
                if (!election) {
                    this.taxPaymentMethods = methods;
                    this.shareElections = shareElections;
                    return;
                }

                switch (election) {
                    case "Hold All":
                        methods = ["Cash/Check", "From Account", "Payroll Withholding", "Loan"];
                        shareElections = ["Hold All"];
                        break;
                    default:
                        methods = [];
                        shareElections = [];
                }
                this.taxPaymentMethods = methods;
                this.shareElections = shareElections;
            }

        }

        me.defaultSet_3 = {
            taxEvents: ["Cash Payout Time Based", "Cash Payout Performance Based"],
            electionMethods: [],
            taxPaymentMethods: ["Cash/Check", "From Account", "Payroll Withholding", "Loan"],
            shareElections: []
        }

        me.defaultSet_4 = {
            taxEvents: [
                "RSU/ DSU -  Retirement Eligibility Date",
                "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
                "RSA - Retirement Eligibility Date",
                "RSA - Vest w/Deferral after Retirement Eligibility Date"
            ],
            electionMethods: [],
            taxPaymentMethods: [],
            shareElections: [],
            setOptions: function (election) {
                if (
                    me.grantService.enableRetirementEligibilityRule &&
                    (me.grantService.grant.awardType === 'RSU' ||
                        me.grantService.grant.awardType === 'RSA')
                ) {
                    this.electionMethods = ["Hold All", "Withhold to Cover"];
                } else {
                    this.electionMethods = ["Hold All"];
                }
                var methods = [];
                var shareElections = [];
                if (!election) {
                    this.taxPaymentMethods = methods;
                    this.shareElections = shareElections;
                    return;
                }
                switch (election) {
                    case "Hold All":
                        methods = ["Cash/Check", "From Account", "Payroll Withholding", "Loan"];
                        shareElections = ["Hold All"];
                        break;
                    case "Withhold to Cover":
                        if (me.grantService.enableRetirementEligibilityRule) {
                            methods = ["Withhold to Cover"];
                            shareElections = ["Hold Remaining", "Sell Remaining"];
                        }
                        break;
                    default:
                        methods = [];
                        shareElections = [];
                }
                this.taxPaymentMethods = methods;
                this.shareElections = shareElections;
            }
        }

        me.initTaxEventData = function (apDefault) {

            if (me.defaultSet_1.taxEvents.indexOf(apDefault.taxEvent) > -1) {
                me.defaultSet_1.setOptions(apDefault.electionMethod);
                apDefault.awardProcessingDefaults = me.defaultSet_1;
            }

            if (me.defaultSet_2.taxEvents.indexOf(apDefault.taxEvent) > -1) {
                me.defaultSet_2.setOptions(apDefault.electionMethod);
                apDefault.awardProcessingDefaults = me.defaultSet_2;
            }

            if (me.defaultSet_3.taxEvents.indexOf(apDefault.taxEvent) > -1) {
                apDefault.awardProcessingDefaults = me.defaultSet_3;
            }

            if (me.defaultSet_4.taxEvents.indexOf(apDefault.taxEvent) > -1) {
                me.defaultSet_4.setOptions(apDefault.electionMethod);
                apDefault.awardProcessingDefaults = me.defaultSet_4;
            }

            if (apDefault.electionMethod) {
                apDefault.taxPaymentMethod = !apDefault.taxPaymentMethod ? apDefault.awardProcessingDefaults.taxPaymentMethods[0] : apDefault.taxPaymentMethod;
                apDefault.shareElection = !apDefault.shareElection ? apDefault.awardProcessingDefaults.shareElections[0] : apDefault.shareElection;
            }

            return true;

        }

        me.GetAutocompleteValues = function () {
            if (!me.grantAttributeSection.open) {
                me.grantService.isInitialized.initialized = false;

                const autocompletePromise = me.grantService.getGrantAttributesForAutocomplete();
                autocompletePromise.then((gaMapping) => {
                    me.grantService.isInitialized.initialized = true;
                    me.AutoCompleteResult = gaMapping.data;
                });
            }
        }

        me.grantTypeAheadTextDataSource = function (name) {
            const attributeValues = me.AutoCompleteResult?.find(x => x.name === name)?.attributeValues;

            if (attributeValues) {
                return attributeValues.sort((a, b) => {
                    if (a > b) {
                        return 1;
                    } else if (a < b) {
                        return -1;
                    }
                    return 0;
                });
            }

            return [];
        }
        me.grantTypeAheadNumericDataSource = function (name) {
            const attributeValues = me.AutoCompleteResult?.find(x => x.name === name)?.attributeValues;

            if (attributeValues) {
                return attributeValues.sort((a, b) => parseFloat(a) - parseFloat(b));
            }

            return [];
        };

        me.calculateGrantPrice = function () {
            grantService.calculateGrantPrice(grantService.grant);
            setNoExchangeRateValidity(true);
        }

        me.calculateExchangeRate = function () {
            grantService.calculateExchangeRate(grantService.grant);
            setNoExchangeRateValidity(true);

        }

        me.changeGrantDate = function () {
            if (grantService.useMulticurrencyLayout) {
                $timeout(() => me.updateGrantPrice());
            }
        }

        me.changeGrantPriceInputCurrency = function (isoSymbol: string) {
            grantService.grant.grantPriceInput.currency = isoSymbol;
            const grantPriceInputControl = $scope.detailForm.profileForm.grantPriceInput as ng.INgModelController;
            grantPriceInputControl.$setDirty();
            me.updateGrantPrice();
        }

        me.updateGrantPrice = function () {
            grantService.changeGrantPriceInput(grantService.grant)
                .then(() => setNoExchangeRateValidity(true))
                .catch((response: ng.IHttpResponse<never>) => {
                    if (response.status === 400) setNoExchangeRateValidity(false);
                });
        }
        // Controller logic
        me.handleTaxationRetirementEligibleChange = function () {
            if (!me.grantService.grant.taxationRetirementEligible) {
                // Clear Taxation RE date fields and store in variable
                me.oldTaxationREDate = me.grantService.grant.taxationREDate;
                if (me.grantService.grant.taxationRuleUid && me.grantService.grant.taxationRetirementEligibilityRuleName) {
                    me.oldTaxationRuleUid = me.grantService.grant.taxationRuleUid;
                    me.oldTaxationRuleName = me.grantService.grant.taxationRetirementEligibilityRuleName;
                }
                me.grantService.grant.taxationREDate = null;
                me.grantService.grant.taxationRuleUid = null;
                me.grantService.grant.taxationRetirementEligibilityRuleName = null;
            } else if (me.oldTaxationREDate) {
                me.grantService.grant.taxationREDate = me.oldTaxationREDate;
                if (me.oldTaxationRuleUid && me.oldTaxationRuleName) {
                    me.grantService.grant.taxationRuleUid = me.oldTaxationRuleUid;
                    me.grantService.grant.taxationRetirementEligibilityRuleName = me.oldTaxationRuleName;
                }
            }
        };


        function setNoExchangeRateValidity(isValid: boolean) {

            if (!grantService.useMulticurrencyLayout) return;

            const validationErrorKey = "noExchangeRate";
            const optionPlanListControl = $scope.detailForm.profileForm.optionPlanList as ng.INgModelController;
            const grantDateControl = $scope.detailForm.profileForm.grantDate as ng.INgModelController;
            const grantPriceInputControl = $scope.detailForm.profileForm.grantPriceInput as ng.INgModelController;

            optionPlanListControl.$setValidity(validationErrorKey, isValid);
            grantDateControl.$setValidity(validationErrorKey, isValid);
            grantPriceInputControl.$setValidity(validationErrorKey, isValid);
        }

        me.loadDefaultGrantAction = function () {
            if (me.grantService.grant.planId) {
                var planPromise = me.grantService.getPlan(me.grantService.grant.planId);
                planPromise.then(function (result) {
                    var plan = result;
                    if (plan && grantService.isMultiCurrencyEnabled) {
                        grantService.grant.stockExchangeCurrency = plan.security.stockExchangeCurrency;
                        if (grantService.useMulticurrencyLayout) {
                            me.updateGrantPrice();
                        }
                    }
                    if (plan && plan.enablePiu) {
                        me.grantService.enablePiu = plan.enablePiu;
                    } else {
                        me.grantService.enablePiu = null;
                    }
                    if (plan && plan.piuDistributionMethod) {
                        me.grantService.piuPlanDistributionMethod = plan.piuDistributionMethod;
                    } else {
                        me.grantService.piuPlanDistributionMethod = null;
                    }

                    if (plan && plan.security && plan.security.tickerSymbol) {
                        me.grantService.grant.tickerSymbol = plan.security.tickerSymbol;
                    } else {
                        me.grantService.grant.tickerSymbol = null;
                    }

                    if (me.grantService.grant.isHybridModel) {
                        if (me.grantService.grant.performanceCycleSegmentsHybridCopy) {
                            me.grantService.grant.performanceCycleSegmentsHybridCopy.forEach((value) => {
                                value.performanceScheduleId = 0;
                            });
                        }
                        else {
                            me.grantService.grant.performanceCycleSegments.forEach((value) => {
                                value.performanceScheduleId = 0;
                            });
                        }
                    }
                    me.grantService.grant.forfeitureMethod = me.grantService.grant.forfeitureMethod != null ? me.grantService.grant.forfeitureMethod : "";
                });
            }
        }

        $scope.prorateContinueVestAlert = function (value) {
            uiAlertsService.clearAlerts();
            if (value == "Prorate with Continue Vest") {
                // new custom notification pop up
                $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.prorateContinueVestConfirm.html',
                    controller: 'admingrantsprorateContinueVestConfirmController',
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
            }
        }

        me.updateTaxPaymentAndElection = function ($index) {
            var def = me.grantService.grant.awardProcessingDefaults[$index];
            def.shareElection = def.awardProcessingDefaults.shareElections[0];
            def.taxPaymentMethod = def.awardProcessingDefaults.taxPaymentMethods[0];
        }

        // validation
        $scope.$watch('detailForm.profileForm.$valid', function (value) {

            if (angular.isDefined(value)) {
                grantValidationService.validationContext.profileForm = value;

                //Force the field validation
                if (grantValidationService.validationContext.persistTabErrors) {
                    validationService.setFormDirty($scope.detailForm.profileForm);
                }
            }
        });
        $scope.$watch(function () {
            return me.grantService.awardOptions.basePlans;
        },
            function () {
                if (me.grantService.grant && me.grantService.grant.awardType == 'PIU') {
                    me.grantService.awardOptions.plans = me.grantService.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                    me.grantService.enablePiu = 'Y';
                }
                me.filterAwardOptionsByMergingAndAcquisition();
            });

        $scope.$watch(function () {
            return me.grantService.grant.awardType;
        },
            function () {
                if (me.grantService.awardOptions.basePlans) {
                    if (me.grantService.grant.awardType == 'PIU') {
                        me.grantService.awardOptions.plans = me.grantService.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                        me.grantService.enablePiu = 'Y';
                        me.filterAwardOptionsByMergingAndAcquisition();
                    } else {
                        me.filterAwardOptionsByMergingAndAcquisition();
                    }
                }
            });
        $scope.$on('manualValidation', function (event) {
            validationService.setFormDirty($scope.detailForm.profileForm);
        });
        me.filterAwardOptionsByMergingAndAcquisition = function () {
            if (me.grantService.showMergingAndAcquisation && typeof me.grantService.grant.enableMergingAndAcquisation !== 'undefined') {
                if (me.grantService.grant.enableMergingAndAcquisation) {
                    me.grantService.awardOptions.plans = me.grantService.awardOptions.plans.filter(plan =>
                        plan.enableMergingAndAcquisation
                    );
                } else {
                    me.grantService.awardOptions.plans = me.grantService.awardOptions.plans.filter(plan =>
                        !plan.enableMergingAndAcquisation
                    );
                }
            }
        }
        me.htmlToPlaintext = function (text) {
            return text && text !== "null" ? String(text).replace(/<[^>]+>/gm, '') : '';
        }

        me.isTaxationDateApplicable = () => {
            return me.grantService.enableRetirementEligibilityRule && ["ISO", "NQSO", "PNQ", "CSAR", "SSAR", "PIU", "PSUM", "PSUB", "PSSM", "PSSB", "CPSUM", "CPSUB"].indexOf(me.grantService.grant.awardType) < 0;
        }

        me.isRuleRecalculateApplicable = () => {
            return me.grantService.enableRetirementEligibilityRule;
        }

        me.calculateTaxREDate = () => {
            if (me.grantService.enableRetirementEligibilityRule) {
                me.loadingTaxationREDate = true;
                $timeout(function () {
                    $scope.displayErrorMsg = false;
                    me.loadingTaxationREDate = false;
                }, 1000);

                var rePromise = me.grantService.getCalculatedREDate(me.grantService.grantId, me.grantService.grant.planId, me.grantService.grant.awardType, true);
                rePromise.then(function (result) {
                    if (result) {
                        if (result.ruleName) {
                            me.grantService.retirementEligibilityDateHolder = result;
                        }
                    }
                    else {
                        me.grantService.retirementEligibilityDateHolder = null;
                    }

                    if (me.grantService.retirementEligibilityDateHolder) {
                        let datere = parseDate(me.grantService.retirementEligibilityDateHolder.reCalculatedDate);
                        let recaldate = new Date(datere);
                        me.grantService.grant.taxationREDate = angular.copy(recaldate);
                        me.grantService.grant.taxationRuleUid = me.grantService.retirementEligibilityDateHolder.ruleUId;
                        me.grantService.grant.taxationRetirementEligibilityRuleName = me.grantService.retirementEligibilityDateHolder.ruleName;
                        me.grantService.retirementEligibilityDateHolder = null;
                    }
                    else if (me.grantService.grant.equityHolder.taxationREDate) {
                        me.grantService.grant.taxationREDate = new Date(me.grantService.grant.equityHolder.taxationREDate);
                        me.grantService.grant.taxationRuleUid = null;
                        me.grantService.grant.taxationRetirementEligibilityRuleName = null;
                    }
                    else {
                        const alert: IAlert = {} as IAlert;
                        alert.type = 'warning';
                        alert.message = 'Unable to calculate Taxation Retirement Eligibility date.';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    }
                });
            }

        };

        me.calculateREDate = () => {
            if (me.grantService.enableRetirementEligibilityRule) {
                me.loadingREDate = true;
                $timeout(function () {
                    $scope.displayErrorMsg = false;
                    me.loadingREDate = false;
                }, 1000);
                var rePromise = me.grantService.getCalculatedREDate(me.grantService.grantId, me.grantService.grant.planId, me.grantService.grant.awardType, false);
                rePromise.then(function (result) {
                    if (result) {
                        if (result.ruleName) {
                            me.grantService.retirementEligibilityDateHolder = result;
                        }
                    }
                    else {
                        me.grantService.retirementEligibilityDateHolder = null;
                    }
                    if (me.grantService.retirementEligibilityDateHolder) {
                        let datere = parseDate(me.grantService.retirementEligibilityDateHolder.reCalculatedDate);
                        let recaldate = new Date(datere);
                        me.grantService.grant.retirementEligibilityDate = angular.copy(recaldate);
                        me.grantService.grant.ruleUid = me.grantService.retirementEligibilityDateHolder.ruleUId;
                        me.grantService.grant.retirementEligibilityRuleName = me.grantService.retirementEligibilityDateHolder.ruleName;
                        me.grantService.retirementEligibilityDateHolder = null;
                    }
                    else if (me.grantService.grant.equityHolder.retirementEligibilityDate) {
                        me.grantService.grant.retirementEligibilityDate = new Date(me.grantService.grant.equityHolder.retirementEligibilityDate);
                        me.grantService.grant.ruleUid = null;
                        me.grantService.grant.retirementEligibilityRuleName = null;
                    }
                    else {
                        const alert: IAlert = {} as IAlert;
                        alert.type = 'warning';
                        alert.message = 'Unable to calculate Retirement Eligibility date.';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    }
                });
            }
        };

        // Assuming the result is stored in a variable named 'result'
        function parseDate(result) {
            // Extract individual characters from the result object
            var dateString = "";
            for (var key in result) {
                if (result.hasOwnProperty(key) && !isNaN(parseInt(key))) {
                    dateString += result[key];
                }
            }

            // Parse the concatenated string into a Date object
            return new Date(dateString);
        }

        me.changeREDate = function () {
            if (me.grantService.grant.ruleUid && me.grantService.grant.retirementEligibilityRuleName) {
                me.grantService.grant.ruleUid = null;
                me.grantService.grant.retirementEligibilityRuleName = null;
            }
        }

        me.changeTaxREDate = function () {
            if (me.grantService.grant.taxationRuleUid && me.grantService.grant.taxationRetirementEligibilityRuleName) {
                me.grantService.grant.taxationRuleUid = null;
                me.grantService.grant.taxationRetirementEligibilityRuleName = null;
            }
        }

        me.limitTo = (event) => {
            if (event.target.value.length === me.grantAttributeValueMaxLength)
                event.preventDefault();
        };

        me.setDirty = (grantAttribute) => {
            grantAttribute.isDirty = true;
        }

        me.isVestingStartDateDisabled = function () {
            let status = me.grantService.grant.isHybridModel ?
                me.grantService.grant.performanceCycleSegmentsHybridCopy ?
                    me.grantService.grant.performanceCycleSegmentsHybridCopy.some(cycle => cycle.performanceMetricSegments.some(metric => metric.processedDate)) : true :
                (me.grantService.grant.awardType === 'PIU' && (me.grantService.grant.sharesReleased + me.grantService.grant.sharesRepurchased) > 0) || me.grantService.grant.grantHasTerminationWithProration ||
                (['PSUB', 'PSSB', 'CPSUM', 'PSUM', 'CPSUB', 'PSSM'].includes(me.grantService.grant.awardType) && me.grantService.grant.performanceCycleSegments.some(cycle => cycle.performanceMetricSegments.some(metric => metric.processedDate)));
            return status;
        }

        me.isPlanDisabled = function () {
            let status = me.grantService.grant.isHybridModel || me.grantService.grant.grantHasTerminationWithProration ||
                (me.grantService.grant.awardType === 'PIU' && (me.grantService.grant.sharesReleased + me.grantService.grant.sharesRepurchased) > 0) ||
                (['PSUB', 'PSSB', 'CPSUM', 'PSUM', 'CPSUB', 'PSSM'].includes(me.grantService.grant.awardType) && me.grantService.grant.performanceCycleSegments.some(cycle => cycle.performanceMetricSegments.some(metric => metric.processedDate)));
            return status;
        }

        me.isVestingTemplateDisabled = function () {
            let status = me.grantService.grant.isHybridModel || me.grantService.grant.grantHasTerminationWithProration ||
                (me.grantService.grant.awardType === 'PIU' && (me.grantService.grant.sharesReleased + me.grantService.grant.sharesRepurchased) > 0) ||
                (['PSUB', 'PSSB', 'CPSUM', 'PSUM', 'CPSUB', 'PSSM'].includes(me.grantService.grant.awardType) && me.grantService.grant.performanceCycleSegments.some(cycle => cycle.performanceMetricSegments.some(metric => metric.processedDate))) ||
                (me.totalExercise + me.grantService.grant.sharesReleased + me.grantService.grant.sharesRepurchased > 0);
            return status;
        }

        me.changedVestingStartDate = function () {
            $timeout(function () {
                if (me.grantService.grant.isHybridModel && me.grantService.grant.vestingStartDate) {
                    if (me.grantService.grant.vestingTemplateId === 0) {
                        me.modifyCustomHybridCycles();
                    }
                    else {
                        me.modifyHybridCycles();
                    }
                    me.prepareVestingSegments();
                }
            }, 0);
        }

        me.modifyCustomHybridCycles = function () {
            let firstCycle = me.grantService.grant.performanceCycleSegmentsHybridCopy.find(cycle => cycle.cycleNumber === 1);
            let vestStartDate = new Date(me.grantService.grant.vestingStartDate);
            vestStartDate.setDate(vestStartDate.getDate() + 1);
            let isDownVestingStartDate = firstCycle.cycleBeginDate > vestStartDate;
            let leapYearCount = isDownVestingStartDate ?
                me.calculateLeapYears(vestStartDate, firstCycle.cycleBeginDate) :
                me.calculateLeapYears(firstCycle.cycleBeginDate, vestStartDate);
            let diffVestDate = firstCycle.cycleBeginDate.getTime() - vestStartDate.getTime() + (isDownVestingStartDate ? - leapYearCount * 86400000 : leapYearCount * 86400000);
            me.grantService.grant.performanceCycleSegmentsHybridCopy.forEach(segment => {
                segment.cycleBeginDate = me.getPrevVestDate(segment.cycleNumber);
                segment.cycleEndDate = me.getCycleEndDate(segment.cycleBeginDate, segment.unit, segment.time);
                segment.cycleEndDate.setDate(segment.cycleEndDate.getDate() - 1);
                let newDate = new Date(segment.vestDate);
                newDate.setTime(newDate.getTime() - diffVestDate);
                leapYearCount = isDownVestingStartDate ?
                    me.calculateLeapYears(newDate, segment.vestDate) :
                    me.calculateLeapYears(segment.vestDate, newDate);
                isDownVestingStartDate ? segment.vestDate.setTime(newDate.getTime() - leapYearCount * 86400000) :
                    segment.vestDate.setTime(newDate.getTime() + leapYearCount * 86400000);

                segment.vestDate.setHours(0, 0, 0, 0);
                me.checkPerformanceSchedule(segment);
            });
        }

        me.checkPerformanceSchedule = function (segment) {
            if (!((segment.cycleEndDate.getTime() - segment.vestDate.getTime()) <= 0)) {
                segment.performanceMetricSegments = [];
                segment.performanceScheduleId = 0;
            }
        }

        me.modifyHybridCycles = function () {
            let vestingTemplate = me.grantService.awardOptions.vestingTemplates.find(x => x.id === me.grantService.grant.vestingTemplateId);
            if (vestingTemplate) {
                let vestingSegments = vestingTemplate.vestingTemplateSegments;
                let vestStartDate = new Date(me.grantService.grant.vestingStartDate);
                let segmentNumber = 0;

                vestingSegments.forEach((value) => {
                    let months = 0;

                    switch (value.periodicUnitType) {
                        case 'years': {
                            months = 12;
                            break;
                        }
                        case 'quarters': {
                            months = 3;
                            break;
                        }
                        case 'months': {
                            months = 1;
                            break;
                        }
                    }
                    let segments = value.vestFrequency === 'Once at End' ? 1 : value.periodicUnits;
                    let newDate = new Date(vestStartDate);

                    for (var i = 1; i <= segments; i++) {
                        segmentNumber = segmentNumber + 1;
                        let cycleSegment = me.grantService.grant.performanceCycleSegmentsHybridCopy.find(x => x.cycleNumber === segmentNumber);
                        cycleSegment.cycleBeginDate = new Date(newDate);
                        cycleSegment.cycleEndDate = me.getCycleEndDate(cycleSegment.cycleBeginDate, cycleSegment.unit, cycleSegment.time);

                        newDate = new Date(vestStartDate);

                        if (value.vestFrequency === 'Once at End') {
                            if (value.periodicUnitType === 'days') {
                                cycleSegment.vestDate = new Date(newDate.setDate(newDate.getDate() + value.periodicUnits));
                            }
                            else {
                                newDate.setMonth(newDate.getMonth() + value.periodicUnits * months)
                                if (newDate.getDate() !== vestStartDate.getDate()) {
                                    newDate.setDate(0);
                                }
                                cycleSegment.vestDate = new Date(newDate);
                            }

                        }
                        else {
                            if (value.periodicUnitType === 'days') {
                                cycleSegment.vestDate = new Date(newDate.setDate(newDate.getDate() + i));
                            }
                            else {
                                newDate.setMonth(newDate.getMonth() + i * months)
                                if (newDate.getDate() !== vestStartDate.getDate()) {
                                    newDate.setDate(0);
                                }
                                cycleSegment.vestDate = new Date(newDate);
                            }
                        }
                    }
                });
            }

        }

        me.calculateLeapYears = function (startDate, endDate) {
            let yearStart = startDate.getFullYear();
            let yearEnd = endDate.getFullYear();
            let leapCount = 0;
            for (let i = yearStart + 1; i <= yearEnd; i++) {
                if (me.isLeap(i))
                    leapCount++;
            }
            return leapCount;

        }

        me.getPrevVestDate = function (cycleNumber) {
            let prevVestDate = new Date(me.grantService.grant.vestingStartDate);
            let prevCycle = me.grantService.grant.performanceCycleSegmentsHybridCopy.find(x => x.cycleNumber === cycleNumber - 1);
            if (prevCycle) prevVestDate = new Date(prevCycle.vestDate);
            prevVestDate.setDate(prevVestDate.getDate() + 1);
            return prevVestDate
        }

        me.getCycleEndDate = function (cycleBeginDate: Date, unit: string, time: number) {
            var cycleEndDate = new Date(cycleBeginDate);
            switch (unit.toUpperCase()) {
                case 'DAY(S)':
                    cycleEndDate = new Date(cycleEndDate.setDate(cycleEndDate.getDate() + time));
                    break;
                case 'MONTH(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time));
                    break;
                case 'QUARTER(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time * 3));
                    break;
                case 'YEAR(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time * 12));
                    break;
            }

            if (cycleBeginDate.getDate() !== cycleEndDate.getDate() && unit.toUpperCase() !== 'DAY(S)') {
                cycleEndDate.setDate(0);
            }
            return cycleEndDate;
        }

        me.prepareVestingSegments = function () {
            me.vestSchedule = me.grantService.grant.vestingSchedules[me.grantService.grant.vestingSchedules.length - 1];
            me.vestSchedule.vestingSegments = [];
            me.grantService.grant.performanceCycleSegmentsHybridCopy.forEach((value) => {
                var segment = {
                    cancelledShares: 0,
                    processed: false,
                    segmentNumber: value.cycleNumber,
                    shares: value.cycleTargetShares,
                    vestDate: new Date(value.vestDate),
                    vestFrequency: "Once at End",
                }
                me.vestSchedule.vestingSegments.push(segment);
            });
            me.grantService.grant.vestingSchedules[me.grantService.grant.vestingSchedules.length - 1] = me.vestSchedule;
        }

        me.isLeap = function (year) {
            return new Date(year, 1, 29).getDate() === 29;
        }

    }
})();