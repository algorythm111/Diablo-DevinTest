(function () {
    'use strict';
    angular.module("admin.status").controller("statusNextGenBrokerErrModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$uibModalInstance", "gatewaySvc", "brokerlog", "downloadFileSvc", "modalAlertService"];
    function modalCtrl(statusGateway, $uibModalInstance, gatewaySvc, brokerlog, downloadFileSvc, modalAlertService) {
        modalAlertService.clearAlerts();
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.downloadFileSvc = downloadFileSvc;
        me.initialized = false;
        me.transferId = brokerlog.id;
        me.connectorFileId = brokerlog.connectorFileId;
        me.data = [];
        me.columns = [];
        me.columns.push({ id: -1, value: 'Row number' });
        me.columns.push({ id: -1, value: 'Grant Number' });
        me.columns.push({ id: -1, value: 'Field' });
        me.columns.push({ id: -1, value: 'Message' });
        me.isDownloadImpRecBtnDisabled = false;

        var dataPromise = statusGateway.getTransferErrors(me.transferId, me.connectorFileId);
        dataPromise.then(function (result) {
            me.data = result.data.sort((a, b) => a.fileRecNum - b.fileRecNum)
            me.initialized = true;
        });

        me.ok = function () {
            $uibModalInstance.close(null);
        }

        me.getExportData = function () {
            var exportData = [];
            me.data.forEach(function (item) {
                var exportItem = {
                    fileRecNum: item.fileRecNum,
                    key: item.errorKey,
                    field: item.fieldName,
                    message: item.message
                }
                exportData.push(exportItem);
            });
            return exportData;
        }

        me.getExportHeader = function () {
            return ["RowNumber", "GrantNumber", "Field", "Message"];
        }

        me.downloadFile = function () {
            me.isDownloadImpRecBtnDisabled = true;
            var promise = statusGateway.downloadFile(me.transferId);
            promise.then(function (data) {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];

                me.downloadFileSvc.downloadFile(data.data, fileName, contentType);
            }).catch(function () {
                modalAlertService.clearAlerts();
                var alert = { type: "danger", message: "Unable to download the file." };
                modalAlertService.addNewAlert(alert);
            }).finally(function () {
                me.isDownloadImpRecBtnDisabled = false;
            });
        };
    }
})();