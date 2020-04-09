(function () {
    angular.module("settings.plans")
    .controller("settingsPlansHeaderController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "uiAlertsService", "$localStorage", "$state", "profileState"];
    function ctrlFn(planSvc, $scope, uiAlertsService, $localStorage, $state, profileState) {
        var me = this;
        me.planService = planSvc;
        me.profileState = profileState;
        uiAlertsService.clearAlerts();

        if ($localStorage["userProfileLocal"] === null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];
        me.showPiuTab =  me.localStorage.showPIU;

        // TODO: update this to use state params
        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();

        me.isNewPlan = isNewPlan(planId);
        if (planId === "Detail") {
            planSvc.loadDefaults();
        }
        else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        }


        me.closeAlert = function(index) {
            uiAlertsService.closeAlert(index);
        };

        me.shouldExitAfterOperation = false;

        me.persistPlan = function(shouldExit, event) {
            // clear errors
            uiAlertsService.clearAlerts();

            // check validation
            var isValid = me.planService.validationContext.isValid();

            var alert = {};
            if (isValid) {
                me.planService.validationContext.persistTabErrors = false;
                me.shouldExitAfterOperation = shouldExit;
                alert.type = "info";
                alert.message = "Saving...";
                uiAlertsService.addNewAlert(alert);

                if (me.planService.planDetail.exercisePackage === '-- None --') {
                    me.planService.planDetail.exercisePackage = null;
                }

                // for the 3 rounding purposes below, the residualTreatment and/or rule are changing, so need to update those. 
                planSvc.planRoundingRules.forEach(function(planRoundingRule) {
                    var roundingParams = planRoundingRule.displayName.split(' ');
                    var roundingTreatment = roundingParams[3];
                    if (planRoundingRule.displayName.indexOf("Pay Out") > -1) roundingTreatment = "Pay Out";
                    else if (planRoundingRule.displayName.indexOf("Place in Taxes") > -1) roundingTreatment = "Place in Taxes";

                    if (planRoundingRule.roundingPurpose === "Restricted Awards Tax Payment: Withhold to Cover" ||
                        planRoundingRule.roundingPurpose === "Handling of DOWN Exercise Residual Amounts" ||
                        planRoundingRule.roundingPurpose === "Handling of UP Exercise Residual Amounts") {

                        planRoundingRule.roundingRule = roundingParams[1];
                        planRoundingRule.roundingResidualTreatment = roundingTreatment;
                    }
                });

                if (me.isNewPlan) {
                    me.createPlan();
                } else {
                    me.updatePlan();
                }
            } else {
                me.planService.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

        };

        me.updatePlan = function() {

            // clear errors
            uiAlertsService.clearAlerts();

            // check validation
            var isValid = me.planService.validationContext.isValid();
            var alert = {};
            if (isValid) {
                me.planService.isInitialized.initialized = false;
                var combinedPlan = {};
                combinedPlan = planSvc.planDetail;
                combinedPlan.reserveShares = planSvc.planReserveShares;
                combinedPlan.reserveSharesParameters = planSvc.planReserveShareParameters;
                combinedPlan.grantNamingRules = planSvc.planGrantNamingRules;
                combinedPlan.planProvisions = planSvc.planProvisions;
                combinedPlan.fairMarketValueDefinitions = planSvc.planFMVDefinitions;
                combinedPlan.roundingRuleDefinitions = planSvc.planRoundingRules;
                combinedPlan.taxPaymentConfigurations = planSvc.planTaxPaymentConfigs;
                combinedPlan.dividendEquivalentConfigurations = planSvc.planDEUConfigs;
                combinedPlan.terminationConfigurations = planSvc.planTerminationConfigs;
                combinedPlan.exercisePaymentShareElections = planSvc.planExercisePaymentShareElections;

                var promise = planSvc.updatePlan(combinedPlan);
                promise.then(function result(resp) {
                    // reload the user profile to update max share precision for the session
                    profileState.reload(true);

                    if (me.shouldExitAfterOperation) {
                        if (hasNoId()) {
                            window.location.href = './Index';
                        } else {
                            window.location.href = '../Index';
                        }

                    }

                    // totango tacking
                    if (useTotango) {
                        totango.track("Update Plan", totangoModules.setting);
                    }

                    var alert = {};
                    alert.type = "success";
                    alert.message = "Update successful";
                    uiAlertsService.addNewAlert(alert);
                });
                promise.catch(function(err) {
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function() {
                    for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                        if (uiAlertsService.alerts[i].message === "Saving...") {
                            uiAlertsService.closeAlert(i);
                        }
                    }
                    me.planService.isInitialized.initialized = true;

                });
            } else {
                me.planService.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }


        };

        me.createPlan = function() {
            me.planService.isInitialized.initialized = false;

            var combinedPlan = {};
            combinedPlan = planSvc.planDetail;
            combinedPlan.reserveShares = planSvc.planReserveShares;
            combinedPlan.reserveSharesParameters = planSvc.planReserveShareParameters;
            combinedPlan.grantNamingRules = planSvc.planGrantNamingRules;
            combinedPlan.planProvisions = planSvc.planProvisions;
            combinedPlan.fairMarketValueDefinitions = planSvc.planFMVDefinitions;
            combinedPlan.roundingRuleDefinitions = planSvc.planRoundingRules;
            combinedPlan.taxPaymentConfigurations = planSvc.planTaxPaymentConfigs;
            combinedPlan.dividendEquivalentConfigurations = planSvc.planDEUConfigs;
            combinedPlan.terminationConfigurations = planSvc.planTerminationConfigs;
            combinedPlan.exercisePaymentShareElections = planSvc.planExercisePaymentShareElections;

            var promise = planSvc.createPlan(combinedPlan);
            promise.then(function result(resp) {
                // reload the user profile to update max share precision for the session
                profileState.reload(true);

                if (me.shouldExitAfterOperation) {
                    window.location.href = './Index';
                }

                var alert = {};

                alert.message = "Plan created successfully";
                me.planService.planDetail.id = resp.createdPlanId;
                me.planService.planDetail.sequenceNumber = resp.createdSequenceNumber;
                me.isNewPlan = false;

                // totango tacking
                if (useTotango) {
                    totango.track("Update Plan", totangoModules.grant);
                }

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                window.location.href = '/em/Settings/Plan/Detail/' + resp.createdPlanId + '#/' + $state.current.name;

            });
            promise.catch(function(err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function() {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                }
                me.planService.isInitialized.initialized = true;
            });
        };

        me.savePlan = function() {
            me.persistPlan(false);
        };

        me.savePlanAndExit = function() {
            me.persistPlan(true);
        };

        me.exit = function() {
            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }

        };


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
        if (me.isNewPlan) {
            me.actionList.pop();
        }
    }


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

})();