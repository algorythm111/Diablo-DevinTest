(function () {
    'use strict';

    angular.module("admin.status").controller("statusUploadDataModalController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$q", "$state", "$location", "$uibModal", "$confirm", "importlog"];
    function headerControlFunction($scope, statusGateway, $q, $state, $location, $uibModal, $confirm, importLog) {
        var me = this;
        me.gateway = statusGateway;
        me.importid = importLog.id;

        me.spinner = {
            active: true
        };

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Upload Status";

        // column definitions to be passed into the list page directive
        me.columnDefs = [];

        // Data load
        me.dataPager = function (pageSize, pageNum) {
            var promise = me.gateway.getImporterLogData(1419255, pageSize, pageNum); // me.importid
            return promise;
        }

        me.gateway.getImporterLogData(me.importid, 100, 1) // pagesize, pagenum
            .then(function (result) {
                me.headings = result.data.headings;
                me.errorColumns = result.data.errorColumns;
                me.dataRows = result.data.dataRows;
                for (var i = 0; me.errorColumns && i < me.errorColumns.length; i++) {
                    if (me.errorColumns[i].toUpperCase() === 'KEY') {
                        me.keyColumn = i;
                    }
                    else if (me.errorColumns[i].toUpperCase() === 'FIELD') {
                        me.fieldColumn = i;
                    }
                    else if (me.errorColumns[i].toUpperCase() === 'ERROR') {
                        me.errorColumn = i;
                    }
                }

                for (var i = 0; me.headings && i < me.headings.length; i++) {
                    me.columnDefs.push({
                        field: me.headings[i], displayName: me.headings[i], visible: true
                    });
                }

                me.initialized = true;
                me.spinner.active = false;
            }, function (err) {
                modalAlertService.clearAlerts();
                var alert = {
                    type: 'danger',
                    message: err.data && err.data.exceptionMessage
                        ? 'Unexpected exception from server: ' + err.data.exceptionMessage
                        : err.statusText
                            ? err.statusText
                            : 'Unexpected exception received from server'
                }
                modalAlertService.addNewAlert(alert);
                me.spin = false;
            });

        // must appear above action list due to hoisting issues
        me.delete = function () {
            var deletionIds = [];
            $scope.selectedImportLogs.forEach(function (item) {
                deletionIds.push(item.id);
            });
            if (deletionIds.length === 0) {
                return;
            }
            me.spinner.active = true;
            var promises = [];
            deletionIds.forEach(function (item) {
                var delPromise = me.gateway.deleteImportLogs(item);
                promises.push(delPromise);
            });
            $q.all(promises)
                .then(function () {
                    me.spinner.active = false;
                    $state.reload();
                });
        }

        me.showerrors = function () {
            if ($scope.selectedImportLogs.length != 1) {
                $confirm({ text: "Please select a single log entry for which to show errors.", title: "Error" }, { size: "sm" });
                return;
            }
            me.displayerrors($scope.selectedImportLogs[0]);
        }

        me.displaydata = function () {
            if ($scope.selectedImportLogs.length != 1) {
                $confirm({ text: "Please select a single upload log entry for which to display data.", title: "Error" },
                    { size: "sm" });
                return;
            }
            me.displayupload($scope.selectedImportLogs[0]);
        }

        me.displayerrors = function (row) {
            if (row.totalErrors === 0) {
                $uibModal.open({
                    templateUrl: noDataReportTemplate,
                    controller: 'statusUploadStatusNoDataReportController',
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
            } else {
                var modalInstance = $uibModal.open({
                    templateUrl: detailTemplate,
                    controller: 'statusUploadErrModalController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    scope: $scope,
                    // feed these into the controller
                    resolve: {
                        importlog: row
                    }
                });
                modalInstance.result.then(function (result) {
                    return;
                });
            }
        }

        me.displayupload = function (row) {
            var modalInstance = $uibModal.open({
                templateUrl: displayDataTemplate,
                controller: 'statusUploadDataModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                scope: $scope,
                // feed the import log into the controller
                resolve: {
                    importlog: row
                }
            });
            modalInstance.result.then(function (result) {
                return;
            });
        }

        me.refresh = function () {
            $state.reload();
        }

        me.actionList = [
            {
                displayName: 'Delete Selected',
                action: me.delete,
                safeForReadOnly: false
            },
            {
                displayName: "Refresh",
                action: me.refresh,
                safeForReadOnly: false
            },
            {
                displayName: "Show Errors",
                action: me.showerrors,
                safeForReadOnly: false
            },
            {
                displayName: "Display Data",
                action: me.displaydata,
                safeForReadOnly: false
            }];

        $scope.selectedImportLogs = [];

        // column definitions to be passed into the list page directive
        //me.columnDefs = [
        //    { field: 'startTime', displayName: 'START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
        //    { field: 'endTime', displayName: 'END TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
        //    {
        //        field: 'fileName', onClick: true, displayName: 'FILE NAME', visible: true, minWidth: 250, cellTemplate:
        //            '<div class="ui-grid-cell-contents"><span ng-class="{ \'certent-color\': row.entity.totalErrors > 0 }">{{row.entity.fileName}}</span></div>'
        //    },
        //    { field: 'source', displayName: 'SOURCE', visible: true },
        //    {
        //        field: 'errorTypes', onClick: true, displayName: 'ERROR TYPES', visible: true, cellClass: 'grid-align-center', cellTemplate:
        //            '<div class="ui-grid-cell-contents"><span ng-class="{ \'certent-color\': row.entity.errorTypes }">{{row.entity.errorTypes}}</span></div>'
        //    },
        //    { field: 'recordsReadFromFile', displayName: 'RECORDS READ FROM FILE', visible: true, type: 'number' },
        //    {
        //        field: 'loadingErrors', displayName: 'LOADING ERRORS', visible: true, type: 'number', cellTemplate:
        //            '<div class="ui-grid-cell-contents"><span ng-class="{ \'certent-color\': row.entity.loadingErrors > 0 }">{{row.entity.loadingErrors}}</span></div>'
        //    },
        //    { field: 'recordsProcessed', displayName: 'RECORDS PROCESSED', visible: true, type: 'number' },
        //    { field: 'recordsUploaded', displayName: 'RECORDS UPLOADED', visible: true, type: 'number' },
        //    { field: 'recordsRejected', displayName: 'RECORDS REJECTED', visible: true, type: 'number' },
        //    {
        //        field: 'totalErrors', onClick: true, displayName: 'TOTAL ERRORS', visible: true, type: 'number', cellTemplate:
        //            '<div class="ui-grid-cell-contents"><span ng-class="{ \'certent-color\': row.entity.totalErrors > 0 }">{{row.entity.totalErrors}}</span></div>'
        //    },
        //    { field: 'duration', displayName: 'DURATION', visible: true, minWidth: 250 }
        //];

        // this function will be called if any of the above columnDefs define onClick as true
        me.onclickColFunc = function (row, field) {
            if (field === 'fileName') {
                me.displayupload(row);
            }
            else if (field === 'errorTypes' || field === 'loadingErrors' || field === 'totalErrors') {
                me.displayerrors(row);
            }
        }

        // transforms the list page data after it has been received by the list page directive
        //me.dataTransformer = function (origData) {
        //    var newData = [];
        //    origData.forEach(function (item) {
        //        if (item.startTime) {
        //            item.startTime = item.startTime;
        //        }
        //        if (item.endTime) {
        //            item.endTime = item.endTime;
        //        }
        //        var convertedDuration = "";
        //        var portions = item.duration.split(":");
        //        if (portions[0] !== "00") {
        //            convertedDuration = Number(portions[0]) + " hrs & ";
        //        }
        //        // totango tracking
        //        if (useTotango && item.fileName && item.endTime) {
        //            var fileUpperName = item.fileName.toUpperCase();
        //            var today = new Date();
        //            var fileEndTime = new Date(item.endTime);
        //            if (today.getMonth() === fileEndTime.getMonth() && today.getDay() === fileEndTime.getDay() && today.getFullYear() === fileEndTime.getFullYear()) {
        //                if ((fileUpperName.indexOf("NEWAWARDS") > -1 || fileUpperName.indexOf("NEWRSAWARDS") > -1) && fileUpperName.indexOf(".TXT") > -1) {
        //                    totango.track("New Grant - Importer", totangoModules.grant);
        //                } else if (fileUpperName.indexOf("NEWPARTS") > -1 && fileUpperName.indexOf(".TXT") > -1) {
        //                    totango.track("Add Participant - Importer", totangoModules.participant);
        //                } else if (fileUpperName.indexOf("TERMINATIONS") > -1 && fileUpperName.indexOf(".TXT") > -1) {
        //                    totango.track("Process Termination - Importer", totangoModules.participant);
        //                }
        //            }
        //        }
        //        convertedDuration += Number(portions[1]) + " mins & ";
        //        convertedDuration += Number(portions[2]) + " secs";
        //        item.duration = convertedDuration;
        //        newData.push(item);
        //    });
        //    return newData;
        //}

        // Data load
        //me.dataPager = function (pageSize, pageNum) {
        //    var promise = me.gateway.getImporterLogs(pageSize, pageNum);
        //    return promise;
        //}

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.uploaderrordetail.html";
        var noDataReportTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.uploadStatusNoDataReport.html";
        var displayDataTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.uploadDisplayData.html";
    }

})();