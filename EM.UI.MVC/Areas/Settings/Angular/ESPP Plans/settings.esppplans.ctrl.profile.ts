(function() {
    angular.module("settings.esppplans").controller("settingsESPPPlansProfileController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "uiAlertsService", "$localStorage", "roleEnum"];

    function ctrlFn(esppPlansService, $scope, validationService, uiAlertsService, $localStorage, roleEnum) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Profile';
        vm.disableForm = false;
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.disableForm = true;
        }
        vm.isBamlEnv = $localStorage.userProfileLocal.configCompanyName?.toLowerCase() === "baml";
        vm.planCurrencies = $localStorage.userProfileLocal.companyCurrencySettings?.currencies;
      
        vm.profileSection = {}
        vm.profileSection.open = true;
        vm.offeringDetailsSection = {}
        vm.offeringDetailsSection.open = true;
        vm.purchaseContribSection = {}
        vm.purchaseContribSection.open = true;
        vm.limitSection = {};
        vm.limitSection.open = true;
        vm.toggleAllText = "Collapse All";

        vm.showSharesWithholding = () => {
            return vm.esppPlanService.isTaxGroupEnabled && vm.esppPlanService.esppPlanDetail.qualified423Plan === 'N';
        }

        vm.showCurrencySuffixForLimits = () => {
            return vm.esppPlanService.isMultiCurrencyEnabled() && vm.esppPlanService.esppPlanDetail.security?.stockExchangeCurrency;
        }


        //#region select element ng-options arrays

        vm.enrollmentOptions = [
            { label: "Roll Forward", value: "Y" },
            { label: "Do not roll forward", value: "N" },
            { label: "Open", value: "O" }
        ];
        vm.grantDateDefinitionOptions = [
            "Beginning of Purchase Period",
            "Beginning of Offering Period",
            "Enrollment Date"
        ];
        vm.purchaseDetailsSharedOptions = ["Refund", "Carry-Forward to next Purchase"];
        vm.purchasePriceBasisOptions = [
            "Lookback (lower Grant or Purchase Date FMV)",
            "Beginning of Offering Period FMV",
            "Purchase Date FMV"
        ];
        vm.qualified423PlanOptions = [
            { label: "No", value: "N" }, 
            { label: "Yes", value: "Y" }, 
            { label: "Both", value: "B" }
        ];
        vm.treatmentOfContributionsOptions = ["Refund", "Purchase"];

        //#endregion

        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.profileSection.open = vm.offeringDetailsSection.open = vm.purchaseContribSection.open = vm.limitSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.profileSection.open = vm.offeringDetailsSection.open = vm.purchaseContribSection.open = vm.limitSection.open =true;
                vm.toggleAllText = "Collapse All";
            }
        }

        //Temporarily hide/filter setting due to it not working correctly CEM-48282
        vm.grantDateDefinitionOptionsFiltered = vm.grantDateDefinitionOptions.filter(function(option) {
            return option !== "Beginning of Purchase Period";
        });

        // validation
        $scope.$watch('profileForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.esppPlanService.validationContext.profileForm = value;

                //Force the field validation
                if (vm.esppPlanService.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.profileForm);
                }
            }
        });

        vm.display718Warning = function () {
            uiAlertsService.clearAlerts();
            if (vm.esppPlanService.esppPlanDetail.discountRate > 5) {
                const alert = {} as IAlert;
                alert.type = "warning";
                alert.message = "Entering a discount greater than 5% will cause the plan to be treated as Compensatory under ASC 718.";
                uiAlertsService.addNewAlert(alert);
            }
        }

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.profileForm);
        });

        //Round to Nearest Whole Number (if decimal).
        vm.roundToNearestWholeNumber = function () {
            vm.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths = Math.round(vm.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths);
            vm.esppPlanService.esppPlanDetail.companyLimitPerPurchase = Math.round(vm.esppPlanService.esppPlanDetail.companyLimitPerPurchase);
            vm.esppPlanService.esppPlanDetail.singleContributionLimit = Math.round(vm.esppPlanService.esppPlanDetail.singleContributionLimit);
            vm.esppPlanService.esppPlanDetail.totalCashContributionLimit = Math.round(vm.esppPlanService.esppPlanDetail.totalCashContributionLimit);
            vm.esppPlanService.esppPlanDetail.purchasesShareLimit = Math.round(vm.esppPlanService.esppPlanDetail.purchasesShareLimit);
            vm.esppPlanService.esppPlanDetail.offeringShareLimit = Math.round(vm.esppPlanService.esppPlanDetail.offeringShareLimit);
            vm.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths = Math.round(vm.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths);
            vm.esppPlanService.esppPlanDetail.purchaseDurationMonths = Math.round(vm.esppPlanService.esppPlanDetail.purchaseDurationMonths);
            if (vm.esppPlanService.esppPlanDetail.annualCashContributionLimit != null) { vm.esppPlanService.esppPlanDetail.annualCashContributionLimit = Math.round(vm.esppPlanService.esppPlanDetail.annualCashContributionLimit); }
            if (vm.esppPlanService.esppPlanDetail.annualSharesLimit != null) { vm.esppPlanService.esppPlanDetail.annualSharesLimit = Math.round(vm.esppPlanService.esppPlanDetail.annualSharesLimit); }

            if ((vm.esppPlanService.esppPlanDetail.annualCashContributionLimit == null || vm.esppPlanService.esppPlanDetail.annualCashContributionLimit == 0) &&
                (vm.esppPlanService.esppPlanDetail.annualSharesLimit == null || vm.esppPlanService.esppPlanDetail.annualSharesLimit == 0)) {
                vm.esppPlanService.esppPlanDetail.calendarFiscalYear = null;
            }            
        }

    }

})();