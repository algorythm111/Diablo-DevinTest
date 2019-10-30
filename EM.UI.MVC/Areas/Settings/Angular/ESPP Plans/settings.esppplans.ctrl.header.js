(function() {
    angular.module("settings.esppplans").controller("settingsEsppPlansHeaderController", ctrlFn);

    ctrlFn.$inject = ["esppPlansService", "uiAlertsService", "$scope", "$state", "$localStorage"];

    function ctrlFn(esppPlansService, uiAlertsService, $scope, $state, $localStorage) {


        var vm = this;
        vm.esppPlansService = esppPlansService;
        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();
        uiAlertsService.clearAlerts();
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];
        vm.currentState = $state;

        vm.isNewPlan = isNewPlan(planId);
        if (planId === "Detail") {
            esppPlansService.loadDefaults();
        }
        else if (vm.esppPlansService.planId !== planId) {
            esppPlansService.initializeData(planId);
        };

        vm.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        vm.shouldExitAfterOperation = false;

        vm.persistPlan = function (shouldExit, event) {
            // clear errors
            uiAlertsService.clearAlerts();

            // check validation
            var isValid = vm.esppPlansService.validationContext.isValid();


            var alert = {};
            var alert1 = {};
            var alert2 = {};
            var alert3 = {};
            var alert4 = {};
            var alert5 = {};
            var alert6 = {};
            if (isValid) {
                vm.esppPlansService.validationContext.persistTabErrors = false;
                if (vm.esppPlansService.esppPlanDetail.enableLockout && vm.esppPlansService.esppPlanDetail.lockoutPriortoPP < 1) {
                    vm.esppPlansService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    alert.message = "ERROR: Lockout period in 'Election Settings' tab doesn't have a value.  Should be greater than 0. ";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                }
                if (vm.esppPlansService.esppPlanDetail.showIncAndDec === 'Y') {
                    if (vm.esppPlansService.esppPlanDetail.midcycleIncreases == "Limit Increases To" &&
                        vm.esppPlansService.esppPlanDetail.midcycleIncAllowedTimes < 1) {
                        vm.esppPlansService.validationContext.persistTabErrors = true;
                        alert1.type = "danger";
                        alert1.message =
                            "ERROR: Payroll Deduction limit increase in 'Election Settings' should be greater than 0. ";
                        uiAlertsService.addNewAlert(alert1);
                        $scope.$broadcast("manualValidation", true);
                    }

                    if (vm.esppPlansService.esppPlanDetail.midcycleDecreases == "Limit Decreases To" &&
                        vm.esppPlansService.esppPlanDetail.midcycleDecAlllowedTimes < 1) {
                        vm.esppPlansService.validationContext.persistTabErrors = true;
                        alert2.type = "danger";
                        alert2.message =
                            "ERROR: Payroll Deduction limit decrease in 'Election Settings' should be greater than 0. ";
                        uiAlertsService.addNewAlert(alert2);
                        $scope.$broadcast("manualValidation", true);
                    }
                } else {
                    if (vm.esppPlansService.esppPlanDetail.midcycleChanges == "Limit Changes To" &&
                        vm.esppPlansService.esppPlanDetail.midcycleChangeAllowedTimes < 1) {
                        vm.esppPlansService.validationContext.persistTabErrors = true;
                        alert1.type = "danger";
                        alert1.message =
                            "ERROR: Payroll Deduction limit change in 'Election Settings' should be greater than 0. ";
                        uiAlertsService.addNewAlert(alert1);
                        $scope.$broadcast("manualValidation", true);
                    }
                }
               
                // specific validation for profile tab
                if (!vm.esppPlansService.esppPlanDetail.allowPercentContrib && !vm.esppPlansService.esppPlanDetail.allowAmountContrib)
                {
                    alert3.message = "At least one type of Contribution under Payroll Deduction Elections must be selected.";
                    vm.esppPlansService.validationContext.persistTabErrors = true;
                    alert3.type = "danger";
                    uiAlertsService.addNewAlert(alert3);
                    $scope.$broadcast("manualValidation", true);
                  
                }
                else if (vm.esppPlansService.esppPlanDetail.allowPercentContrib) {
                  
                    if (vm.esppPlansService.esppPlanDetail.percentContribMin > vm.esppPlansService.esppPlanDetail.percentContribMax)
                    {
                        alert3.message =
                            "Minimum percent based contribution cannot exceed maximum percent based contribution.";
                        vm.esppPlansService.validationContext.persistTabErrors = true;
                        alert3.type = "danger";
                        uiAlertsService.addNewAlert(alert3);
                        $scope.$broadcast("manualValidation", true);
                      

                    }
                }

                if (vm.esppPlansService.esppPlanDetail.allowAmountContrib) {
                        if (vm.esppPlansService.esppPlanDetail.amountContribMin > vm.esppPlansService.esppPlanDetail.amountContribMax) {
                            alert4.message =
                                "Minimum amount based contribution cannot exceed maximum percent based contribution.";
                            vm.esppPlansService.validationContext.persistTabErrors = true;
                            alert4.type = "danger";
                            uiAlertsService.addNewAlert(alert4);
                            $scope.$broadcast("manualValidation", true);
                        }
                }

                if (vm.esppPlansService.esppPlanDetail.participantWdContribSuspendOption === 'withdrawBeforeXDays') {
                    if (isNaN(vm.esppPlansService.esppPlanDetail.withdrawBeforeXDays) || vm.esppPlansService.esppPlanDetail.withdrawBeforeXDays < 1) {
                        alert5.message =
                            "The numbers of days before which the participant withdraws should be greater than or equal to 1.";
                        vm.esppPlansService.validationContext.persistTabErrors = true;
                        alert5.type = "danger";
                        uiAlertsService.addNewAlert(alert5);
                        $scope.$broadcast("manualValidation", true);
                    }
                }
                if (((!isNaN(vm.esppPlansService.esppPlanDetail.annualCashContributionLimit) && vm.esppPlansService.esppPlanDetail.annualCashContributionLimit > 0)
                    || (!isNaN(vm.esppPlansService.esppPlanDetail.annualSharesLimit) && vm.esppPlansService.esppPlanDetail.annualSharesLimit  > 0))
                     && (vm.esppPlansService.esppPlanDetail.calendarFiscalYear == undefined || vm.esppPlansService.esppPlanDetail.calendarFiscalYear == null)) {
                    alert6.message = "Annual limits being used, please select calendar or fiscal year limit";
                    vm.esppPlansService.validationContext.persistTabErrors = true;
                    alert6.type = "danger";
                    uiAlertsService.addNewAlert(alert6);
                    $scope.$broadcast("manualValidation", true);

                }
                
                if (!vm.esppPlansService.validationContext.persistTabErrors)
                {
                    if (vm.esppPlansService.esppPlanDetail.offeringShareLimit === 0) { vm.esppPlansService.esppPlanDetail.offeringShareLimit = null; }
                    if (vm.esppPlansService.esppPlanDetail.purchasesShareLimit === 0) { vm.esppPlansService.esppPlanDetail.purchasesShareLimit = null; }
                    if (vm.esppPlansService.esppPlanDetail.totalCashContributionLimit === 0) { vm.esppPlansService.esppPlanDetail.totalCashContributionLimit = null; }
                    if (vm.esppPlansService.esppPlanDetail.singleContributionLimit === 0) { vm.esppPlansService.esppPlanDetail.singleContributionLimit = null; }
                    if (vm.esppPlansService.esppPlanDetail.companyLimitPerPurchase === 0) { vm.esppPlansService.esppPlanDetail.companyLimitPerPurchase = null; }
                    if (vm.esppPlansService.esppPlanDetail.annualCashContributionLimit === 0) { vm.esppPlansService.esppPlanDetail.annualCashContributionLimit = null; }
                    if (vm.esppPlansService.esppPlanDetail.annualSharesLimit === 0) { vm.esppPlansService.esppPlanDetail.annualSharesLimit = null; }
                    
                        vm.shouldExitAfterOperation = shouldExit;
                        alert.type = "info";
                        alert.message = "Saving...";
                        uiAlertsService.addNewAlert(alert);

                       if (vm.isNewPlan) {
                            vm.createPlan();
                        } else {
                           vm.updatePlan();
                       }
                    }
            } else {
                vm.esppPlansService.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields or wrong values on some fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

        }

        vm.createPlan = function () {
            vm.esppPlansService.isInitialized.initialized = false;

            var combinedPlan = {};
            combinedPlan = esppPlansService.esppPlanDetail;
            combinedPlan.planReserves = esppPlansService.planReserveShares;
            combinedPlan.planFMVDefinitions = esppPlansService.planFMVDefinitions;
            
            var promise = esppPlansService.createEsppPlan(combinedPlan);
            promise.then(function result(resp) {
                if (vm.shouldExitAfterOperation) {
                    window.location.href = './Index';
                }

                var alert = {};

                alert.message = "Plan created successfully";
                vm.isNewPlan = false;

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);                
                window.location.href = '/em/Settings/EsppPlans/Detail/' + resp.createdPlanId + '#/' + $state.current.name;

            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                vm.esppPlansService.isInitialized.initialized = true;
            });
        }

        vm.updatePlan = function () {
            vm.esppPlansService.isInitialized.initialized = false;
            var combinedPlan = {};
            combinedPlan = esppPlansService.esppPlanDetail;
            combinedPlan.planReserves = esppPlansService.planReserveShares;
            combinedPlan.planFMVDefinitions = esppPlansService.planFMVDefinitions;

            if (combinedPlan.midcycleIncreases === 'No Increases Allowed' || combinedPlan.midcycleIncreases === 'Unlimited Increases') {
                combinedPlan.midcycleIncAllowedTimes = null;
            }
            if (combinedPlan.midcycleDecreases === 'No Decreases Allowed' || combinedPlan.midcycleDecreases === 'Unlimited Decreases') {
                combinedPlan.midcycleDecAllowedTimes = null;
            }
            if (combinedPlan.midcycleChanges === 'No Changes Allowed' || combinedPlan.midcycleChanges === 'Unlimited Changes') {
                combinedPlan.midcycleChangeAllowedTimes = null;
            }
            var promise = esppPlansService.updateEsppPlan(combinedPlan, planId);
            promise.then(function result(resp) {
                if (vm.shouldExitAfterOperation) {
                    if (hasNoId()) {
                        window.location.href = './Index';
                    } else {
                        window.location.href = '../Index';
                    }

                }
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);
            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                vm.esppPlansService.isInitialized.initialized = true;

            });
        }


        vm.savePlan = function () {
            vm.persistPlan(false);
        }

        vm.savePlanAndExit = function () {
            vm.persistPlan(true);
        }

        vm.exit = function () {
            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }

        }

        // since actionlist loads only once and we need some tabs read only and others read/write, we cannot set safeForReadOnly on these actions
        vm.actionList = [
            {
                displayName: "Save",
                action: vm.savePlan,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: vm.savePlanAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];
       
        function isNewPlan(planId) {
            if (isNaN(planId)) {
                return true;
            } else if (planId > 0) {
                return false;
            }
            return true;
        }
    
        function hasNoId() {
            var currentPathArray = window.location.pathname.split('/');
            var pathId = currentPathArray.pop();
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }

        //$scope.$watch(function () {
        //    return vm.currentState.current.name;
        //},
        //    function () {
        //        if (vm.currentState.current.name) {
        //            console.log("current state in header: ", vm.currentState.current.name);
        //            console.log("current context in header: ", currentContext.get());
        //        }
        //    });

        //var watchInitialize =
        //    $scope.$watch(function () {
        //        return vm.currentState.current.name;
        //    },
        //        function () {
        //            if (vm.currentState.current.name === 'Profile') {
        //                currentContext.set('SETTINGS.ESPPPLANS.ESPPPLANDETAILS.PROFILE');
        //                console.log("current state in header: ", vm.currentState.current.name);
        //                console.log("current context in header: ", currentContext.get());
        //                vm.actionList = [
        //                    {
        //                        displayName: "Save",
        //                        action: vm.savePlan,
        //                        safeForReadOnly: false
        //                    },
        //                    {
        //                        displayName: "Save & Exit",
        //                        action: vm.savePlanAndExit,
        //                        safeForReadOnly: false
        //                    },
        //                    {
        //                        displayName: "Exit without Saving",
        //                        action: vm.exit
        //                    }
        //                ];
        //                watchInitialize();
        //            }
        //        });
    }
})();