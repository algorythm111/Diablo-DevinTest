(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctSetupController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "$scope", "validationService", "$localStorage", "$state", "roleEnum", "equityHolderAttributeSvc", "$confirm"];

    function controllerFn(accountingSvc, uiAlertsService, $scope, validationService, $localStorage, $state, roleEnum, equityHolderAttributeSvc, $confirm) {
        var vm = this;
        uiAlertsService.clearAlerts();

        // if current role is ESPP, disable some fields in accounting setup page
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ANONYMOUS ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.esppRole = true;
        }
                
        vm.setup = {};

        vm.forfeitureMethod = {
            'Blank': "",
            'Hyperbolic': "Hyperbolic (Grant level)",
            'HyperbolicByTranche': "Hyperbolic by Tranche",
            'StaticCompounded': "Static compounded (Annualized)",
            'FlatEstimated': "Flat Estimated",
            'Actual': "Actual"
        };

        vm.participantAttributesFRCalculation =[];
        accountingSvc.isInitialized.initialized = false;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        let lastConfirmedParticipantAttribute;
        var getAccountingSetupPromise = accountingSvc.getAccountingSetup();
        getAccountingSetupPromise.then(function (data) {
            accountingSvc.isInitialized.initialized = true;
            vm.setup = data;            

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
                        
            vm.setup.forfeitureMethod = vm.setup.forfeitureMethod != null ? vm.setup.forfeitureMethod : "";
            lastConfirmedParticipantAttribute = angular.copy(vm.setup.participantAttributesFRCalculation);
        });

        var getEquityHolderAttributesPromise = equityHolderAttributeSvc.getEquityHolderAttributes();
        getEquityHolderAttributesPromise.then(({ data }) => {
            vm.participantAttributesFRCalculation = data
                ?.filter(attr => attr.isTracked)
                .map(attr => attr.name) || [];
        });

        vm.isSaveChangesRestricted = () => {
            return accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingSetup);
        }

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
                
        vm.onParticipantAttributeChange = function () {
            const selected = vm.setup.participantAttributesFRCalculation;
            $confirm({
                text: 'Participant Attribute Name is linked to a period end close, selecting a new participant attribute will not link to a previous period end close, a new period end close will need to be created',
                title: 'Confirm',
                size: "sm",
                ok: 'Yes',
                cancel: 'No'
            }, { size: "sm" })
                .then(function () { // The user clicked "Yes" (OK)
                    // Update previousValue to the current selection                    
                    lastConfirmedParticipantAttribute = angular.copy(selected);
                })
                .catch(function () {// The user clicked "No" (Cancel) or dismissed the modal                    
                    $scope.$applyAsync(function () {                        
                        vm.setup.participantAttributesFRCalculation = angular.copy(lastConfirmedParticipantAttribute);
                    });
                });
        };
    }

})();