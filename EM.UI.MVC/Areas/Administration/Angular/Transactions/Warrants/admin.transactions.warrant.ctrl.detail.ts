(function () {

    angular.module("admin.transactions").controller("adminTransactionsWarrantDetailController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$stateParams", "uiAlertsService", "$scope", "validationService", "$state", "$uibModal", "$localStorage"];

    function ctrlFn(transactionSvc, $stateParams, uiAlertsService, $scope, validationService, $state, $uibModal, $localStorage) {
        var vm = this;
        vm.loadingTransaction =
            vm.transactionSvc = transactionSvc;
        vm.valSvc = validationService;
        vm.warrantId = Number($stateParams.id);
        vm.warrant = {};
        uiAlertsService.clearAlerts();

        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        vm.isComponentMasked = function (key) {
            return this.maskingRestrictions.includes(key);
        }

        vm.validationContext = {
            warrantDetailForm: true
        }

        vm.warrantDetail = { open: true };
        vm.equityHolderDetail = { open: true };
        vm.contactInfoDetail = { open: true };
        if (vm.warrantId) {
            loadData();
        }

        vm.save = function () {
            vm.persistWarrant(false);
        }

        vm.saveAndExit = function () {
            vm.persistWarrant(true);
        }

        vm.exercise = function () {
            if (vm.warrant.warrantStatus !== "Active") {
                var alert = {
                    type: "danger",
                    message: "Cannot exercise a cancelled warrant."
                };
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
            } else {

                var modalInstance = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.exercise.html",
                    controller: [
                        "$uibModalInstance", "warrant", function ($uibModalInstance, warrant) {
                            var vm = this;
                            vm.exerciseDate = null;
                            vm.warrant = warrant;

                            vm.ok = function () {
                                if (vm.exerciseDate) {
                                    $uibModalInstance.close(vm.exerciseDate);

                                }
                            }

                            vm.cancel = function () {
                                $uibModalInstance.dismiss('cancel');
                            }
                        }
                    ],
                    resolve: {
                        warrant: function () {
                            return vm.warrant;
                        }
                    },
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
                modalInstance.result.then(function (exerciseDate) {
                    vm.transactionSvc.isInitialized.initialized = false;
                    vm.warrant.exerciseDate = new Date(exerciseDate);
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();
                    var promise = vm.transactionSvc.exerciseWarrant(vm.warrant, vm.warrantId);
                    promise.then(function () {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        loadData();
                    });
                    promise.catch(function (response) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(response);
                    });
                    promise.finally(function () {
                        vm.transactionSvc.isInitialized.initialized = true;
                    });
                });
            }
        }

        vm.exit = function () {
            $state.go("Transactions.Warrants.List");
        }

        vm.persistWarrant = function (shouldExit) {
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
                vm.transactionSvc.isInitialized.initialized = false;
                var savePromise = vm.transactionSvc.saveWarrant(vm.warrant, vm.warrantId);
                savePromise.then(function () {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    if (shouldExit) {
                        vm.exit();
                    }
                });
                savePromise.catch(function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                savePromise.finally(function () {
                    vm.transactionSvc.isInitialized.initialized = true;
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
            {
                displayName: "Exercise Warrant",
                action: vm.exercise,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];
        var securitiesOptionPromise = vm.transactionSvc.getSecurityList();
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
            vm.transactionSvc.isInitialized.initialized = true;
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

            vm.transactionSvc.isInitialized.initialized = false;
            var dataPromise = vm.transactionSvc.getWarrant(vm.warrantId);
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
                if (response.status == 401)
                {
                    vm.exit();
                }
                else
                    uiAlertsService.createErrorAlert(response);
            });
            dataPromise.finally(function () {
                vm.transactionSvc.isInitialized.initialized = true;
            });
        }

        $scope.$watch(function () {
            return vm.warrant;
        },
            function (newValue) {
                vm.actionsList[2].disabled = vm.warrant.warrantStatus !== "Active";
            });
    }
})(); { }