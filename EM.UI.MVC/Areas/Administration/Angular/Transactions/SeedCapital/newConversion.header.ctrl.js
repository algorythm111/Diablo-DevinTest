(function() {
    "use strict";

    newConversionHeaderController.$inject = ["newConversionService", "uiAlertsService", "$scope", "$state", "$window"];
    angular.module("admin.transactions.seedcapital").controller("newConversionHeaderController", newConversionHeaderController);

    var constants = {
        states: {
            conversionIssuances: "Convert.Issuance",
            conversionDetails: "Convert.Details",
            conversionConfim: "Convert.Confirm"
        }
    };

    function newConversionHeaderController(newConversionService, uiAlertsService, $scope, $state, $window) {
        this.$scope = $scope;
        this.$state = $state;
        this.$window = $window;
        this.service = newConversionService;
        this.uiAlertsService = uiAlertsService;
        this.validator = newConversionService.validator;

        var vm = this;

        //#region public methods

        vm.backButtonDisabled = function() {
            return vm.$state.includes(constants.states.conversionIssuances);
        };

        vm.convertButtonDisabled = function() {
            return vm.service.isLoadingData || (vm.convertButtonVisible() && !vm.validator.context.isValid());
        };

        vm.convertButtonVisible = function() {
            return vm.$state.includes(constants.states.conversionConfim);
        };

        vm.convertIssuance = function(redirectToTransactionOnSuccess) {
            uiAlertsService.clearAlerts();

            if (vm.validator.context.isValid()) {
                vm.uiAlertsService.createSavingAlert();
                vm.validator.context.persistTabErrors = false;
                vm.service.convertSelectedIssuances()
                    .then(function(result) {
                        if (redirectToTransactionOnSuccess) {
                            var transactionId = angular.isDefined(result) && angular.isDefined(result.createdIds) && result.createdIds.length > 0
                                                    ? result.createdIds[0]
                                                    : 0,
                                location = transactionId > 0
                                               ? "/EM/Administration/Transactions/Index#/Transactions/SecurityTransactions/" + transactionId +"/Details"
                                               : "/EM/Administration/Transactions/Index#/Transactions/SecurityTransactions";
                            $window.location.href = location;
                        } else {
                            $window.location.href = "/em/Administration/Transactions/Index#/Transactions/SeedCapital";
                        }
                    });
            } else {
                vm.validator.context.persistTabErrors = true;
                vm.validator.context.confirmTabIsValid = false;
                vm.uiAlertsService.addNewAlert({
                    message: "There are missing or invalid fields required to save. See fields indicated below.",
                    type: "danger"
                });

                $scope.$broadcast("manualValidation", true);
            }
        };

        vm.getTabCssClass = function(tabName) {
            var errorClass = "tab-title-error";
            if (angular.isUndefined(tabName)) { return ""; }

            switch (tabName.trim().toLowerCase()) {
                case "convert.confirm":
                    return vm.service.validator.context.confirmTabIsValid || !vm.service.validator.context.persistTabErrors
                               ? ""
                               : errorClass;
                case "convert.details":
                    return vm.service.validator.context.detailsTabIsValid || !vm.service.validator.context.persistTabErrors
                               ? ""
                               : errorClass;
                case "convert.issuance":
                    return vm.service.validator.context.issuanceTabIsValid || !vm.service.validator.context.persistTabErrors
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
                case constants.states.conversionConfim: { return true; }
                case constants.states.conversionDetails: {
                    return !vm.service.validator.context.conversionDetailsFormIsValid ||
                        vm.service.model.issuanceDetails.filter(function(issuance) {
                            return issuance.isSelected;
                        }).length === 0;
                }
                case constants.states.conversionIssuances: {
                    return !vm.service.model.selectedIssuances.length > 0;
                }
                default: {
                    return vm.$state.includes(constants.states.conversionConfim);
                }
            }
        };

        vm.nextButtonVisible = function() {
            return !vm.$state.includes(constants.states.conversionConfim);
        };

        vm.nextStep = function() {
            if (vm.$state.includes("Convert.Issuance")) {
                vm.$state.go("Convert.Details");
            } else if(vm.$state.includes("Convert.Details")) {
                vm.$state.go("Convert.Confirm");
            }
        };

        vm.previousStep = function() {
            if (vm.$state.includes("Convert.Details")) {
                vm.$state.go("Convert.Issuance");
            } else if(vm.$state.includes("Convert.Confirm")) {
                vm.$state.go("Convert.Details");
            }
        };

        vm.validateConversion = function() {
            // TODO Requirements forthcoming
        };

        vm.validateConversionButtonDisabled = function() {
            // TODO Requirements forthcoming
            return true;
        };

        //#endregion
    }
})();
