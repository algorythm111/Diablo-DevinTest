(function () {
    angular.module('reports.batch').controller('batchAdminCtrl', ctrlFn);
    
    ctrlFn.$inject = ['batchReportSvc', 'batchReportGatewaySvc', '$scope', '$state', 'deleteService', 'uiAlertsService', '$uibModal', "isReadOnly"];

    function ctrlFn(batchReportSvc, batchReportGatewaySvc, $scope, $state, deleteService, uiAlertsService, $uibModal, isReadOnly) {
        var vm = this;
        uiAlertsService.clearAlerts();
        vm.batchReportSvc = batchReportSvc;
        
        vm.gateway = batchReportGatewaySvc;

        $scope.selectedRows = { rows: [] };
        vm.selectedBatchReports = [];
        vm.pageName = "Batch Administration";
        
        vm.viewDetail = function (rowEntity) {
            vm.batchReportSvc.batchReport = {};
            vm.batchReportSvc.isInitialized.initialized = false;

            $state.go("Admin.Details", { id: rowEntity.id });
        }

        vm.columnDefs = [
            { field: 'companyName', displayName: 'COMPANY', visible: true, enableColumnMenu: false },
            { field: 'batchName', displayName: 'BATCH NAME', visible: true, enableColumnMenu: false },
            { field: 'destinationFolder', displayName: 'DESTINATION FOLDER', visible: true, enableColumnMenu: false },
            { field: 'schedule.scheduleStatus', displayName: 'SCHEDULE STATUS', visible: true, enableColumnMenu: false },
            { field: 'schedule.scheduleFrequency', displayName: 'SCHEDULE FREQUENCY', visible: true, enableColumnMenu: false },
            { field: 'schedule.scheduleNextRuntime', displayName: 'NEXT RUNTIME', visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];
        
        var dataPromise = vm.batchReportSvc.getBatchReportsList();
        vm.datasourcePromise = dataPromise;
        vm.datasourcePromise.then(function (response) {
            vm.batchReportSvc.isInitialized.initialized = true;
        });

       
        vm.newBatchReport = function () {
            vm.batchReportSvc.batchReport = {};
            vm.batchReportSvc.isInitialized.initialized = false;
            $state.go("Admin.Details", { id: 0 });
        }

        vm.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                'Deleting a report batch is permanent and cannot be undone. All report details associated with the report batch will also be permanently deleted.  Continue?',
                'sm',
                $scope.selectedRows.rows,
                'batch(es)',
                vm,
                vm.batchReportSvc.isInitialized.initialized,
                uiAlertsService,
                vm.batchReportSvc.deleteBatchReport);
        };


        vm.submitBatch = function () {
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Reports/Angular/BatchReporting/reports.batch.modal.batchSubmit.html',
                controller: 'batchSubmitCtrl',
                controllerAs: 'ctrl',
                size: 'medium',
                resolve: {
                    selectedBatch: function () { return $scope.selectedRows.rows[0]; },
                }
            });
        }

        vm.scheduleBatch = function () {
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Reports/Angular/BatchReporting/reports.batch.modal.batchSchedule.html',
                controller: 'batchScheduleCtrl',
                controllerAs: 'ctrl',
                size: 'medium',
                resolve: {
                    selectedBatch: function () { return $scope.selectedRows.rows[0]; },
                }
            });

            modalInstance.result.then(function () {
                    vm.reloadData();
            });
        }

        vm.copyThisBatch = function() {
            uiAlertsService.clearAlerts();
            uiAlertsService.addInfo("Creating a copy of batch report...");

            var selectedBatchId = $scope.selectedRows.rows[0].id;
            var promise = batchReportSvc.copyBatchReport(selectedBatchId);

            promise.then(function() {
                uiAlertsService.clearAlerts();
                uiAlertsService.addSuccess("Batch copy created successfully.");
                vm.reloadData();
            }).catch(function() {
                uiAlertsService.clearAlerts();
                uiAlertsService.addDanger("Error creating batch copy.");
            });
        }

        $scope.$watch('selectedRows.rows', function () {
            vm.actionList.forEach(function (item) {
                if (item.displayName === "SCHEDULE BATCH"
                    || item.displayName === "SUBMIT BATCH"
                    || item.displayName === "CLONE BATCH")
                    item.disabled = $scope.selectedRows.rows.length !== 1;
                if (item.displayName === "DELETE SELECTED")
                    item.disabled = $scope.selectedRows.rows.length === 0;
            });
        });

        vm.reloadData = function () {
            vm.batchReportSvc.isInitialized.initialized = false;
            var dataPromise = vm.batchReportSvc.getBatchReportsList();
            vm.datasourcePromise = dataPromise;
            vm.datasourcePromise.then(function (response) {
                $scope.selectedRows.rows = [];
                vm.batchReportSvc.isInitialized.initialized = true;
            });
        }

        vm.actionList = [
            {
                displayName: 'New Batch',
                action: vm.newBatchReport,
                disabled: false
            },
            {
                displayName: 'Schedule Batch',
                action: vm.scheduleBatch,
                disabled: true
            },
            {
                displayName: 'Submit Batch',
                action: vm.submitBatch,
                disabled: true
            },
            {
                displayName: 'Clone Batch',
                action: vm.copyThisBatch,
                disabled: true
            },
            {
                displayName: 'Delete Selected',
                action: vm.deleteSelected,
                disabled: true
            }
        ];

    }
})();