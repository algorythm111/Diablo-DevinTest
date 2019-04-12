(function () {
    'use strict';

    angular.module("settings.accounting").controller("countryRuleController", ctrlFunction);

    ctrlFunction.$inject = ["$scope", "accountingSvc", "$uibModalInstance", "$q", "$window", "modalAlertService", "validationService", "action", "selectedData"];
    function ctrlFunction($scope, accountingSvc, $uibModalInstance, $q, $window, modalAlertService, validationService, action, selectedData) {
        var vm = this;
        vm.initialized = false;
        vm.modalPageName = "Country Rule Details";
        vm.action = action;
        vm.preferences = {};

        vm.lists = {
            countries: []
        };

        vm.countryRule = {
            allocId: 0,
            basis: "V",
            ruleId: null,
            countryCode: null,
            description: null
        }

        vm.initModal = function () {
            modalAlertService.clearAlerts();
            var promises = [];
            vm.initialized = false;
            

            var getEmvCountriesPromise = accountingSvc.getEmvCountries();
            promises.push(getEmvCountriesPromise);

            getEmvCountriesPromise.then(function (data) {
                vm.lists.countries = data.countries;
            });

            var getTaxationRulesPromise = accountingSvc.getTaxationRules();
            promises.push(getTaxationRulesPromise);

            getTaxationRulesPromise.then(function (data) {
                vm.lists.rules = data.rules;
            });

            $q.all(promises)
                .then(function () {
                    // check to see if we passed in any data to use as starting place
                    if (selectedData) {
                        vm.countryRule.allocId = selectedData.allocId;
                        vm.countryRule.basis = selectedData.basis === "Vest" ? "V" : "E";
                        vm.countryRule.countryCode = selectedData.countryCode;
                        vm.countryRule.description = selectedData.description;
                        vm.countryRule.ruleId = selectedData.ruleId.toString();
                    }
                    vm.initialized = true;
                });
        }


        vm.save = function () {
            modalAlertService.clearAlerts();
            var alert = { type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };
            
            // validate the form
            var activeForm = $scope.crForm;
            if (activeForm.$invalid) {
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.crForm);
                return;
            }
            
            alert.type = "info";
            alert.message = "Saving...";
            modalAlertService.addNewAlert(alert);
            
            //save or update
            vm.initialized = false;
            
            if (vm.action === 'NEW') {
                vm.countryRule.allocId = 0;
            }
            vm.countryRule.ruleId = parseInt(vm.countryRule.ruleId, 10);

            if (vm.countryRule.ruleId === 1 || vm.countryRule.ruleId === 3) {
                vm.countryRule.basis = "V";
            }

            var updatePromise = accountingSvc.updateCountryRule(vm.countryRule);

            updatePromise.then(function () {
                modalAlertService.clearAlerts();
                alert.type = 'success';
                alert.message = 'The country rule has been saved successfully.';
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