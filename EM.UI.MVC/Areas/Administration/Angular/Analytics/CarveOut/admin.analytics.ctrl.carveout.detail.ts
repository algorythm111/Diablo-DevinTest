namespace admin.analytics {
    (function () {

        angular.module("admin.analytics").controller("adminAnalyticsCarveOutDetailController", ctrlFn);

        ctrlFn.$inject = ["analyticsSvc", "$stateParams", "uiAlertsService", "$scope", "validationService", "$state", "$uibModal", "$localStorage"];

        function ctrlFn(analyticsSvc, $stateParams, uiAlertsService, $scope, validationService, $state, $uibModal, $localStorage) {
            var vm = this;
            vm.analyticsSvc = analyticsSvc;
            vm.carveOutId = Number($stateParams.id);
            vm.isNew = !vm.carveOutId;
            vm.carveOut = {};
            vm.analyticsSvc.isInitialized.initialized = true;
            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
            vm.YNValues = [{ value: true, label: 'Yes' }, { value: false, label: 'No' }];

            // column definitions to be passed into the list page directive
            vm.columnDefs = [
                { field: 'startEquity', displayName: 'START EQUITY', type: 'number' },
                { field: 'endEquity', displayName: 'END EQUITY', type: 'number' },
                { field: 'range', displayName: 'RANGE', type: 'number' },
            ];

            uiAlertsService.clearAlerts();
            if (vm.carveOutId) {
                loadData();
            }

            vm.save = function () {
                vm.persistCarveOut(false);
            }

            vm.saveAndExit = function () {
                vm.persistCarveOut(true);
            }

            vm.exit = function () {
                window.location.href = "/em/Administration/Analytics/Index#/ManagementCarveOut";
            }

            vm.persistCarveOut = function (shouldExit) {
                if (shouldExit) vm.exit();
            }

            vm.createEquity = function () {
                console.log('createEquity');
            }

            vm.deleteSelectedEquities = function () {
                console.log('deleteEquity');
            }

            vm.actions = [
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
                    displayName: "Exit without Saving",
                    action: vm.exit
                },
            ];

            function loadData() {

                vm.analyticsSvc.isInitialized.initialized = false;
                var dataPromise = vm.analyticsSvc.getCarveOut(vm.carveOutId);
                dataPromise.then(function (result) {
                    vm.carveOut = result;
                });
                dataPromise.catch(function (response) {
                    uiAlertsService.createErrorAlert(response);
                });
                dataPromise.finally(function () {
                    vm.analyticsSvc.isInitialized.initialized = true;
                });
            }
        }
    })(); { }
}
