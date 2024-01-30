(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEsppOfferingPeriodsElectionSettingsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$scope", "validationService"];

    function ctrlFn(adminEsppOfferingPeriodsService, $scope, validationService) {
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.isMultipleCurrencyEnabled = vm.offeringPeriodsSvc.getIsMulticurrencyEnabled() && vm.offeringPeriodsSvc.planSecurityCurrency;
        vm.pdeSection = { open: true };
        vm.midCycleSection = { open: true };
        vm.pwcsoSection = { open: true };

        vm.midcycleChangeOptions = ["No Changes Allowed", "Unlimited Changes", "Limit Changes To"];
        vm.midcycleDecreaseOptions = ["No Decreases Allowed", "Unlimited Decreases", "Limit Decreases To"];
        vm.midcyleIncreaseOptions = ["No Increases Allowed", "Unlimited Increases", "Limit Increases To"];

        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.pdeSection.open = vm.midCycleSection.open = vm.pwcsoSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.pdeSection.open = vm.midCycleSection.open = vm.pwcsoSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.resetIncreaseTimes = function() {
            if ((vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleIncreases === "Unlimited Increases") || (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleIncreases === "No Increases Allowed")) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalIncreasesAllowed = null;
            }
        }

        vm.resetDecreaseTimes = function () {
            if ((vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleDecreases === "Unlimited Decreases") || (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleDecreases === "No Decreases Allowed")) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalDecreasesAllowed = null;
            }
        }

        vm.resetChangeTimes = function () {
            if ((vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleChanges === "Unlimited Changes") || (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.midcycleChanges === "No Changes Allowed")) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalChangesAllowed = null;
            }
        }

        vm.setWithdrawAndSuspend = function() {
            if (vm.offeringPeriodsSvc.offeringPeriod.electionSettings.bothWithdrawAndSuspend) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings
                    .showSuspendContributions = vm.offeringPeriodsSvc.offeringPeriod.electionSettings
                    .showWithdrawMe = true;
            } else {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings
    .showSuspendContributions = vm.offeringPeriodsSvc.offeringPeriod.electionSettings
    .showWithdrawMe = false;
            }
        }

        // validation
        $scope.$watch("detailForm.electionSettingsForm.$valid", function (value) {
            if (angular.isDefined(value)) {
                vm.offeringPeriodsSvc.validationContext.electionSettingsForm = value;
                vm.offeringPeriodsSvc.validationContext.isElectionSettingsFormVisited = true;
                //Force the field validation
                if (vm.offeringPeriodsSvc.validationContext.persistTabErrors) {
                    validationService.setFormDirty($scope.detailForm.electionSettingsForm);
                }
            }
        });

        $scope.$watch("detailForm.electionSettingsForm.$dirty",
            function(value) {
                if (angular.isDefined(value)) {
                    vm.offeringPeriodsSvc.validationContext.isElectionSettingsFormDirty = value;
                }
            });

        $scope.$on('manualValidation', function (event) {
            validationService.setFormDirty($scope.detailForm.electionSettingsForm);
        });

        //Round to Nearest Whole Number (if decimal).
        vm.roundToNearestWholeNumber = function () {
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumPercentBasedContribution = Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumPercentBasedContribution);
            if (angular.isDefined(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumAmountBasedContribution)) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumAmountBasedContribution = parseFloat(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.minimumAmountBasedContribution.toFixed(2));
            }
            if (angular.isDefined(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumAmountBasedContribution)) {
                vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumAmountBasedContribution = parseFloat(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumAmountBasedContribution.toFixed(2));
            }

            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumPercentBasedContribution = Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.maximumPercentBasedContribution);

            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalDecreasesAllowed =
                Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalDecreasesAllowed);
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalIncreasesAllowed =
                Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalIncreasesAllowed);
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.purchasePeriodLockoutDays =
                Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.purchasePeriodLockoutDays);
            vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalChangesAllowed =
                Math.round(vm.offeringPeriodsSvc.offeringPeriod.electionSettings.totalChangesAllowed);
        }

    }
})();