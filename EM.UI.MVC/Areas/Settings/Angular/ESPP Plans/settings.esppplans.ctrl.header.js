(function() {
    angular.module("settings.esppplans").controller("settingsEsppPlansHeaderController", ctrlFn);

    ctrlFn.$inject = ["esppPlansService", "uiAlertsService", "$scope", "$state", "$localStorage"];

    function ctrlFn(esppPlansService, uiAlertsService, $scope, $state, $localStorage) {


        var me = this;
        me.esppPlansService = esppPlansService;
        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();
        uiAlertsService.clearAlerts();
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];

        me.isNewPlan = isNewPlan(planId);
        if (planId === "Detail") {
            esppPlansService.loadDefaults();
        }
        else if (me.esppPlansService.planId !== planId) {
            esppPlansService.initializeData(planId);
        };

        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        me.shouldExitAfterOperation = false;

        me.persistPlan = function (shouldExit, event) {
            // clear errors
            uiAlertsService.clearAlerts();

            // check validation
            var isValid = me.esppPlansService.validationContext.isValid();


            var alert = {};
            var alert1 = {};
            var alert2 = {};
            var alert3 = {};
            var alert4 = {};
            var alert5 = {};
            var alert6 = {};
            if (isValid) {
                me.esppPlansService.validationContext.persistTabErrors = false;
                if (me.esppPlansService.esppPlanDetail.enableLockout && me.esppPlansService.esppPlanDetail.lockoutPriortoPP < 1) {
                    me.esppPlansService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    alert.message = "ERROR: Lockout period in 'Election Settings' tab doesn't have a value.  Should be greater than 0. ";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                }
                if (me.esppPlansService.esppPlanDetail.showIncAndDec === 'Y') {
                    if (me.esppPlansService.esppPlanDetail.midcycleIncreases == "Limit Increases To" &&
                        me.esppPlansService.esppPlanDetail.midcycleIncAllowedTimes < 1) {
                        me.esppPlansService.validationContext.persistTabErrors = true;
                        alert1.type = "danger";
                        alert1.message =
                            "ERROR: Payroll Deduction limit increase in 'Election Settings' should be greater than 0. ";
                        uiAlertsService.addNewAlert(alert1);
                        $scope.$broadcast("manualValidation", true);
                    }

                    if (me.esppPlansService.esppPlanDetail.midcycleDecreases == "Limit Decreases To" &&
                        me.esppPlansService.esppPlanDetail.midcycleDecAlllowedTimes < 1) {
                        me.esppPlansService.validationContext.persistTabErrors = true;
                        alert2.type = "danger";
                        alert2.message =
                            "ERROR: Payroll Deduction limit decrease in 'Election Settings' should be greater than 0. ";
                        uiAlertsService.addNewAlert(alert2);
                        $scope.$broadcast("manualValidation", true);
                    }
                } else {
                    if (me.esppPlansService.esppPlanDetail.midcycleChanges == "Limit Changes To" &&
                        me.esppPlansService.esppPlanDetail.midcycleChangeAllowedTimes < 1) {
                        me.esppPlansService.validationContext.persistTabErrors = true;
                        alert1.type = "danger";
                        alert1.message =
                            "ERROR: Payroll Deduction limit change in 'Election Settings' should be greater than 0. ";
                        uiAlertsService.addNewAlert(alert1);
                        $scope.$broadcast("manualValidation", true);
                    }
                }
               
                // specific validation for profile tab
                if (!me.esppPlansService.esppPlanDetail.allowPercentContrib && !me.esppPlansService.esppPlanDetail.allowAmountContrib)
                {
                    alert3.message = "At least one type of Contribution under Payroll Deduction Elections must be selected.";
                    me.esppPlansService.validationContext.persistTabErrors = true;
                    alert3.type = "danger";
                    uiAlertsService.addNewAlert(alert3);
                    $scope.$broadcast("manualValidation", true);
                  
                }
                else if (me.esppPlansService.esppPlanDetail.allowPercentContrib) {
                  
                    if (me.esppPlansService.esppPlanDetail.percentContribMin > me.esppPlansService.esppPlanDetail.percentContribMax)
                    {
                        alert3.message =
                            "Minimum percent based contribution cannot exceed maximum percent based contribution.";
                        me.esppPlansService.validationContext.persistTabErrors = true;
                        alert3.type = "danger";
                        uiAlertsService.addNewAlert(alert3);
                        $scope.$broadcast("manualValidation", true);
                      

                    }
                }

                if (me.esppPlansService.esppPlanDetail.allowAmountContrib) {
                        if (me.esppPlansService.esppPlanDetail.amountContribMin > me.esppPlansService.esppPlanDetail.amountContribMax) {
                            alert4.message =
                                "Minimum amount based contribution cannot exceed maximum percent based contribution.";
                            me.esppPlansService.validationContext.persistTabErrors = true;
                            alert4.type = "danger";
                            uiAlertsService.addNewAlert(alert4);
                            $scope.$broadcast("manualValidation", true);
                        }
                }

                if (me.esppPlansService.esppPlanDetail.participantWdContribSuspendOption === 'withdrawBeforeXDays') {
                    if (isNaN(me.esppPlansService.esppPlanDetail.withdrawBeforeXDays) || me.esppPlansService.esppPlanDetail.withdrawBeforeXDays < 1) {
                        alert5.message =
                            "The numbers of days before which the participant withdraws should be greater than or equal to 1.";
                        me.esppPlansService.validationContext.persistTabErrors = true;
                        alert5.type = "danger";
                        uiAlertsService.addNewAlert(alert5);
                        $scope.$broadcast("manualValidation", true);
                    }
                }
                if (((!isNaN(me.esppPlansService.esppPlanDetail.annualCashContributionLimit) && me.esppPlansService.esppPlanDetail.annualCashContributionLimit > 0)
                    || (!isNaN(me.esppPlansService.esppPlanDetail.annualSharesLimit) && me.esppPlansService.esppPlanDetail.annualSharesLimit  > 0))
                     && (me.esppPlansService.esppPlanDetail.calendarFiscalYear == undefined || me.esppPlansService.esppPlanDetail.calendarFiscalYear == null)) {
                    alert6.message = "Annual limits being used, please select calendar or fiscal year limit";
                    me.esppPlansService.validationContext.persistTabErrors = true;
                    alert6.type = "danger";
                    uiAlertsService.addNewAlert(alert6);
                    $scope.$broadcast("manualValidation", true);

                }
                
                if (!me.esppPlansService.validationContext.persistTabErrors)
                {
                    if (me.esppPlansService.esppPlanDetail.offeringShareLimit === 0) { me.esppPlansService.esppPlanDetail.offeringShareLimit = null; }
                    if (me.esppPlansService.esppPlanDetail.purchasesShareLimit === 0) { me.esppPlansService.esppPlanDetail.purchasesShareLimit = null; }
                    if (me.esppPlansService.esppPlanDetail.totalCashContributionLimit === 0) { me.esppPlansService.esppPlanDetail.totalCashContributionLimit = null; }
                    if (me.esppPlansService.esppPlanDetail.singleContributionLimit === 0) { me.esppPlansService.esppPlanDetail.singleContributionLimit = null; }
                    if (me.esppPlansService.esppPlanDetail.companyLimitPerPurchase === 0) { me.esppPlansService.esppPlanDetail.companyLimitPerPurchase = null; }
                    if (me.esppPlansService.esppPlanDetail.annualCashContributionLimit === 0) { me.esppPlansService.esppPlanDetail.annualCashContributionLimit = null; }
                    if (me.esppPlansService.esppPlanDetail.annualSharesLimit === 0) { me.esppPlansService.esppPlanDetail.annualSharesLimit = null; }
                    
                        me.shouldExitAfterOperation = shouldExit;
                        alert.type = "info";
                        alert.message = "Saving...";
                        uiAlertsService.addNewAlert(alert);

                       if (me.isNewPlan) {
                            me.createPlan();
                        } else {
                           me.updatePlan();
                       }
                    }
            } else {
                me.esppPlansService.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields or wrong values on some fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

        }

        me.createPlan = function () {
            me.esppPlansService.isInitialized.initialized = false;

            var combinedPlan = {};
            combinedPlan = esppPlansService.esppPlanDetail;
            combinedPlan.planReserves = esppPlansService.planReserveShares;
            combinedPlan.planFMVDefinitions = esppPlansService.planFMVDefinitions;
            
            var promise = esppPlansService.createEsppPlan(combinedPlan);
            promise.then(function result(resp) {
                if (me.shouldExitAfterOperation) {
                    window.location.href = './Index';
                }

                var alert = {};

                alert.message = "Plan created successfully";
                me.isNewPlan = false;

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
                me.esppPlansService.isInitialized.initialized = true;
            });
        }

        me.updatePlan = function () {
            me.esppPlansService.isInitialized.initialized = false;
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
                if (me.shouldExitAfterOperation) {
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
                me.esppPlansService.isInitialized.initialized = true;

            });
        }


        me.savePlan = function () {
            me.persistPlan(false);
        }

        me.savePlanAndExit = function () {
            me.persistPlan(true);
        }

        me.exit = function () {
            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }

        }

        me.actionList = [
            {
                displayName: "Save",
                action: me.savePlan,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.savePlanAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit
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


    }
})();