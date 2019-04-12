(function () {
    'use strict';

    angular.module("settings.accounting").controller("exerciseMarketValueController", ctrlFunction);

    ctrlFunction.$inject = ["$scope", "accountingSvc", "$uibModalInstance", "$q", "$window", "modalAlertService", "validationService", "action", "selectedData"];
    function ctrlFunction($scope, accountingSvc, $uibModalInstance, $q, $window, modalAlertService, validationService, action, selectedData) {
        var vm = this;
        vm.initialized = false;
        vm.modalPageName = "Exercise Market Value Details";
        vm.action = action;
        vm.preferences = {};

        vm.lists = {
            countries: []
        };

        vm.emv = {
            exerciseMarketValueId: 0,
            countryCode: null,
            effectiveDate: null,
            marketValue: null
        }

        vm.initModal = function () {
            modalAlertService.clearAlerts();
            vm.initialized = false;

            var getEmvCountriesPromise = accountingSvc.getEmvCountries();
            getEmvCountriesPromise.then(function (data) {
                vm.lists.countries = data.countries;

                // check to see if we passed in any data to use as starting place
                if (selectedData) {
                    vm.emv.exerciseMarketValueId = selectedData.exerciseMarketValueId;
                    vm.emv.countryCode = selectedData.countryCode;
                    vm.emv.effectiveDate = new Date(selectedData.effectiveDate);
                    vm.emv.marketValue = selectedData.marketValue;
                }
            
                vm.initialized = true;
            });
        }

        vm.save = function () {
            modalAlertService.clearAlerts();
            var alert = { type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };

            // validate the form
            var activeForm = $scope.emvForm;
            if (activeForm.$invalid) {
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.emvForm);
                return;
            }

            if (vm.emv.marketValue && parseFloat(vm.emv.marketValue, 10) < 0) {
                alert.message = "Value cannot be less than 0.000000";
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.emvForm);
                return;
            }

            var valueString = vm.emv.marketValue.toString();
            if ((valueString.split(".").length === 2 && valueString.split(".")[1].length > 6) || valueString.indexOf("e-") !== -1) {
                alert.message = "Value cannot have more than 6 decimal precision.";
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.emvForm);
                return;
            }

            alert.type = "info";
            alert.message = "Saving...";
            modalAlertService.addNewAlert(alert);
            
            //save or update
            vm.initialized = false;
            if (vm.action === 'NEW') {
                vm.emv.exerciseMarketValueId = 0;
            }

            var updatePromise = accountingSvc.updateExerciseMarketValue(vm.emv);

            updatePromise.then(function () {
                modalAlertService.clearAlerts();
                alert.type = 'success';
                alert.message = 'The exercise market value has been saved successfully.';
                $uibModalInstance.close(alert);
            });
            updatePromise.catch(function (err) {
                modalAlertService.clearAlerts();
                alert.type = "danger";
                alert.message = err.data.message;
                modalAlertService.addNewAlert(alert);
            });
            updatePromise.finally(function () {
                vm.initialized = true;
            });
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        // initialize the modal
        vm.initModal();
    }
})();