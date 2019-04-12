(function() {
    "use strict";

    newIssuanceHeaderController.$inject = ["newIssuanceService", "newIssuanceValidationService", "uiAlertsService", "$scope", "$state", "$window"];
    angular.module("admin.transactions.seedcapital").controller("newIssuanceHeaderController", newIssuanceHeaderController);

    var constants = {
        state: {
            issuanceConfirm: "Issuance.Confirm",
            issuanceDetails: "Issuance.Details",
            issuanceParticipants: "Issuance.Participants"
        }
    };

    function newIssuanceHeaderController(newIssuanceService, newIssuanceValidationService, uiAlertsService, $scope, $state, $window) {
        var vm = this;

        vm.$state = $state;
        vm.service = newIssuanceService;
        vm.uiAlertsService = uiAlertsService;
        vm.validator = newIssuanceValidationService;

        //#region public/exposed functions

        vm.backButtonDisabled = function() {
            return vm.$state.includes(constants.state.issuanceParticipants);
        };

        vm.createButtonDisabled = function() {
            return vm.service.isLoadingData || !vm.validator.context.isValid();
        };

        vm.createButtonVisible = function() {
            return vm.$state.includes(constants.state.issuanceConfirm) &&
                vm.service.model.participantIssuanceDetails.filter(function(details) {
                    return details.isSelected;
                }).length > 0;
        };

        vm.createIssuance = function() {
            saveSeedCapitalTransaction();
        };

        vm.getMainContainerCssClass = function() {
            return vm.$state.includes(constants.state.issuanceConfirm) ? "full-width" : "";
        };

        vm.getTabCssClass = function(tabName) {
            var errorClass = "tab-title-error";
            if (angular.isUndefined(tabName)) { return ""; }

            switch (tabName.trim().toLowerCase()) {
                case "confirm":
                    return vm.validator.context.confirmTabIsValid || !vm.validator.context.persistTabErrors
                        ? ""
                        : errorClass;
                case "details":
                    return vm.validator.context.detailsTabIsValid || !vm.validator.context.persistTabErrors
                        ? ""
                        : errorClass;
                case "participants":
                    return vm.validator.context.participantsTabIsValid || !vm.validator.context.persistTabErrors
                        ? ""
                        : errorClass;
                default: return "";
            }
        };

        vm.getTabLinkCssClass = function(tabName) {
            var activeClass = "tab-title-active";
            if (angular.isUndefined(tabName)) { return ""; }
            return vm.$state.includes(tabName) ? activeClass : "";
        };

        vm.nextButtonDisabled = function() {
            switch (vm.$state.current.name) {
                case constants.state.issuanceConfirm: { return true; }
                case constants.state.issuanceDetails: { return false; }
                case constants.state.issuanceParticipants: {
                    return vm.service.model.selectedParticipants.length === 0;
                }
                default: { return true; }
            }
        };

        vm.nextButtonVisible = function() {
            return !vm.$state.includes(constants.state.issuanceConfirm);
        };

        vm.nextStep = function() {
            if (vm.$state.includes(constants.state.issuanceParticipants)) {
                vm.$state.go(constants.state.issuanceDetails);
            } else if(vm.$state.includes(constants.state.issuanceDetails)) {
                vm.$state.go(constants.state.issuanceConfirm);
            }
        };

        vm.previousStep = function() {
            if (vm.$state.includes(constants.state.issuanceDetails)) {
                vm.$state.go(constants.state.issuanceParticipants);
            } else if(vm.$state.includes(constants.state.issuanceConfirm)) {
                vm.$state.go(constants.state.issuanceDetails);
            }
        };

        vm.validateButtonVisible = function() {
            // TODO implement when purpose and/or need of the validate button becomes clearer
            return false;
            //return vm.$state.includes("Confirm");
        };

        vm.validateNewIssuance = function() {
            // TODO validateNewIssuance
            return;
        };

        vm.validateNewIssuanceButtonDisabled = function() {
            // TODO implement when purpose and/or need of the validate button becomes clearer
            return vm.service.isLoadingData || vm.validateButtonVisible();
        };

        //#endregion

        //#region private functions

        function createSeedCapitalTransaction() {
            vm.service.createSeedCapitalTransactions()
                .then(function() {
                    vm.uiAlertsService.clearAlerts();
                    vm.uiAlertsService.createSavedAlert();
                    $window.location.href = "/EM/Administration/Transactions/Index#/Transactions/SeedCapital";
                })
                .catch(function(error) {
                    vm.uiAlertsService.clearAlerts();
                    vm.uiAlertsService.createErrorAlert(error);
                });
        }

        function saveSeedCapitalTransaction() {    
            vm.uiAlertsService.clearAlerts();

            // TODO Validation
            if (vm.validator.context.isValid()) {
                vm.uiAlertsService.createSavingAlert();
                vm.validator.context.persistTabErrors = false;
                createSeedCapitalTransaction();
            } else {
                vm.validator.context.persistTabErrors = true;
                vm.validator.context.confirmTabIsValid = false;
                vm.uiAlertsService.addNewAlert({
                    message: "There are missing or invalid fields required to save. See fields indicated below.",
                    type: "danger"
                });

                $scope.$broadcast("manualValidation", true);
            }
        }

        //#endregion
    }
})();
