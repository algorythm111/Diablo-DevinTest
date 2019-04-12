(function () {
    'use strict';
    angular.module("admin.status").controller("statusIntgErrorModalController", modalCtrl);

    modalCtrl.$inject = ["$uibModalInstance", "statusGateway", "intg"];
    function modalCtrl($uibModalInstance, statusGateway, intg) {
        var me = this;
        me.runId = intg;
        me.statusGateway = statusGateway;
        me.initialized = false;
        me.data = [];

        var dataPromise = statusGateway.getHRPCerrors(me.runId);
        dataPromise.then(function(result) {
            me.initialized = true;
            me.data = result.data;
        });

        me.ok = function () {
            $uibModalInstance.close();
        }

        me.getExportData = function () {
            var exportData = [];
            me.data.forEach(function (item) {
                var exportItem = {
                    rowNumber: item.rowNumber,
                    fieldName: item.fieldName,
                    fieldValue: item.fieldValue,
                    errorMessage: item.errorMessage
                }
                exportData.push(exportItem);
            });
            return exportData;
        }

        me.getExportHeader = function () {
            var header = ["Row Number", "Field Name", "Field Value", "Error Message"];
            return header;
        }
    }

})();