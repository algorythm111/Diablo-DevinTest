(function () {
    angular.module("admin.transactions").controller("adminTransactionsNewWarrantController", ctrlFn);

    ctrlFn.$inject = ["$state", "transactionSvc", "uiAlertsService", "validationService", "$scope"];

    function ctrlFn($state, transactionSvc, uiAlertsService, validationService, $scope) {
        var vm = this;
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.isInitialized.initialized = false;
        uiAlertsService.clearAlerts();
        vm.valSvc = validationService;
        vm.selectedSecurityOwners = [];
        vm.goToSelectUsers = function () {
            vm.selectingUsers = true;
            $state.go("Transactions.Warrants.NewWarrant.SelectOwner");
        }

        vm.goToCompleteDetails = function () {
            vm.selectingUsers = false;
            $state.go("Transactions.Warrants.NewWarrant.Details");
        }
        if (!angular.isDefined(vm.selectingUsers)) {
            vm.goToSelectUsers();
        }

        vm.validationContext = {
            newWarrantForm: true
        }

        vm.currentState = $state;

        vm.nextStep = function () {
            if (vm.currentState.includes("Transactions.Warrants.NewWarrant.SelectOwner")) {
                vm.selectingUsers = false;
                $state.go("Transactions.Warrants.NewWarrant.Details");
            } 
        }

        vm.previousStep = function () {
            if (vm.currentState.includes("Transactions.Warrants.NewWarrant.Details")) {
                vm.selectingUsers = true;
                $state.go("Transactions.Warrants.NewWarrant.SelectOwner");
            } 
        }

        vm.save = function () {
            var isValid = vm.validationContext.newWarrantForm;
            var alert;
            if (isValid && vm.selectedSecurityOwners.length !== 0) {
                vm.transactionSvc.isInitialized.initialized = false;
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.warrant.warrantStatus = "Active";
                vm.warrant.equityholder = vm.selectedSecurityOwners[0];
                var createPromise = vm.transactionSvc.createWarrant(vm.warrant);
                createPromise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    window.location.href = './Index#/Transactions/Warrants';
                });
                createPromise.catch(function(response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                createPromise.finally(function () {
                    vm.transactionSvc.isInitialized.initialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                if (vm.selectedSecurityOwners.length === 0) {
                    alert.message = "Please select a security owner to create warrant.";
                } else {
                    alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                }
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.exit = function() {
            $state.go("Transactions.Warrants.List");
        }

        vm.actionList = [
            {
                displayName: 'Save',
                action: vm.save
            },
            {
                displayName: 'Exit Without Saving',
                action: vm.exit
            }
        ];

        vm.columnDefs = [
            { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, name: 'NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, name: 'equityHolderCode' }
        ];


        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var promise = vm.transactionSvc.getSecurityOwners(pageNum, pageSize, asOfDate, filters, sort);
            return promise;
        }
        var securitiesOptionPromise = vm.transactionSvc.getSecurityList();
        securitiesOptionPromise.then(function (result) {
            vm.securities = result;
        });
        securitiesOptionPromise.catch(function() {
            var alert = {
                type: "danger",
                message: "There was an error getting securities list. Please try again."
            }
            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert(alert);
        });
        securitiesOptionPromise.finally(function () {
            vm.transactionSvc.isInitialized.initialized = true;
        });


        // validation
        $scope.$watch('newWarrantForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.newWarrantForm = value;
                vm.valSvc.setFormDirty($scope.newWarrantForm);
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.newWarrantForm);
        });
    }
})();