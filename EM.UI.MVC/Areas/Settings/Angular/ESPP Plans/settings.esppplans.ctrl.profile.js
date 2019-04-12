(function() {
    angular.module("settings.esppplans").controller("settingsESPPPlansProfileController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "uiAlertsService"];

    function ctrlFn(esppPlansService, $scope, validationService, uiAlertsService) {
        var me = this;
        me.valSvc = validationService;
        me.esppPlanService = esppPlansService;
        me.esppPlanService.validationContext.activeForm = 'Profile';
      
        me.profileSection = {}
        me.profileSection.open = true;
        me.offeringDetailsSection = {}
        me.offeringDetailsSection.open = true;
        me.purchaseContribSection = {}
        me.purchaseContribSection.open = true;
        me.limitSection = {};
        me.limitSection.open = true;
        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.profileSection.open = me.offeringDetailsSection.open = me.purchaseContribSection.open = me.limitSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.profileSection.open = me.offeringDetailsSection.open = me.purchaseContribSection.open = me.limitSection.open =true;
                me.toggleAllText = "Collapse All";
            }
        }


        // validation
        $scope.$watch('profileForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.esppPlanService.validationContext.profileForm = value;

                //Force the field validation
                if (me.esppPlanService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.profileForm);
                }
            }
        });

        me.display718Warning = function () {
            uiAlertsService.clearAlerts();
            if (me.esppPlanService.esppPlanDetail.discountRate > 5) {
                var alert = {};
                alert.type = "warning";
                alert.message = "Entering a discount greater than 5% will cause the plan to be treated as Compensatory under ASC 718.";
                uiAlertsService.addNewAlert(alert);
            }
        }

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.profileForm);
        });

        //Round to Nearest Whole Number (if decimal).
        me.roundToNearestWholeNumber = function () {
            me.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths = Math.round(me.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths);
            me.esppPlanService.esppPlanDetail.companyLimitPerPurchase = Math.round(me.esppPlanService.esppPlanDetail.companyLimitPerPurchase);
            me.esppPlanService.esppPlanDetail.singleContributionLimit = Math.round(me.esppPlanService.esppPlanDetail.singleContributionLimit);
            me.esppPlanService.esppPlanDetail.totalCashContributionLimit = Math.round(me.esppPlanService.esppPlanDetail.totalCashContributionLimit);
            me.esppPlanService.esppPlanDetail.purchasesShareLimit = Math.round(me.esppPlanService.esppPlanDetail.purchasesShareLimit);
            me.esppPlanService.esppPlanDetail.offeringShareLimit = Math.round(me.esppPlanService.esppPlanDetail.offeringShareLimit);
            me.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths = Math.round(me.esppPlanService.esppPlanDetail.offeringPeriodDurationMonths);
            me.esppPlanService.esppPlanDetail.purchaseDurationMonths = Math.round(me.esppPlanService.esppPlanDetail.purchaseDurationMonths);
            if (me.esppPlanService.esppPlanDetail.annualCashContributionLimit != null) { me.esppPlanService.esppPlanDetail.annualCashContributionLimit = Math.round(me.esppPlanService.esppPlanDetail.annualCashContributionLimit); }
            if (me.esppPlanService.esppPlanDetail.annualSharesLimit != null) { me.esppPlanService.esppPlanDetail.annualSharesLimit = Math.round(me.esppPlanService.esppPlanDetail.annualSharesLimit); }

            if ((me.esppPlanService.esppPlanDetail.annualCashContributionLimit == null || me.esppPlanService.esppPlanDetail.annualCashContributionLimit == 0) &&
                (me.esppPlanService.esppPlanDetail.annualSharesLimit == null || me.esppPlanService.esppPlanDetail.annualSharesLimit == 0)) {
                me.esppPlanService.esppPlanDetail.calendarFiscalYear = null;
            }            
        }

    }

})();