(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctSetupController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "$scope", "validationService", "$localStorage", "$state", "roleEnum"];

    function controllerFn(accountingSvc, uiAlertsService, $scope, validationService, $localStorage, $state, roleEnum) {
        var vm = this;
        uiAlertsService.clearAlerts();

        // if current role is ESPP, disable some fields in accounting setup page
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ANONYMOUS || 
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.esppRole = true;
        }

        
        vm.setup = {
            ForfeitureMethod: [
                { id: 'Hyperbolic', value: "Hyperbolic (Grant level)" },
                { id: 'HyperbolicByTranche', value: "Hyperbolic by Tranche" },
                { id: 'StaticCompounded', value: "Static compounded (Annualized)" },
                { id: 'FlatEstimated', value: "Flat Estimated" },                
                { id: 'Actual', value: "Actual" }
            ],
        };

        accountingSvc.isInitialized.initialized = false;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;


        var getAccountingSetupPromise = accountingSvc.getAccountingSetup();
        getAccountingSetupPromise.then(function (data) {
            accountingSvc.isInitialized.initialized = true;
            vm.setup = data;
            console.log(data, "HEREEEEEEEEEEE");

            if (vm.setup.sfaS123REffectiveDate != null) {
                vm.setup.sfaS123REffectiveDate = new Date(vm.setup.sfaS123REffectiveDate);
            }
            if (vm.setup.asuAdoptionDate != null) {
                vm.setup.asuAdoptionDate = new Date(vm.setup.asuAdoptionDate);
            }
            vm.setup.preAdoptionExpenseRecognized = vm.setup.preAdoptionExpenseRecognized ? "Y" : "N";
            if (vm.setup.asu201807Date != null) {
                vm.setup.asu201807Date = new Date(vm.setup.asu201807Date);
            }            
        });



        vm.saveChanges = function () {

            accountingSvc.isInitialized.initialized = false;
            var setup = angular.copy(vm.setup);
            setup.preAdoptionExpenseRecognized = setup.preAdoptionExpenseRecognized == "Y";
            var activeForm = $scope.accountingSetupForm;

            // validation
            if (activeForm.$invalid) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                validationService.setFormDirty(activeForm);
                accountingSvc.isInitialized.initialized = true;
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                var savePromise = accountingSvc.saveAccountingSetup(setup);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                    accountingSvc.isInitialized.initialized = true;
                });
            }
        }
    }

})();