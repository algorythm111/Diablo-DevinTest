(function () {
    'use strict';
    angular.module("admin.status").controller("statusIssuerRowErrModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "issuerlog", "$confirm", "downloadFileSvc", "modalAlertService"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, issuerlog, $confirm, downloadFileSvc, modalAlertService) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.initialized = false;
        me.transferId = issuerlog.id;
        me.connectorFileId = issuerlog.connectorFileId;
        me.data = [];
        me.columns = [];
        me.downloadFileSvc = downloadFileSvc;
        me.isDownloadImpRecBtnDisabled = false;

        var dataPromise = statusGateway.getIssuerTransferErrorRows(me.transferId);
        dataPromise.then(function (result) {
            me.isVerifiedOrSubmitted=result.isVerifiedOrSubmitted;
            me.columns = result.data.columns;
            me.data = result.data.rows;
            me.initialized = true;
        });

        me.close = function () {
            $confirm({ text: 'Unsubmitted or unverified changes will be discarded.', title:'Warning' },
                { size: 'sm' }, { })
                .then(function () {
                    $uibModalInstance.close(null);
                }, function () {
                    return;
                });
            
        }
        me.downloadFile = function () {
            me.isDownloadImpRecBtnDisabled = true;
            var promise = me.statusGateway.downloadFile(me.transferId);
            promise.then((data) => {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];

                me.downloadFileSvc.downloadFile(data.data, fileName, contentType);
            }).catch(() => {
                modalAlertService.clearAlerts();
                var alert = { type: "danger", message: "Unable to download the file." };
                modalAlertService.addNewAlert(alert);
            }).finally(() => {
                me.isDownloadImpRecBtnDisabled = false;
            });
        };
    }

})();