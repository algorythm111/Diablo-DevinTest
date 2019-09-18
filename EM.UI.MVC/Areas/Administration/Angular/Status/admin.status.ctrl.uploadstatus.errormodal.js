(function() {
    'use strict';
    angular.module("admin.status").controller("statusUploadErrModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "importlog", "$localStorage"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, importlog, $localStorage) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.initialized = false;
        me.importid = importlog.id;
        me.data = [];
        me.currentPageData = [];
        me.currentPage = 1;
        me.pageSize = 100;
        me.totalDataRows = 0;
        me.columns = [];
        me.columns.push({ id: -1, value: 'Row Number' });
        me.columns.push({ id: -1, value: 'Unique ID' });
        me.companyName = $localStorage.userProfileLocal.companyName;
        var promises = [];
        var dataPromise = statusGateway.getImporterLogErrors(me.importid);
        var typesPromise = statusGateway.getImporterLogErrorTypes(me.importid);
        promises.push(dataPromise);
        promises.push(typesPromise);

        dataPromise.then(function(result) {
            me.data = result.data;
            me.totalDataRows = result.data.length;
            me.pageChanged();
        });

        typesPromise.then(function(result) {
            var errData = me.gateway.propToArray(result.data);
            errData.forEach(function(item) {
                if (item.value !== "Row<br>Number" && item.value !== "Row Number" && item.value !== "UniqueID") {
                    item.value = item.value.replace(/<br>/g, " ");
                    me.columns.push(item);
                }
            });
        });

        $q.all(promises)
            .then(function(values) {
                me.initialized = true;
            });

        me.ok = function() {
            $uibModalInstance.close(null);
        };

        $scope.greaterThan = function(prop, val) {
            return function(item) {
                return item[prop] > val;
            };
        };

        me.flagError = function(row, col) {
            if ((row.errorCode + 1) == col.id) {
                return true;
            }
            return false;
        };

        me.getExportData = function() {
            var exportData = [];
            me.data.forEach(function(item) {

                var exportItem = {
                    companyName: me.companyName,
                    rowNum: item.fileRowNumber,
                    clientKeyValue: item.clientKeyValue,
                    fieldName: item.fieldName,
                    fieldValue: item.fieldValue,
                    importErrorType: item.importErrorType,
                    errorCode: item.basicErrorMessage
                };
                exportData.push(exportItem);
            });
            return exportData;
        };

        me.getExportHeader = function() {
            var header = ["Company Name", "Row Number", "Client Key Value", "Field Name", "Field Value", "Import Error Type", "Error Code"];
            return header;
        };

        me.pageChanged = function() {
            var first = (me.currentPage - 1) * me.pageSize;
            var last = me.currentPage * me.pageSize + 1;

            me.currentPageData = me.data.slice(first, last);
        };
    }

})();