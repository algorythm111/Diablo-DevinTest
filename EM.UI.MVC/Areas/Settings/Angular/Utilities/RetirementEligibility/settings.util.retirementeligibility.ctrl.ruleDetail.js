"use strict";
(function () {
    angular.module('settings.util').controller('settingsUtilRuleDetailController', ctrlFn);
    ctrlFn.$inject = ["$stateParams", "utilitiesMainSvc", "retirementEligibilitySvc", "uiAlertsService", "$state", "$scope", "validationService", "$uibModal"];
    function ctrlFn($stateParams, utilitiesMainSvc, retirementEligibilitySvc, uiAlertsService, $state, $scope, validationService, $uibModal) {
        var vm = this;
        debugger;
        $scope.stopNavigationOnUnsavedChanges = true;
        vm.grantTypes = ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"];
        vm.ruleId = $stateParams.id;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.utilitiesMainService.isInitialized.intialized = false;
        vm.rule = {};
        vm.grantType = "";
        uiAlertsService.clearAlerts();
        vm.valSvc = validationService;
        vm.isCreatingNew = isNewItem(vm.ruleId);
        vm.validationContext = {};
        vm.validationContext.persistTabErrors = false; // should the tabs stay an ugly red due to errors?
        vm.participantAttribute = function () {
            var modalInstance = $uibModal.open({
                templateUrl: "/EM/Areas/Settings/Angular/Utilities/RetirementEligibility/settings.util.retirementeligibility.tmpl.participantAttribute.html",
                controller: "settingsUtilParticpantAttributeController",
                controllerAs: 'ctrl',
                size: 'lg',
            });
            modalInstance.result.then(function (result) {
                debugger;
                if (result.updateSuccessful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
        };
        vm.loadData = function () {
            debugger;
            vm.utilitiesMainService.isInitialized.intialized = false;
            var getRetirementEligibilityPromise = retirementEligibilitySvc.getRuleDetails(vm.ruleId);
            getRetirementEligibilityPromise.then(function (result) {
                debugger;
                vm.rule = result.data;
            });
            getRetirementEligibilityPromise.finally(function () {
                vm.utilitiesMainService.isInitialized.intialized = true;
            });
        };
        if (!isNewItem(vm.ruleId)) {
            debugger;
            vm.loadData();
        }
        vm.persistRule = function (exitAfterSaving) {
            var isValid = vm.validationContext.isValid();
            var alert = {};
            if (isValid) {
                vm.utilitiesMainService.isInitialized.intialized = false;
                uiAlertsService.createSavingAlert();
                $scope.ruleDetailForm.$setPristine();
                var savePromise = void 0;
                if (isNewItem(vm.ruleId)) {
                    savePromise = retirementEligibilitySvc.createRule(vm.rule);
                }
                else {
                    savePromise = retirementEligibilitySvc.updateRule(vm.rule);
                }
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        if (isNewItem(vm.ruleId)) {
                            vm.ruleId = result.createdIds[0];
                        }
                        vm.loadData();
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    vm.utilitiesMainService.isInitialized.intialized = true;
                    if (exitAfterSaving) {
                        $state.go("RetirementEligibility", {}, { reload: true });
                    }
                });
            }
            else {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };
        vm.saveChanges = function () {
            vm.persistRule(false);
        };
        vm.saveChangesAndExit = function () {
            vm.persistRule(true);
        };
        vm.exitWithoutSaving = function () {
            $state.go("RetirementEligibility", {}, { reload: true });
        };
        vm.actionList = [
            {
                displayName: "Save",
                action: vm.saveChanges,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: vm.saveChangesAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit Without Saving",
                action: vm.exitWithoutSaving
            }
        ];
        // validation
        $scope.$watch('ruleDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.ruleDetailForm = value;
            }
        });
        $scope.$on("manualValidation", function (_event) {
            vm.valSvc.setFormDirty($scope.ruleDetailForm);
        });
        function isNewItem(id) {
            vm.utilitiesMainService.isInitialized.intialized = true;
            return Number(id) <= 0;
        }
    }
})();
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.ruleDetail.js.map