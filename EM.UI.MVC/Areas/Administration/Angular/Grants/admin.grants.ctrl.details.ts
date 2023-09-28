(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsDetailsController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$scope", "validationService", "$timeout", "grantGateway", "$state"];
    function ctrlFn(grantService, grantValidationService, $scope, validationService, $timeout, grantGateway, $state) {
        var me = this;
        me.grantService = grantService;
        me.grantGateway = grantGateway;
        me.valSvc = grantValidationService;
        me.loadingMarketPrice = false;
        me.isPerformanceCycleDisabled = true;
        me.isPIULast = false;
        me.newGrant = {};
        me.employeeAwardAccountingMethods = ["Fixed", "Variable"];

        me.show = function () {
            console.log(me.grantService);
        }

        me.nextStep = function () {
            me.grantService.persistAward(false);
        }

        me.previousStep = function () {
            $state.go("Grantees");
        }

        me.asOfDateBuffer = new Date();

        me.loadMarketPrice = function () {
            var planField = $scope.newGrantDetailsForm.stockIncentivePlan;
            var grantDateField = $scope.newGrantDetailsForm.grantDate;
            if (planField.$valid && grantDateField.$valid) {
                me.loadingMarketPrice = true;
                var marketPricePromise = grantService
                    .getMarketPrice(me.grantService.grant.grantDate, me.grantService.grant.planId, me.grantService.grant.awardType);
                marketPricePromise.then(function (result) {
                    me.grantService.grant.marketPriceAtAward = result.value;
                    if (me.grantService.grant.awardType !== "PIU") {
                        me.grantService.grant.grantPrice = result.value;
                    }
                });
                marketPricePromise.finally(function () {
                    me.loadingMarketPrice = false;
                });
            } else {
                validationService.setFieldDirty(planField);
                validationService.setFieldDirty(grantDateField);
            }
        }

        me.loadDefaultGrantAction = function () {

            let index = me.grantService.awardOptions.grantTypes.findIndex(item => item === 'PIU');
            if (me.grantService.grant.planId && me.grantService.awardOptions.basePlans.filter(plan => plan.id == me.grantService.grant.planId).at(0).enablePiu == 'N') {
                if (index >= 0)
                    me.grantService.awardOptions.grantTypes.splice(index, 1);
            }
            else {
                if (index < 0)
                    me.grantService.awardOptions.grantTypes.push('PIU');
            }

            if (me.grantService.grant.planId !== 0) {
                var planPromise = me.grantGateway.getPlan(me.grantService.grant.planId);
                planPromise.then(function (result) {
                    var plan = result;
                    if (plan && plan.amortizeExpenseAsOf) {
                        me.grantService.grant.expenseStartType = plan.amortizeExpenseAsOf;
                    }
                    if (plan && plan.piuVestingType) {
                        me.grantService.grant.piuVestingType = plan.piuVestingType;
                    }
                    if (plan && plan.enablePiu) {
                        me.grantService.grant.enablePiu = plan.enablePiu;
                        me.grantService.enablePiu = plan.enablePiu;
                    } else {
                        me.grantService.grant.enablePiu = null;
                        me.grantService.enablePiu = null;
                    }
                    if (plan && plan.piuDistributionMethod) {
                        me.grantService.grant.piuDistributionMethod = plan.piuDistributionMethod;
                        me.grantService.piuPlanDistributionMethod = plan.piuDistributionMethod;
                    } else {
                        me.grantService.grant.piuDistributionMethod = null;
                        me.grantService.piuPlanDistributionMethod = null;
                    }
                    if (plan && plan.piuReq100PctVesting) {
                        me.grantService.grant.piuReq100PctVesting = plan.piuReq100PctVesting;
                    } else {
                        me.grantService.grant.piuReq100PctVesting = false;
                    }
                    if (plan && me.grantService.grant.awardType == "PIU") {
                        if (plan.piuDistributionMethod === "Cash" && plan.piuCashDistAccountingMethod && me.employeeAwardAccountingMethods.indexOf(plan.piuCashDistAccountingMethod) > -1) {
                            me.grantService.grant.employeeAwardAccountingMethod = plan.piuCashDistAccountingMethod;
                        } else if (plan.piuDistributionMethod === "Stock" && plan.piuStockDistAccountingMethod && me.employeeAwardAccountingMethods.indexOf(plan.piuStockDistAccountingMethod) > -1) {
                            me.grantService.grant.employeeAwardAccountingMethod = plan.piuStockDistAccountingMethod;
                        }
                    }
                    me.grantService.grant.grantActionSetup = plan.defaultGrantActionSetup;
                });
            }
        }

        me.filterForSelectedPlan = function () {
            return function (cycle) {
                if (!me.grantService.grant.planId) {
                    return true;
                }
                return Object.keys(cycle.stockOptionPlans).indexOf(me.grantService.grant.planId.toString()) > -1;
            }
        }

        me.performanceCycleSelector = function () {

            var templateId = me.grantService.grant.vestingTemplateId;
            var invalidTemplateId = true;
            var invalidPerformanceScheduleId = true;

            if (me.grantService.grant.performanceAwardType === 'Multiplier' && templateId == null) {
                me.isPerformanceCycleDisabled = true;
                me.grantService.grant.vestingTemplateId = me.grantService.grant.performanceScheduleId;
            }

            if (me.grantService.grant.performanceAwardType === 'Multiplier' && templateId >= 0) {

                me.isPerformanceCycleDisabled = true;
                me.grantService.grant.performanceScheduleId = templateId;
            }
            else if (me.grantService.grant.performanceAwardType === 'Banking') {

                me.isPerformanceCycleDisabled = false;

                // reset vesting template id if the id is not in the current option list. Doing so triggers the validation when click save.
                for (var i = 0, j = me.grantService.awardOptions.singleSegmentVestingTemplates.length; i < j; i++) {
                    if (me.grantService.grant.vestingTemplateId ===
                        me.grantService.awardOptions.singleSegmentVestingTemplates[i].id) {
                        invalidTemplateId = false;
                        break;
                    }
                }

                if (invalidTemplateId) {
                    me.grantService.grant.vestingTemplateId = null;
                }

                // reset performance schedule(cycle) id if the id is not in the current option list. Doing so triggers the validation when click save.
                for (var k = 0, m = me.grantService.awardOptions.performanceSchedules.length; k < m; k++) {
                    if (me.grantService.grant.performanceScheduleId ===
                        me.grantService.awardOptions.performanceSchedules[k].id) {
                        invalidPerformanceScheduleId = false;
                        break;
                    }
                }

                if (invalidPerformanceScheduleId) {
                    me.grantService.grant.performanceScheduleId = null;
                }
            }
        }

        me.resettingDates = function () {
            $timeout(function () {
                me.grantService.grant.vestingStartDate = angular.copy(me.grantService.grant.grantDate);
                me.grantService.grant.accountingCreateDate = angular.copy(me.grantService.grant.grantDate);
            }, 0);
        }

        me.resettingFields = function () {
            if (me.grantService.grant.awardType === 'PIU') {
                me.grantService.awardOptions.plans = me.grantService.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                me.isPIULast = true;
            }
            else if (me.isPIULast) {
                me.grantService.awardOptions.plans = me.grantService.awardOptions.basePlans;
                me.isPIULast = false;
            }
            me.grantService.grant.performanceAwardType = null;
            me.grantService.grant.performanceScheduleId = null;
            me.grantService.grant.vestingTemplateId = null;
            me.grantService.grant.employeeAwardAccountingMethod = "Fixed";
        }

        // validation
        $scope.$watch('newGrantDetailsForm.$valid', function (value) {

            if (angular.isDefined(value)) {
                me.valSvc.validationContext.newGrantDetailsForm = value;

                //Force the field validation
                if (me.valSvc.validationContext.persistTabErrors) {
                    validationService.setFormDirty($scope.newGrantDetailsForm);
                }
            }
        });

        $scope.$on("manualValidation", function () {
            validationService.setFormDirty($scope.newGrantDetailsForm);
        });

    }

})();