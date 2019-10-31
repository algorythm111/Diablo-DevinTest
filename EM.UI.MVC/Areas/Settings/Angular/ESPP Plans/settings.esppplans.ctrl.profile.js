(function() {
    angular.module("settings.esppplans").controller("settingsESPPPlansProfileController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "uiAlertsService", "$localStorage", "roleEnum", "$state"];

    function ctrlFn(esppPlansService, $scope, validationService, uiAlertsService, $localStorage, roleEnum, $state) {
        var vm = this;
        vm.currentState = $state;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Profile';
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        //console.log("currentContext in profile before set: ", currentContext.get().toString());
        //setTimeout(function () { currentContext.set("SETTINGS.ESPPPLANS.ESPPPLANDETAILS.PROFILE") }, 10);
        //console.log("currentContext in profile after set: ", currentContext.get().toString());
        vm.disableForm = false;
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.disableForm = true;
        }
      
        vm.profileSection = {}
        vm.profileSection.open = true;
        vm.offeringDetailsSection = {}
        vm.offeringDetailsSection.open = true;
        vm.purchaseContribSection = {}
        vm.purchaseContribSection.open = true;
        vm.limitSection = {};
        vm.limitSection.open = true;
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.profileSection.open = vm.offeringDetailsSection.open = vm.purchaseContribSection.open = vm.limitSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.profileSection.open = vm.offeringDetailsSection.open = vm.purchaseContribSection.open = vm.limitSection.open =true;
                vm.toggleAllText = "Collapse All";
            }
        }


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

        $scope.$watch(function () {
            return vm.currentState.current.name;
        },
            function () {
                if (vm.currentState.current.name) {
                    console.log("current state in profile: ", vm.currentState.current.name);
                    console.log("current context in profile: ", currentContext.get());
                }
            });

        vm.display718Warning = function () {
            uiAlertsService.clearAlerts();
            if (vm.esppPlanService.esppPlanDetail.discountRate > 5) {
                var alert = {};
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