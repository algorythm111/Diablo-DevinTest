(function () {
    angular.module('reports.batch').controller('batchAdminCtrl', ctrlFn);
    
    ctrlFn.$inject = ['batchReportSvc', 'batchReportGatewaySvc', '$scope', '$state', 'deleteService', 'uiAlertsService', '$uibModal'];

    function ctrlFn(batchReportSvc, batchReportGatewaySvc, $scope, $state, deleteService, uiAlertsService, $uibModal) {
        var me = this;
        uiAlertsService.clearAlerts();
        me.batchReportSvc = batchReportSvc;
        
        me.gateway = batchReportGatewaySvc;

        $scope.selectedRows = { rows: [] };
        me.selectedBatchReports = [];
        me.pageName = "Batch Administration";
        
        me.viewDetail = function (rowEntity) {
            me.batchReportSvc.batchReport = {};
            me.batchReportSvc.isInitialized.initialized = false;

            $state.go("Admin.Details", { id: rowEntity.id });
        }

        me.columnDefs = [
            { field: 'companyName', displayName: 'COMPANY', visible: true, enableColumnMenu: false },
            { field: 'batchName', displayName: 'BATCH NAME', visible: true, enableColumnMenu: false },
            { field: 'destinationFolder', displayName: 'DESTINATION FOLDER', visible: true, enableColumnMenu: false },
            { field: 'schedule.scheduleStatus', displayName: 'SCHEDULE STATUS', visible: true, enableColumnMenu: false },
            { field: 'schedule.scheduleFrequency', displayName: 'SCHEDULE FREQUENCY', visible: true, enableColumnMenu: false },
            { field: 'schedule.scheduleNextRuntime', displayName: 'NEXT RUNTIME', visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];
        
        var dataPromise = me.batchReportSvc.getBatchReportsList();
        me.datasourcePromise = dataPromise;
        me.datasourcePromise.then(function (response) {
            me.batchReportSvc.isInitialized.initialized = true;
        });

       
        me.newBatchReport = function () {
            me.batchReportSvc.batchReport = {};
            me.batchReportSvc.isInitialized.initialized = false;
            $state.go("Admin.Details", { id: 0 });
        }

        me.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                'Deleting a report batch is permanent and cannot be undone. All report details associated with the report batch will also be permanently deleted.  Continue?',
                'sm',
                $scope.selectedRows.rows,
                'batch(es)',
                me,
                me.batchReportSvc.isInitialized.initialized,
                uiAlertsService,
                me.batchReportSvc.deleteBatchReport);
        };


        me.submitBatch = function () {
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

        me.scheduleBatch = function () {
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
                    me.reloadData();
            });
        }

        me.copyThisBatch = function () {
           
        }

        $scope.$watch('selectedRows.rows', function () {
            me.actionList.forEach(function (item) {
                if (item.displayName === "SCHEDULE BATCH"
                    || item.displayName === "SUBMIT BATCH"
                    || item.displayName === "CLONE BATCH")
                    item.disabled = $scope.selectedRows.rows.length !== 1;
                if (item.displayName === "DELETE SELECTED")
                    item.disabled = $scope.selectedRows.rows.length === 0;
            });
        });

        me.reloadData = function () {
            me.batchReportSvc.isInitialized.initialized = false;
            var dataPromise = me.batchReportSvc.getBatchReportsList();
            me.datasourcePromise = dataPromise;
            me.datasourcePromise.then(function (response) {
                $scope.selectedRows.rows = [];
                me.batchReportSvc.isInitialized.initialized = true;
            });
        }

        me.actionList = [
            {
                displayName: 'New Batch',
                action: me.newBatchReport,
                disabled: false
            },
            {
                displayName: 'Schedule Batch',
                action: me.scheduleBatch,
                disabled: true
            },
            {
                displayName: 'Submit Batch',
                action: me.submitBatch,
                disabled: true
            },
            {
                displayName: 'Clone Batch',
                action: me.copyThisBatch,
                disabled: true
            },
            {
                displayName: 'Delete Selected',
                action: me.deleteSelected,
                disabled: true
            }
        ];

    }
})();