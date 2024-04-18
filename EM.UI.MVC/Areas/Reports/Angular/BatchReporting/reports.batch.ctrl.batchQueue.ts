(function () {
    angular.module("reports.batch").controller("batchQueueCtrl", ctrlFn);

    ctrlFn.$inject = ["batchReportSvc", "batchReportGatewaySvc", "$scope", "$q", "$state", "deleteService", "uiAlertsService", "downloadFileSvc"];

    function ctrlFn(batchReportSvc, batchReportGatewaySvc, $scope, $q, $state, deleteService, uiAlertsService, downloadFileSvc) {
        var vm = this;
        uiAlertsService.clearAlerts();
        vm.downloadFileSvc = downloadFileSvc;
        vm.batchReportSvc = batchReportSvc;
        vm.batchReportSvc.isInitialized.initialized = false;

        vm.gateway = batchReportGatewaySvc;
        vm.pageName = "Batch  Queue";
        $scope.selectedRows = { rows: [] };
       
        vm.columnDefs = [
            { field: "jobBRSID", displayName: "JOB NUMBER", visible: true, enableColumnMenu: false },
            { field: "requestor", displayName: "REQUESTOR", visible: true, enableColumnMenu: false },
            { field: "reportName", displayName: "REPORT NAME", visible: true, enableColumnMenu: false },
            { field: "reportDateRange", displayName: "REPORT DATE RANGE", visible: true, enableColumnMenu: false },
            { field: "dateTimeReportSubmitted", displayName: "DATE TIME REPORT SUBMITTED", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: "dateTimeReportStarted", displayName: "DATE TIME REPORT STARTED", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: "jobStatus", displayName: "STATUS", visible: true, enableColumnMenu: false },
            { field: "totalRunTime", displayName: "TOTAL RUN TIME (min)", visible: true, enableColumnMenu: false },
            { field: "recordsProcessed", displayName: "Number of Records (Rows)", visible: true, enableColumnMenu: false },
            {
                field: "downloadFile", displayName: "DOWNLOAD FILE", visible: true, enableColumnMenu: false, cellTemplate:
                    "<div>" +
                        "<i class=\"glyphicon glyphicon-picture\" ng-if=\"row.entity.pdfExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 1); $event.stopPropagation();\" title=\"Pdf\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th\" ng-if=\"row.entity.csvExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 2); $event.stopPropagation();\" title=\"Csv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th\" ng-if=\"row.entity.csvZipExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 8); $event.stopPropagation();\" title=\"Csv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th-large\" ng-if=\"row.entity.ccsvExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 6); $event.stopPropagation();\" title=\"Ccsv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th-large\" ng-if=\"row.entity.ccsvZipExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 10); $event.stopPropagation();\" title=\"Ccsv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-cloud\" ng-if=\"row.entity.htmlExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 3); $event.stopPropagation();\" title=\"Html\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-file\" ng-if=\"row.entity.xlsExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 4); $event.stopPropagation();\" title=\"Xlsx\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-file\" ng-if=\"row.entity.xxlsExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 7); $event.stopPropagation();\" title=\"Xxlsx\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-align-justify\" ng-if=\"row.entity.txtExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 5); $event.stopPropagation();\" title=\"Txt\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-align-justify\" ng-if=\"row.entity.txtZipExists\" ng-click=\"grid.appScope.downloadFile(row.entity.jobId, 9); $event.stopPropagation();\" title=\"Txt\"></i>" +
                   "</div>"
            },
            {
                field: "deleteFile", displayName: "DELETE FILE", visible: true, enableColumnMenu: false, cellTemplate:
                    "<div>" +
                        "<i class=\"glyphicon glyphicon-picture\" ng-if=\"row.entity.pdfExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 1)\" title=\"Pdf\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th\" ng-if=\"row.entity.csvExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 2)\" title=\"Csv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th\" ng-if=\"row.entity.csvZipExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 8)\" title=\"Csv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th-large\" ng-if=\"row.entity.ccsvExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 6)\" title=\"Ccsv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-th-large\" ng-if=\"row.entity.ccsvZipExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 10)\" title=\"Ccsv\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-cloud\" ng-if=\"row.entity.htmlExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 3)\" title=\"Html\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-file\" ng-if=\"row.entity.xlsExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 4)\" title=\"Xlsx\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-file\" ng-if=\"row.entity.xxlsExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 7)\" title=\"Xxlsx\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-align-justify\" ng-if=\"row.entity.txtExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 5)\" title=\"Txt\">&nbsp;</i>" +
                        "<i class=\"glyphicon glyphicon-align-justify\" ng-if=\"row.entity.txtZipExists\" ng-click=\"grid.appScope.deleteFile(row.entity, 9)\" title=\"Txt\"></i>" +
                    "</div>"
            }
        ];

        vm.gridScopeObjects = {
            downloadFile: function (jobId, type) {
                vm.batchReportSvc.isInitialized.initialized = false;
                var promise = vm.batchReportSvc.downloadFile(jobId, type);
                promise.then(function(data) {
                    var headers = data.headers;
                    var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                    var contentType = headers["content-type"];

                    vm.downloadFileSvc.downloadFile(data.data, fileName, contentType);
                    vm.batchReportSvc.isInitialized.initialized = true;
                });
            },
            deleteFile: function (entity, type) {
                vm.batchReportSvc.isInitialized.initialized = false;
                var jobId = entity.jobId;
                var promise = vm.batchReportSvc.deleteFile(jobId, type);
                promise.then(function (response) {

                    vm.batchReportSvc.isInitialized.initialized = true;
                    if (type === 1)
                        entity.pdfExists = false;
                    else if (type === 2)
                        entity.csvExists = false;
                    else if (type === 3)
                        entity.htmlExists = false;
                    else if (type === 4)
                        entity.xlsExists = false;
                    else if (type === 5)
                        entity.txtExists = false;
                    else if (type === 6)
                        entity.ccsvExists = false;
                    else if (type === 7)
                        entity.xxlsExists = false;
                    else if (type === 8)
                        entity.csvZipExists = false;
                    else if (type === 9)
                        entity.txtZipExists = false;
                    else if (type === 10)
                        entity.ccsvZipExists = false;
                    if (!entity.pdfExists
                        && !entity.csvExists
                        && !entity.ccsvExists
                        && !entity.htmlExists
                        && !entity.xlsExists
                        && !entity.txtExists
                        && !entity.xxlsExists
                        && !entity.csvZipExists
                        && !entity.ccsvZipExists
                        && !entity.txtZipExists) {
                        entity.jobStatus = "D";
                    }

                });
            }
        };

        vm.batchReportSvc.isInitialized.initialized = true;
        
        vm.reloadData = function () {
            vm.batchReportSvc.isInitialized.initialized = false;
            var dataPromise = vm.batchReportSvc.getBatchQueue();
            vm.datasourcePromise = dataPromise;
        }

        vm.refreshList = function () { };

        vm.deleteSelected = function () {
            deleteService.confirmAndDelete(
                "Deleting a report job is permanent and cannot be undone.  Continue?",
                "sm",
                $scope.selectedRows.rows,
                "batch jobs",
                vm,
                vm.batchReportSvc.isInitialized.initialized,
                uiAlertsService,
                vm.batchReportSvc.deleteBatchReportJob,
                ["jobId"]);
        };

        vm.actionList = [
           {
               displayName: "REFRESH",
               action: vm.reloadData
           },
           {
               displayName: "DELETE SELECTED",
               action: vm.deleteSelected,
               safeForReadOnly: false
           }
        ];

        vm.dataPager = function (pageSize, pageNum) {

            var deferredValue = $q.defer();

            var promise = vm.batchReportSvc.getBatchQueue(pageSize, pageNum);

            promise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        $scope.$watch('selectedRows.rows',
            function() {
                var action;
                if ($scope.selectedRows.rows.length === 0) {
                    action = _.where(vm.actionList,
                    {
                        displayName: 'DELETE SELECTED'
                    });
                    if (action && action.length === 1) action[0].disabled = true;
                } else {
                    action = _.where(vm.actionList,
                    {
                        displayName: 'DELETE SELECTED'
                    });
                    if (action && action.length === 1) action[0].disabled = false;
                }
            });
    }

})();