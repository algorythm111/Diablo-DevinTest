(function () {
    angular.module("admin.esppOfferingPeriods").controller("adminEsppOfferingPeriodsProfileController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$scope", "validationService", "uiAlertsService", "$timeout", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, $scope, validationService, uiAlertsService, $timeout, $localStorage) {
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.profileSection = { open: true };
        vm.purchaseContributionSection = { open: true };
        vm.limitSection = { open: true };
        vm.postPurchaseSaleRestrictionsSection = { open: true };
        vm.postPurchaseSaleRestrictionsSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.loadingFMVatGrant = false;
        vm.esppSaleRestrictionDaysCollection = Array.from({ length: 32 }, function (e, i) { return i });
        vm.esppSaleRestrictionMonthsCollection = Array.from({ length: 13 }, function (e, i) { return i });
        vm.esppSaleRestrictionYearsCollection = Array.from({ length: 11 }, function (e, i) { return i });

        vm.rollForwardEnrollmentOptions = [
            { label: "Roll Forward", value: "Y" },
            { label: "Do not roll forward", value: "N" },
            { label: "Open", value: "O" }
        ];

        var userProfile = $localStorage["userProfileLocal"] || {};
        var esppTradeRestrictionsEnabled = userProfile["esppTradeRestrictionsEnabled"];
        vm.esppTradeRestrictionsEnabled = esppTradeRestrictionsEnabled;

        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.profileSection.open = vm.purchaseContributionSection.open = vm.limitSection.open = vm.postPurchaseSaleRestrictionsSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.profileSection.open = vm.purchaseContributionSection.open = vm.limitSection.open = vm.postPurchaseSaleRestrictionsSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.loadedFMVatGrant = function () {
            uiAlertsService.clearAlerts();
            //check if OP begin date is empty
            var plan = vm.offeringPeriodsSvc.offeringPeriod.plan;

            var planField = $scope.$parent.detailForm.profileForm.optionPlanList;
            var beginDateField = $scope.$parent.detailForm.profileForm.beginDate;
            if (planField.$valid && beginDateField.$valid) {
                if (beginDateField.$modelValue > Date.now()) {
                    vm.loadingFMVatGrant = true;
                    const alert: IAlert = {} as IAlert;
                    alert.type = "warning";
                    alert.message = "Offering Begin Date is in the Future, can't get FMV now.  Return after '" +
                        beginDateField.$viewValue +
                        "' to update the FMV.  It will be set to 0 for now.";
                    uiAlertsService.addNewAlert(alert);
                    vm.offeringPeriodsSvc.offeringPeriod.fairMarketValueAtGrant = 0;
                    vm.loadingFMVatGrant = false;
                } else {
                    vm.loadingFMVatGrant = true;
                    if (userProfile.setFMVWithDBJob) {
                        var marketPricePromise = vm.offeringPeriodsSvc
                            .getMarketPriceAsForNonESPP(beginDateField.$viewValue, plan.planId, 'RS', 'BEGINOFPERIODS');
                        marketPricePromise.then(function (result) {
                            if (result.value === 0) {
                                uiAlertsService.addWarning(`The price on '${beginDateField.$viewValue}' is not available. The FMV will be set to $0 until a valid FMV is loaded.`);
                            }
                            vm.offeringPeriodsSvc.offeringPeriod.fairMarketValueAtGrant = result.value;
                        });
                    }
                    else{
                        var marketPricePromise = vm.offeringPeriodsSvc
                            .getMarketPrice(beginDateField.$viewValue, plan.planId, 'BEGINOFPERIODS');
                        marketPricePromise.then(function (result) {
                            vm.offeringPeriodsSvc.offeringPeriod.fairMarketValueAtGrant = result.value;
                        });
                    }
                    marketPricePromise.finally(function () {
                        vm.loadingFMVatGrant = false;
                    });
                }
            } else {
                validationService.setFieldDirty(planField);
                validationService.setFieldDirty(beginDateField);
            }
        };


        vm.setPlan = function () {
            uiAlertsService.clearAlerts();
            // set the plan               
            var plan = null;
            var plans = vm.offeringPeriodsSvc.options.plans;
            for (let i = 0; i < plans.length; i++) {
                if (vm.offeringPeriodsSvc.offeringPeriod.plan.planId == plans[i].id) {
                    plan = plans[i];
                    break;
                }
            }

            //set default values in the fields
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.showIncAndDec = "Y";
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleIncreases = "No Increases Allowed";
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleDecreases = "No Decreases Allowed";
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleChanges = "No Changes Allowed";

            if (plan != null) {
                //inherit plan level settings
                vm.offeringPeriodsSvc.offeringPeriod.plan = plan;
                vm.offeringPeriodsSvc.planSecurityCurrency = plan.security.stockExchangeCurrency;
                vm.setPlanSettings(vm.offeringPeriodsSvc.offeringPeriod.plan);
                vm.changeEndDate();
            }
            else {
                vm.offeringPeriodsSvc.offeringPeriod.useCertentForEligibility = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.terminationContributionTreatment = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.discountRate = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasePeriodDuration = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.offeringShareLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseShareLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseTotalCashLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.singleCashContributionLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit = null;
                vm.offeringPeriodsSvc.offeringPeriod.enrollmentsRollForward = null;

            }
        }


        vm.setPlanSettings = function (plan) {
            vm.offeringPeriodsSvc.offeringPeriod.useCertentForEligibility = plan.useCertentforEligibility;
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.terminationContributionTreatment = plan.terminationContribType;
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.discountRate = plan.discountRate;
            vm.offeringPeriodsSvc.offeringPeriod.purchasePeriodDuration = plan.purchaseDurationMonths;
            vm.offeringPeriodsSvc.offeringPeriod.offeringPeriodUnits = plan.offeringPeriodUnits;
            vm.offeringPeriodsSvc.offeringPeriod.offeringPeriodDuration = plan.offeringPeriodDurationMonths;
            vm.offeringPeriodsSvc.offeringPeriod.rollForwardOn = plan.rollForwardOn;
            if (plan.offeringShareLimit == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.offeringShareLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.offeringShareLimit = plan.offeringShareLimit; }
            if (plan.purchasesShareLimit == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseShareLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseShareLimit = plan.purchasesShareLimit; }
            if (plan.totalCashContributionLimit == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseTotalCashLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseTotalCashLimit = plan.totalCashContributionLimit; }
            if (plan.singleContributionLimit == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.singleCashContributionLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.singleCashContributionLimit = plan.singleContributionLimit; }
            if (plan.companyLimitPerPurchase == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit = plan.companyLimitPerPurchase; }
            if (plan.companyLimitPerPurchase == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit = plan.companyLimitPerPurchase; }
            if (plan.annualSharesLimit == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit = plan.annualSharesLimit; }
            if (plan.annualCashContributionLimit == 0) { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit = null; }
            else { vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit = plan.annualCashContributionLimit; }
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.calendarFiscalYear = plan.calendarFiscalYear;
            vm.offeringPeriodsSvc.offeringPeriod.rollForwardEnrollments = plan.enrollmentsRollForward;

            //get election settings - payroll deductions section from plan
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowPercentBasedContributions = plan.allowPercentContrib;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowAmountBasedContributions = plan.allowAmountContrib;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumPercentBasedContribution = plan.percentContribMin;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumPercentBasedContribution = plan.percentContribMax;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumAmountBasedContribution = plan.amountContribMin;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumAmountBasedContribution = plan.amountContribMax;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.payrollDeductionsPortalInstuctions = plan.payrollDeductionsText;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.showIncAndDec = plan.showIncAndDec;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.applyMidcycleChangeTo = plan.applyMidcycleChangeTo;


            //get election settings - mid cycle elections section from plan
            if (plan.lockoutPriortoPP > 0) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.enablePeriodLockout = true;
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.purchasePeriodLockoutDays = plan.lockoutPriortoPP;
            }

            if (plan.showIncAndDec === 'Y') {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleIncreases = plan.midcycleIncreases;
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleDecreases = plan.midcycleDecreases;
                if (plan.midcycleIncreases === 'Limit Increases To') {
                    vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalIncreasesAllowed =
                        plan.midcycleIncAllowedTimes;
                }

                if (plan.midcycleDecreases === 'Limit Decreases To') {
                    vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalDecreasesAllowed =
                        plan.midcycleDecAlllowedTimes;
                }
            } else {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleChanges = plan.midcycleChanges;
                if (plan.midcycleChanges === 'Limit Changes To') {
                    vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalChangesAllowed =
                        plan.midcycleChangeAllowedTimes;
                }
            }
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowWithdrawals = plan.allowWithdrawals;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.allowLockoutWithdrawal = plan.allowLockoutWithdrawal;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.incSuspendAsDecrease = plan.incSuspendAsDecrease;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.lockoutPortalInstructions = plan.lockoutPeriodText;

            //get election settings - participant withdraw suspend section from plan
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.participantWdContribSuspendOption = plan.participantWdContribSuspendOption;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.withdrawalPortalInstructions = plan.participantWdText;
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.suspensionPortalInstruction = plan.participantSuspedText;
            if (plan.participantWdContribSuspendOption === "withdrawBeforeXDays") {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.withdrawBeforeXDays = plan.withdrawBeforeXDays;
            }
            vm.offeringPeriodsSvc.offeringPeriod.rollForwardEnrollments = plan.enrollmentsRollForward;
        }


        vm.changeEndDate = function () {
            $timeout(function () {
                var beginDate = vm.offeringPeriodsSvc.offeringPeriod.beginDate;
                if (beginDate != null && vm.offeringPeriodsSvc.offeringPeriod.plan.offeringPeriodDurationMonths != null && vm.offeringPeriodsSvc.offeringPeriod.plan.offeringPeriodDurationMonths !== 0) {
                    var date1 = new Date(beginDate);
                    var date2: number;
                    if (vm.offeringPeriodsSvc.offeringPeriod.plan.offeringPeriodUnits === "M") {
                        date2 = date1.setMonth(date1.getMonth() +
                            vm.offeringPeriodsSvc.offeringPeriod.plan.offeringPeriodDurationMonths) -
                            24 * 60 * 60 * 1000;
                    }
                    else if (vm.offeringPeriodsSvc.offeringPeriod.plan.offeringPeriodUnits === "D") {
                        date2 = date1.setDate(date1.getDate() +
                            (vm.offeringPeriodsSvc.offeringPeriod.plan.offeringPeriodDurationMonths - 1));

                    }

                    vm.offeringPeriodsSvc.offeringPeriod.endDate = new Date(date2);
                }
                vm.loadedFMVatGrant();
            }, 0);

        }


        //Round to Nearest Whole Number (if decimal).
        vm.roundToNearestWholeNumber = function () {
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit =
                Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.aggregateShareLimit);
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.singleCashContributionLimit = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.singleCashContributionLimit);
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseTotalCashLimit = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseTotalCashLimit);

            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseShareLimit = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.purchaseShareLimit);

            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.offeringShareLimit = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.offeringShareLimit);
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit);
            vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit);
            vm.offeringPeriodsSvc.offeringPeriod.purchasePeriodDuration = Math.round(vm.offeringPeriodsSvc.offeringPeriod.purchasePeriodDuration);
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.withdrawBeforeXDays = Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.withdrawBeforeXDays);

            if ((isNaN(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit) || vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualCashContributionLimit == 0)
                && (isNaN(vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit) || vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.annualSharesLimit == 0)) {
                vm.offeringPeriodsSvc.offeringPeriod.purchasesAndContributions.calendarFiscalYear = null;
            }
        }

        // validation
        $scope.$watch("detailForm.profileForm.$valid", function (value) {
            if (angular.isDefined(value)) {
                vm.offeringPeriodsSvc.validationContext.profileForm = value;
                vm.offeringPeriodsSvc.validationContext.isProfileFormVisited = true;


                //Force the field validation
                if (vm.offeringPeriodsSvc.validationContext.persistTabErrors) {
                    validationService.setFormDirty($scope.detailForm.profileForm);
                }
            }
        });

        $scope.$watch("detailForm.profileForm.$dirty",
            function (value) {
                if (angular.isDefined(value)) {
                    vm.offeringPeriodsSvc.validationContext.isProfileFormDirty = value;
                }
            });

        $scope.$on('manualValidation', function (event) {
            validationService.setFormDirty($scope.detailForm.profileForm);
        });

    }
})();