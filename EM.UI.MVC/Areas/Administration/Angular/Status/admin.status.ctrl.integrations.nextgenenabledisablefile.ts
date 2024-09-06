(function () {
    'use strict';
    angular.module("admin.status").controller("statusNextgenEnableDisableFileModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile", "transferTypeCode"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile, transferTypeCode) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.selectedFiles = true;
        me.manualExportSelectedFileIds = [];
        me.scheduledlExportSelectedFileIds = [];
        me.importSelectedFileIds = [];
        me.manualExportFiles = [];
        me.scheduledExportFiles = [];
        me.importFiles = [];
        me.transferTypeCode = transferTypeCode ?? "ALL";

        var companyFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, me.transferTypeCode);
        companyFilesPromise.then(function (result) {

            me.files = result.data;

            me.files.manualExportFiles.forEach(function (item) {
                me.manualExportFiles.push({
                    id: item.connectorCompanyFileId,
                    label: item.fileName
                });
                if (item.included === "Y") {
                    me.manualExportSelectedFileIds.push({ id: item.connectorCompanyFileId });
                }
            });

            me.files.scheduledExportFiles.forEach(function (item) {
                me.scheduledExportFiles.push({
                    id: item.connectorCompanyFileId,
                    label: item.fileName
                });
                if (item.included === "Y") {
                    me.scheduledExportSelectedFileIds.push({ id: item.connectorCompanyFileId });
                }
            });

            me.files.importFiles.forEach(function (item) {
                me.importFiles.push({
                    id: item.connectorCompanyFileId,
                    label: item.fileName
                });
                if (item.included === "Y") {
                    me.importSelectedFileIds.push({ id: item.connectorCompanyFileId });
                }
            });

            me.initialized = true;
        });

        me.selectSize = function () {
            return me.connectorCompanyFiles.length <= 20 ? me.connectorCompanyFiles.length : 20;
        }

        me.ok = function () {
            var manualExportFileIds = [];
            me.manualExportSelectedFileIds.forEach(function (item) {
                manualExportFileIds.push(item.id);
            });

            var scheduledExportFileIds = [];
            me.scheduledExportSelectedFileIds.forEach(function (item) {
                scheduledExportFileIds.push(item.id);
            });

            var importFileIds = [];
            me.scheduledExportSelectedFileIds.forEach(function (item) {
                importFileIds.push(item.id);
            });

            var returnObj = {
                connectorId: me.profile.connectorId,
                selectedFileIds: fileIds
            };
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();