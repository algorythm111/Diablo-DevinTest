(function () {
    'use strict';
    angular.module("admin.status").controller("statusNextGenExpBrokerErrModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "brokerlog"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, brokerlog) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.initialized = false;
        me.transferId = brokerlog.id;
        me.connectorFileId = brokerlog.connectorFileId;
        me.data = [];
        me.columns = [];
        me.columns.push({ id: -1, value: 'Field' });
        me.columns.push({ id: -1, value: 'Type' });
        me.columns.push({ id: -1, value: 'Key' });
        me.columns.push({ id: -1, value: 'Message' });
        me.columns.push({ id: -1, value: 'Record Type' });

        var dataPromise = statusGateway.getTransferErrors(me.transferId, me.connectorFileId);
        dataPromise.then(function (result) {
            me.data = result.data;
            me.initialized = true;
        });


        me.ok = function () {
            $uibModalInstance.close(null);
        }

        me.getExportData = function () {
            var exportData = [];
            me.data.forEach(function (item) {
                var exportItem = {
                    field: item.field,
                    type: item.errorType,
                    key: item.errorKey,
                    message: item.message,
                    recordType: item.recordType
                }
                exportData.push(exportItem);
            });
            return exportData;
        }

        me.getExportHeader = function () {
            var header = ["Field", "Type", "Key", "Message", "Record Type"];
            return header;
        }
    }

})();