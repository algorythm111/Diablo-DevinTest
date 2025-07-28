(function () {
    angular.module("admin.transactions").controller("adminTransactionsCreateDividend", ctrlFn);

    ctrlFn.$inject = ["$state", "dividendsService", "$q", "uiAlertsService", "$scope", "validationService", "$uibModal", "divConstants", "$localStorage"];

    function ctrlFn($state, dividendsService, $q, uiAlertsService, $scope, validationService, $uibModal, divConstants, $localStorage) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.dividend = vm.dividend || {};
        vm.constants = divConstants;

        vm.loading = true;
        vm.securityCurrency = "";

        vm.validationContext = {
            newDividendForm: true
        }
        vm.loadingPrice = false;
        vm.valSvc = validationService;
        vm.dividend.participantAttributeFilter = null;
        vm.dividend.grantAttributeFilter = null;

        vm.changeOnFocusForInterestRate = function ($event, decimal) {
            $event.currentTarget.value = parseFloat($event.currentTarget.value).toFixed(decimal);
            if ($event.currentTarget.value === "0." + "0".repeat(decimal)) {
                vm.dividend.frequency = vm.constants.frequencies.id = '1';
                vm.dividend.accrualDays = vm.constants.accrualDays[1];//365
            }
        };

        vm.adjustDecimalPrecision = function () {
            vm.dividend.paymentAmountPerUnit = parseFloat(vm.dividend.paymentAmountPerUnit.toString().match(/^-?\d+(?:\.\d{0,6})?/)[0]);
        }

        vm.getSecurityCurrency = function (securityId) {
            dividendsService.getSecurityCurrency(securityId)
                .then(result => {
                    vm.securityCurrency = result.value;
                });
        }

        vm.getPlanSecurityCurrency = function (planId) {
            if (planId == null) {
                if (vm.securityCurrency !== "")
                    vm.securityCurrency = "";
            }
            else
                dividendsService.getPlanSecurityCurrency(planId)
                    .then(result => {
                        vm.securityCurrency = result.value;
                    });
        }

        vm.isMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        vm.previewDividend = function () {
            var isValid = vm.validationContext.newDividendForm;
            var alert;
            if (isValid) {
                // set plan name for preview
                var stockIncentivePlan;
                vm.dividend.allPlanHolder = vm.plans; // holds all the plans to the preview screen, so no need to query the plans again
                vm.dividend.securityCurrency = vm.securityCurrency;
                if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                    if (vm.dividend.appliesTo === "Grant") {
                        stockIncentivePlan = _.find(vm.plans,
                            function (plan) {
                                return plan.id === vm.dividend.stockOptionPlanId;
                            });
                        vm.dividend.stockIncentivePlan = angular.isDefined(stockIncentivePlan)
                            ? stockIncentivePlan.planName
                            : "ALL";
                        vm.dividend.securityName = "";
                    } else {
                        var security = _.find(vm.securities,
                            function (security) {
                                return security.id === vm.dividend.securityId;
                            });
                        vm.dividend.securityName = angular.isDefined(security) ? security.securityName : "ALL";
                        vm.dividend.stockIncentivePlan = "";
                    }
                    vm.dividend.grantType = vm.dividend.restrictedStockTypeCode;
                } else {
                    stockIncentivePlan = _.find(vm.plans, function (plan) {
                        return plan.id === vm.dividend.stockOptionPlanId;
                    });
                    vm.dividend.stockIncentivePlan = angular.isDefined(stockIncentivePlan) ? stockIncentivePlan.planName : "ALL";
                }

                $state.go("Transactions.PreviewDividend", { dividend: vm.dividend });
            } else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.showWarningForPSU = function () {
            if (!$localStorage.userProfileLocal.enabledHybridModel && vm.constants.paymentMethod.stock && (vm.dividend.grantType === "ALL" || vm.dividend.grantType === "PSU")) {
                $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.modal.warningForPSU.html',
                    controller: 'adminDEUWarningForPSU',
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
            }
        }

        vm.exit = function () {
            $state.go("Transactions.Dividends.Summary", {}, { reload: true });
        }
        vm.actionsList = [
            {
                displayName: "Preview Dividend/DEU Creation",
                action: vm.previewDividend
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];
        var securitiesOptionPromise = dividendsService.getSecurityList();
        var plansOptionPromise = dividendsService.getPlanList();
        var awardLabelsPromise = dividendsService.getAwardLabels();
        var schemaPropertyValueByNamePromise = dividendsService.getSchemaPropertyValueByName(vm.constants.enableCashAccruedFeatureName, vm.constants.enableCashAccruedFeatureValue);
        $q.all([securitiesOptionPromise, plansOptionPromise, awardLabelsPromise, schemaPropertyValueByNamePromise])
            .then(function (results) {
                vm.securities = results[0];
                vm.plans = results[1];
                vm.awardLabels = results[2].data.lookupValues;
                vm.loading = false;
                vm.isCashDeuFeatureEnabled = results[3].value === 'ON';
            },
                function () {
                    vm.loading = false;
                });


        vm.visibility = {};
        vm.disable = {};

        vm.updateVisibility = function () {

            vm.visibility = {};
            vm.disable = {};
            if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                vm.visibility.dividendRelated = true;
                vm.visibility.declarationDate = true;
            }
            if (vm.dividend.appliesTo === "Security") {
                vm.visibility.security = true;
            } else if (vm.dividend.appliesTo === "Grant") {
                vm.visibility.divPlan = true;
                vm.visibility.divGrantType = true;
            }
            if (vm.dividend.paymentMethod === vm.constants.paymentMethod.stock) {
                vm.visibility.taxableCompFmv = true;
                vm.visibility.roundingRule = true;
                vm.visibility.calculationPrice = true;
            }
            if (vm.dividend.calculationMethod === "CashPerShare") {
                vm.visibility.cashAmount = true;
            }
            if (vm.dividend.calculationMethod === "Rate") {
                vm.visibility.rate = true;
                vm.visibility.calculationPrice = true;
            }

            if (vm.dividend.calculationPrice === "FMVForPurchaseDate") {
                vm.visibility.fmvForRecordDate = true;
                vm.visibility.getPrice = true;
            }
            if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) {
                vm.visibility.deuRelated = true;
                if (vm.dividend.paymentMethod === vm.constants.paymentMethod.stock) {

                    vm.visibility.fmvForRecordDate = true;
                    vm.visibility.getPrice = true;

                    vm.dividend.calculateCashDivEquivOnVestedOnly = false;
                    vm.dividend.calculateBothUnvestedAndVested = false;

                    vm.disable.calculateCashDivEquivOnVestedOnly = true;
                    vm.disable.calculateBothUnvestedAndVested = false;

                } else if (vm.dividend.paymentMethod === vm.constants.paymentMethod.cashAccrued) {

                    vm.dividend.calculateCashDivEquivOnVestedOnly = false;
                    vm.dividend.calculateBothUnvestedAndVested = false;

                    vm.disable.calculateCashDivEquivOnVestedOnly = true;
                    vm.disable.calculateBothUnvestedAndVested = true;

                } else if ([vm.constants.paymentMethod.cashPayout, vm.constants.paymentMethod.cash].indexOf(vm.dividend.paymentMethod) > -1) {

                    vm.disable.calculateCashDivEquivOnVestedOnly = false;
                    vm.disable.calculateBothUnvestedAndVested = false;

                }
            }
            if (vm.dividend.paymentMethod === vm.constants.paymentMethod.stock) {
                vm.visibility.stockPaymentAmountPerUnit = true;
            }

            if ([vm.constants.paymentMethod.cashPayout, vm.constants.paymentMethod.cash].indexOf(vm.dividend.paymentMethod) > -1) {
                vm.visibility.cashAmountPerUnit = true;
            }

            if (vm.dividend.paymentMethod === vm.constants.paymentMethod.cashAccrued && vm.isCashDeuFeatureEnabled) {
                vm.visibility.cashAmountPerUnit = true;
                vm.visibility.interestRate = true;
                vm.visibility.frequency = true;
                vm.visibility.accrualDays = true;
            }

        };

        vm.getFmvForExerciseDate = function () {
            vm.loadingPrice = true;
            if ((vm.dividend.appliesTo === "Security" || vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) && vm.dividend.securityId && vm.dividend.recordDate) {
                var marketPricePromise = dividendsService
                    .getSecurityMarketPrice(vm.dividend.recordDate, vm.dividend.securityId);
                marketPricePromise.then(function (result) {
                    vm.dividend.fmvForRecordDate = result.closePrice;
                });
                marketPricePromise.catch(function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                marketPricePromise.finally(function () {
                    vm.loadingPrice = false;
                });

            } else if ((vm.dividend.appliesTo === "Grant" || vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) && vm.dividend.stockOptionPlanId && vm.dividend.recordDate) {
                var promise = dividendsService.getMarketPrice(vm.dividend.recordDate, vm.dividend.stockOptionPlanId, "RS"); // divide is always RS award type. Passing "RS" to the backend is sufficient.
                promise.then(function (result) {
                    vm.dividend.fmvForRecordDate = result.value;
                });
                promise.catch(function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                promise.finally(function () {
                    vm.loadingPrice = false;
                });
            }
            else {
                vm.loadingPrice = false;
                var alert = {
                    type: "warning",
                    message: "Please select a security or plan and a valid record date to get the market price."
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
            }
        }

        // validation
        $scope.$watch('newDividendForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.newDividendForm = value;
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.newDividendForm);
        });

        vm.grantTypes = [
            {
                id: "ALL",
                value: "ALL"
            },
            {
                id: "RSA",
                value: "RSA"
            },
            {
                id: "RSP",
                value: "RSP"
            },
            {
                id: "PSS",
                value: "PSS"
            }
        ];

        vm.deuAwardTypes = [
            {
                id: "ALL",
                value: "ALL"
            },
            {
                id: "RSU",
                value: "RSU"
            },
            {
                id: "CRSU",
                value: "CRSU"
            },
            {
                id: "PSU",
                value: "PSU"
            }
        ];

        vm.onCalculateCashDivEquivOnVestedOnlyChanged = function () {
            if (vm.visibility.deuRelated && vm.dividend.calculateCashDivEquivOnVestedOnly) {
                vm.dividend.calculateBothUnvestedAndVested = !vm.dividend.calculateCashDivEquivOnVestedOnly;
            }
        };

        vm.onCalculateBothUnvestedAndVestedChanged = function () {
            if (vm.visibility.deuRelated && vm.dividend.paymentMethod !== vm.constants.paymentMethod.stock && vm.dividend.calculateBothUnvestedAndVested) {
                vm.dividend.calculateCashDivEquivOnVestedOnly = !vm.dividend.calculateBothUnvestedAndVested;
            }
        };
    }
})();
