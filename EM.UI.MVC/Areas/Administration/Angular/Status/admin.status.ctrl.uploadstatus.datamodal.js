(function() {
    'use strict';
    angular.module("admin.status").controller("statusUploadDataModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "modalAlertService", "$q", "$uibModalInstance", "importlog"];
    function modalCtrl(statusGateway, modalAlertService, $q, $uibModalInstance, importlog) {
        var me = this;
        me.statusGateway = statusGateway;
        modalAlertService.clearAlerts();
        me.importid = importlog.id;
        me.spin = true;
        me.initialized = false;
        me.headings = [];
        me.dataRows = [];
        me.keyColumn = 0;
        me.fieldColumn = 0;
        me.errorColumn = 0;
        me.currentPage = 1;
        me.pageSize = 100;
        me.totalRows = 0;
        me.fetchingData = true;

        var promises = [];
        var dataPromise = getPage(me.importid, me.currentPage, me.pageSize);
        promises.push(dataPromise);

        dataPromise.then(function(result) {
            me.fetchingData = false;
            me.headings = result.data.headings;
            me.errorColumns = result.data.errorColumns;
            me.dataRows = result.data.dataRows;
            me.totalRows = result.totalResults;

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
            me.initialized = true;
        }, function(err) {
            modalAlertService.clearAlerts();
            var alert = {
                type: 'danger',
                message: err.data && err.data.exceptionMessage
                    ? 'Unexpected exception from server: ' + err.data.exceptionMessage
                    : err.statusText
                        ? err.statusText
                        : 'Unexpected exception received from server'
            };
            modalAlertService.addNewAlert(alert);
            me.spin = false;
        });

        $q.all(promises)
            .then(function(values) {
                me.spin = false;
            });

        me.selectError = function(row) {
            var error = row.errors[0][me.errorColumn];
            for (var i = 0; i < row.errors.length; i++) {
                if (row.errors[i][me.fieldColumn] === row.selectedField) {
                    error = row.errors[i][me.errorColumn];
                    break;
                }
                // Account for a null fieldColumn. On an oracle error, there is an error msg but no field column.
                else if (!row.selectedField && !row.errors[i][me.fieldColumn]) {
                    error = row.errors[i][me.errorColumn];
                    break;
                }
            }
            return error;
        };

        me.ok = function() {
            $uibModalInstance.close(null);
        };

        me.getExportData = function() {
            var exportData = [];
            me.dataRows.forEach(function(row) {
                var exportItem = {};
                me.headings.forEach(function(col, index) {
                    exportItem[col] = row.values[index];
                });
                me.errorColumns.forEach(function(col, index) {
                    exportItem[col] = row.errors.length ? row.errors[0][index] : '';
                });
                exportData.push(exportItem);

                if (row.errors.length > 1) {
                    row.errors.forEach(function(err, index) {
                        if (index > 0) {
                            var exportAdditionalError = {};
                            me.headings.forEach(function(col, index) {
                                exportAdditionalError[col] = row.values[index];
                            });
                            me.errorColumns.forEach(function(col, index2) {
                                exportAdditionalError[col] = err[index2];
                            });
                            exportData.push(exportAdditionalError);
                        }
                    });
                }
            });
            return exportData;
        };

        me.getExportHeader = function() {
            var columns = me.headings.concat(me.errorColumns);
            return columns;
        };

        me.pageChanged = function() {
            me.spin = true;
            me.fetchingData = true;

            var dataPromise = getPage(me.importid, me.currentPage, me.pageSize)
                .then(function(result) {
                    me.dataRows = result.data.dataRows;
                    me.fetchingData = false;
                });

            dataPromise.finally(function() {
                me.spin = false;
            });
        };

        function getPage(importId, pageNum, pageSize) {
            return statusGateway.getImporterLogData(importId, pageNum, pageSize);
        }
    }

})();