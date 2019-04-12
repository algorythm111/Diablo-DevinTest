(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansElectionSettingsController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope","uiAlertsService", "validationService"];

    function ctrlFn(esppPlansService, $scope, uiAlertsService, validationService) {
        var me = this;
        me.valSvc = validationService;
        me.esppPlanService = esppPlansService;
        me.esppPlanService.validationContext.activeForm = 'electionSettings';

        me.payrollDeductionSection = {}
        me.payrollDeductionSection.open = true;
        me.midcycleSection = {}
        me.midcycleSection.open = true;
        me.participantWithdrawalSection = {}
        me.participantWithdrawalSection.open = true;
        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.payrollDeductionSection.open = me.midcycleSection.open = me.participantWithdrawalSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.payrollDeductionSection.open = me.midcycleSection.open = me.participantWithdrawalSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }


        me.EnablePayrollIncrease = function () {
            var val = $('#Increases').val();
             
            if (val === "Limit Increases To") {
                return true;
            } else {
                return false;
            }
        }
        me.EnablePayrollDecrease = function () {
            var val = $('#Decreases').val();
            if (val === "Limit Decreases To") {
                return true;
            } else {
                return false;
            }
        }

        me.EnablePayrollChange = function () {
            var val = $('#Changes').val();
            if (val === "Limit Changes To") {
                return true;
            } else {
                return false;
            }
        }

        //Round to the nearest whole number(if decimal).
        me.roundToNearestWholeNumber = function () {
            me.esppPlanService.esppPlanDetail.percentContribMin = Math.round(me.esppPlanService.esppPlanDetail.percentContribMin);
            me.esppPlanService.esppPlanDetail.amountContribMin = parseFloat(me.esppPlanService.esppPlanDetail.amountContribMin.toFixed(2));
            me.esppPlanService.esppPlanDetail.amountContribMax = parseFloat(me.esppPlanService.esppPlanDetail.amountContribMax.toFixed(2));
            me.esppPlanService.esppPlanDetail.percentContribMax = Math.round(me.esppPlanService.esppPlanDetail.percentContribMax);
            //mid-cycle 
            me.esppPlanService.esppPlanDetail.midcycleDecAlllowedTimes = Math.round(me.esppPlanService.esppPlanDetail.midcycleDecAlllowedTimes);
            me.esppPlanService.esppPlanDetail.midcycleIncAllowedTimes = Math.round(me.esppPlanService.esppPlanDetail.midcycleIncAllowedTimes);
            me.esppPlanService.esppPlanDetail.lockoutPriortoPP = Math.round(me.esppPlanService.esppPlanDetail.lockoutPriortoPP);
            me.esppPlanService.esppPlanDetail.midcycleChangeAllowedTimes = Math.round(me.esppPlanService.esppPlanDetail.midcycleChangeAllowedTimes);
            me.esppPlanService.esppPlanDetail.withdrawBeforeXDays = Math.round(me.esppPlanService.esppPlanDetail.withdrawBeforeXDays);
        }
    }

})();