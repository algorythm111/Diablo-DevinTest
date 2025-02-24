(function () {
    'use strict';

    angular.module("admin.status").controller("ImportStatusController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$q", "$state", "$location", "$uibModal", "$confirm", "uiAlertsService"];
    function headerControlFunction($scope, statusGateway, $q, $state, $location, $uibModal, $confirm, uiAlertsService) {
        var me = this;
        me.gateway = statusGateway;

        me.spinner = {
            active: true
        };

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Import Status";

        // enable refresh button
        me.enableReloadButton = true;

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

        me.importFile = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: importFileTemplate,
                controller: 'StatusCustomImportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                resolve: {
                }
            });

            modalInstance.result.then(function (fileInfo: settings.utilities.ImportFileInfo) {
                uiAlertsService.addNewAlert({ type: "info", message: "Submitting Import File..." });

                var importPromise = me.gateway.customImport(fileInfo);

                importPromise.then(function () {
                    uiAlertsService.clearAlerts();
                    me.refresh();
                }).catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                return;
            });
        }

        me.manageAutomatedImports = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: manageAutomatedImportsTemplate,
                controller: 'CustomImportConnectorCompanyFileController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                resolve: {
                }
            });

            modalInstance.result.then(function (result: ISaveResult) {
                if (result.successful) {
                    uiAlertsService.addNewAlert({ type: "success", message: "Template name has been saved successfully" });
                }
                else {
                    uiAlertsService.addNewAlert({ type: "danger", message: result.errors[0] });
                }
                return;
            });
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
                displayName: 'Import File',
                action: me.importFile,
                safeForReadOnly: false,
            },
            {
                displayName: 'Manage Automated Imports',
                action: me.manageAutomatedImports,
                safeForReadOnly: false,
            },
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
                safeForReadOnly: false,
                disabled: () => $scope.selectedImportLogs?.length !== 1 || $scope.selectedImportLogs[0]?.isCustomImportFile === true,
            },
            {
                displayName: "Display Data",
                action: me.displaydata,
                safeForReadOnly: false,
                disabled: () => $scope.selectedImportLogs?.length !== 1 || $scope.selectedImportLogs[0]?.isCustomImportFile === true,
            }];

        $scope.selectedImportLogs = [];

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'startTime', displayName: 'START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'endTime', displayName: 'END TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            {
                field: 'fileName', onClick: true, displayName: 'FILE NAME', visible: true, minWidth: 250, cellTemplate:
                    '<div class="ui-grid-cell-contents" ng-class="row.entity.recordsReadFromFile != row.entity.recordsUploaded ? \'certent-color\' : \'cursor-default\'"><span>{{row.entity.fileName}}</span></div>'
            },
            {
                field: 'fileType', displayName: 'FILE TYPE', visible: true, minWidth: 250
            },
            { field: 'status', displayName: 'Status', visible: true, minWidth: 250 },
            {
                field: 'errorTypes', onClick: true, displayName: 'ERROR TYPES', visible: true, cellClass: 'grid-align-center', cellTemplate:
                    '<div class="ui-grid-cell-contents" ng-class="row.entity.recordsReadFromFile != row.entity.recordsUploaded ? \'certent-color\' : \'cursor-default\'"><span>{{row.entity.errorTypes}}</span></div>'
            },
            { field: 'recordsReadFromFile', displayName: 'RECORDS READ FROM FILE', visible: true, type: 'number' },
            {
                field: 'loadingErrors', onClick: true, displayName: 'LOADING ERRORS', visible: true, type: 'number', cellTemplate:
                    '<div class="ui-grid-cell-contents" ng-class="row.entity.recordsReadFromFile != row.entity.recordsUploaded ? \'certent-color\' : \'cursor-default\'"><span>{{row.entity.loadingErrors}}</span></div>'
            },
            { field: 'recordsProcessed', displayName: 'RECORDS PROCESSED', visible: true, type: 'number' },
            { field: 'recordsUploaded', displayName: 'RECORDS UPLOADED', visible: true, type: 'number' },
            { field: 'recordsRejected', displayName: 'RECORDS REJECTED', visible: true, type: 'number' },
            {
                field: 'totalErrors', onClick: true, displayName: 'TOTAL ERRORS', visible: true, type: 'number', cellTemplate:
                    '<div class="ui-grid-cell-contents" ng-class="row.entity.recordsReadFromFile != row.entity.recordsUploaded ? \'certent-color\' : \'cursor-default\'"><span>{{row.entity.totalErrors}}</span></div>'
            },
            { field: 'duration', displayName: 'DURATION', visible: true, minWidth: 250 },
            { field: 'uploadedBy', displayName: 'UPLOADED BY', visible: true, minWidth: 250 }
        ];

        // this function will be called if any of the above columnDefs define onClick as true
        me.onclickColFunc = function (row, field) {
            var hasErrors = (field === 'errorTypes' || field === 'loadingErrors' || field === 'totalErrors');
            if (row.isCustomImportFile && (field === 'fileName' || hasErrors)) {
                me.showErrorRows(row);
            } else {
                if (field === 'fileName') {
                    me.displayupload(row);
                }
                else if (hasErrors) {
                    me.displayerrors(row);
                }
            }
        }

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                if (item.startTime) {
                    item.startTime = item.startTime;
                }
                if (item.endTime) {
                    item.endTime = item.endTime;
                }
                var convertedDuration = "";
                var portions = item.duration.split(":");
                if (portions[0] !== "00") {
                    convertedDuration = Number(portions[0]) + " hrs & ";
                }
                // totango tracking
                if (useTotango && item.fileName && item.endTime) {
                    var fileUpperName = item.fileName.toUpperCase();
                    var today = new Date();
                    var fileEndTime = new Date(item.endTime);
                    if (today.getMonth() === fileEndTime.getMonth() && today.getDay() === fileEndTime.getDay() && today.getFullYear() === fileEndTime.getFullYear()) {
                        if ((fileUpperName.indexOf("NEWAWARDS") > -1 || fileUpperName.indexOf("NEWRSAWARDS") > -1) && fileUpperName.indexOf(".TXT") > -1) {
                            totango.track("New Grant - Importer", totangoModules.grant);
                        } else if (fileUpperName.indexOf("NEWPARTS") > -1 && fileUpperName.indexOf(".TXT") > -1) {
                            totango.track("Add Participant - Importer", totangoModules.participant);
                        } else if (fileUpperName.indexOf("TERMINATIONS") > -1 && fileUpperName.indexOf(".TXT") > -1) {
                            totango.track("Process Termination - Importer", totangoModules.participant);
                        }
                    }
                }
                convertedDuration += Number(portions[1]) + " mins & ";
                convertedDuration += Number(portions[2]) + " secs";
                item.duration = convertedDuration;
                newData.push(item);
            });
            return newData;
        }

        me.showErrorRows = function (row) {
            if (row.recordsReadFromFile == row.recordsUploaded) {
                return;
            }
            me.spinner.active = true;
            me.gateway.checkActiveEditTransfer(row.id).then(function (result) {
                uiAlertsService.clearAlerts();
                me.spinner.active = false;

                if (!result.data.value) {
                    var modalInstance = $uibModal.open({
                        templateUrl: errorRowTemplate,
                        controller: 'StatusIssuerRowErrModalController',
                        controllerAs: 'ctrl',
                        size: 'bulk-edit',
                        backdrop: 'static',
                        keyboard: false,
                        scope: $scope,
                        // feed these into the controller
                        resolve: {
                            issuerlog: row
                        }
                    });
                    modalInstance.result.then(function (result) {
                        if (result) {
                            uiAlertsService.success('Reimport request has been submitted');
                            me.refresh();
                        }
                    });
                }
                else {
                    uiAlertsService.createErrorAlert('Data processing is in progress');
                }
            }).catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        // Data load
        me.dataPager = function (pageSize, pageNum) {
            var promise = me.gateway.getAllImporterLogs(pageSize, pageNum);
            return promise;
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.uploaderrordetail.html";
        var noDataReportTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.uploadStatusNoDataReport.html";
        var displayDataTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.uploadDisplayData.html";
        var errorRowTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.issuerrowerrordetail.html";
        var importFileTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.customimport.html";
        var manageAutomatedImportsTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.ctrl.modal.manageconnectorcompanyfiles.html";
    }

})();