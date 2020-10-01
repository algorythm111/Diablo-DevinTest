(function() {

    angular.module("admin.analytics").controller("adminAnalyticsCarveOutDetailController", ctrlFn);

    ctrlFn.$inject = ["analyticsService", "$stateParams", "uiAlertsService", "$scope", "validationService", "$state", "$uibModal"];

    function ctrlFn(analyticsService, $stateParams, uiAlertsService, $scope, validationService, $state, $uibModal) {
        var vm = this;
        vm.analyticsService = analyticsService;
        vm.valSvc = validationService;
        vm.warrantId = Number($stateParams.id);
        vm.warrant = {};
        uiAlertsService.clearAlerts();

        vm.validationContext = {
            warrantDetailForm: true
        }

        vm.warrantDetail = { open: true };
        vm.equityHolderDetail = { open: true };
        vm.contactInfoDetail = { open: true };
        if (vm.warrantId) {
            loadData();
        }

        vm.save = function() {
            vm.persistCarveOut(false);
        }

        vm.saveAndExit = function() {
            vm.persistCarveOut(true);
        }
        
        vm.exit = function() {
            $state.go("Analytics.CarveOut.List");
        }

        vm.persistCarveOut = function(shouldExit) {
            var isValid = vm.validationContext.warrantDetailForm;
            var alert;
            if (vm.warrant.exerciseDate) {
                if (vm.warrant.cancellationDate > vm.warrant.exerciseDate) {
                    uiAlertsService.clearAlerts();
                    vm.validationContext.persistTabErrors = true;
                    alert = {};
                    alert.type = "danger";
                    alert.message = "Cancellation date cannot be after exercise date.";
                    uiAlertsService.addNewAlert(alert);
                    return;
                }
            }
            if (vm.warrant.warrantStatus === "Cancelled"
                && (vm.warrant.cancellationDate < vm.warrant.issueDate || vm.warrant.cancellationDate > vm.warrant.expirationDate)) {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                alert.message = "Cancellation date cannot be before the issue date or after the expiration date.";
                uiAlertsService.addNewAlert(alert);
                return;
            }


            if (isValid) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.analyticsService.isInitialized.initialized = false;
                var savePromise = vm.analyticsService.saveWarrant(vm.warrant, vm.warrantId);
                savePromise.then(function() {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    if (shouldExit) {
                        vm.exit();
                    }
                });
                savePromise.catch(function(response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                savePromise.finally(function () {
                    vm.analyticsService.isInitialized.initialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

        }

        vm.actionsList = [
            {
                displayName: "Save",
                action: vm.save,
                safeForReadOnly: false
            },
            {
                displayName: "Save and Exit",
                action: vm.saveAndExit,
                safeForReadOnly: false
            },
        ];

        var securitiesOptionPromise = vm.analyticsService.getSecurityList();
        securitiesOptionPromise.then(function (result) {
            vm.securities = result;
        });
        securitiesOptionPromise.catch(function () {
            var alert = {
                type: "danger",
                message: "There was an error getting securities. Please try again."
            }
            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert(alert);
        });
        securitiesOptionPromise.finally(function () {
            vm.analyticsService.isInitialized.initialized = true;
        });
        vm.statuses = [
            {
                id: "Active",
                label: "Active"
            },
            {
                id: "Inactive",
                label: "Inactive",
                disabled: true
            },
            {
                id: "Cancelled",
                label: "Cancelled"
            }
        ];


        // validation
        $scope.$watch('warrantDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.warrantDetailForm = value;
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.warrantDetailForm);
        });

        function loadData() {

            vm.analyticsService.isInitialized.initialized = false;
            var dataPromise = vm.analyticsService.getWarrant(vm.warrantId);
            dataPromise.then(function (result) {
                vm.warrant = result;
                if (vm.warrant.expirationDate) {
                    vm.warrant.expirationDate = new Date(vm.warrant.expirationDate);
                }
                if (vm.warrant.issueDate) {
                    vm.warrant.issueDate = new Date(vm.warrant.issueDate);
                }
                if (vm.warrant.cancellationDate) {
                    vm.warrant.cancellationDate = new Date(vm.warrant.cancellationDate);
                }
                if (vm.warrant.exerciseDate) {
                    vm.warrant.exerciseDate = new Date(vm.warrant.exerciseDate);
                    vm.warrant.warrantStatus = "Exercised";
                }
            });
            dataPromise.catch(function (response) {
                uiAlertsService.createErrorAlert(response);
            });
            dataPromise.finally(function () {
                vm.analyticsService.isInitialized.initialized = true;
            });
        }

        $scope.$watch(function() {
                return vm.warrant;
            },
            function(newValue) {
                vm.actionsList[2].disabled = vm.warrant.warrantStatus !== "Active";
            });
    }
})();{}