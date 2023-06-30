(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansElectionSettingsController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope","uiAlertsService", "validationService", "$localStorage", "roleEnum"];

    function ctrlFn(esppPlansService, $scope, uiAlertsService, validationService, $localStorage, roleEnum) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'electionSettings';

        vm.midcycleChangeOptions = ["No Changes Allowed", "Unlimited Changes", "Limit Changes To"];
        vm.midcycleDecreaseOptions = ["No Decreases Allowed", "Unlimited Decreases", "Limit Decreases To"];
        vm.midcycleIncreaseOptions = ["No Increases Allowed", "Unlimited Increases", "Limit Increases To"];

        vm.disableForm = false;

        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.disableForm = true;
        }

        vm.payrollDeductionSection = {}
        vm.payrollDeductionSection.open = true;
        vm.midcycleSection = {}
        vm.midcycleSection.open = true;
        vm.participantWithdrawalSection = {}
        vm.participantWithdrawalSection.open = true;
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.payrollDeductionSection.open = vm.midcycleSection.open = vm.participantWithdrawalSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.payrollDeductionSection.open = vm.midcycleSection.open = vm.participantWithdrawalSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }


        vm.EnablePayrollIncrease = function () {
            if (vm.esppPlanService.esppPlanDetail.showIncAndDec === "N") { return false; }
            return !!vm.esppPlanService.esppPlanDetail && 
                vm.esppPlanService.esppPlanDetail.midcycleIncreases === "Limit Increases To";
        }

        vm.EnablePayrollDecrease = function () {
            if (vm.esppPlanService.esppPlanDetail.showIncAndDec === "N") { return false; }
            return !!vm.esppPlanService.esppPlanDetail && 
                vm.esppPlanService.esppPlanDetail.midcycleDecreases === "Limit Decreases To";
        }

        vm.EnablePayrollChange = function () {
            if (vm.esppPlanService.esppPlanDetail.showIncAndDec === "Y") { return false; }
            return !!vm.esppPlanService.esppPlanDetail && 
                vm.esppPlanService.esppPlanDetail.midcycleChanges === "Limit Changes To";
        }

        //Round to the nearest whole number(if decimal).
        vm.roundToNearestWholeNumber = function () {
            vm.esppPlanService.esppPlanDetail.percentContribMin = Math.round(vm.esppPlanService.esppPlanDetail.percentContribMin);
            vm.esppPlanService.esppPlanDetail.amountContribMin = !!vm.esppPlanService.esppPlanDetail.amountContribMin
                ? parseFloat(vm.esppPlanService.esppPlanDetail.amountContribMin.toFixed(2))
                : null;
            vm.esppPlanService.esppPlanDetail.amountContribMax = !!vm.esppPlanService.esppPlanDetail.amountContribMax
                ? parseFloat(vm.esppPlanService.esppPlanDetail.amountContribMax.toFixed(2))
                : null;
            vm.esppPlanService.esppPlanDetail.percentContribMax = Math.round(vm.esppPlanService.esppPlanDetail.percentContribMax);
            //mid-cycle 
            vm.esppPlanService.esppPlanDetail.midcycleDecAlllowedTimes = Math.round(vm.esppPlanService.esppPlanDetail.midcycleDecAlllowedTimes);
            vm.esppPlanService.esppPlanDetail.midcycleIncAllowedTimes = Math.round(vm.esppPlanService.esppPlanDetail.midcycleIncAllowedTimes);
            vm.esppPlanService.esppPlanDetail.lockoutPriortoPP = Math.round(vm.esppPlanService.esppPlanDetail.lockoutPriortoPP);
            vm.esppPlanService.esppPlanDetail.midcycleChangeAllowedTimes = Math.round(vm.esppPlanService.esppPlanDetail.midcycleChangeAllowedTimes);
            vm.esppPlanService.esppPlanDetail.withdrawBeforeXDays = Math.round(vm.esppPlanService.esppPlanDetail.withdrawBeforeXDays);
        }
    }

})();