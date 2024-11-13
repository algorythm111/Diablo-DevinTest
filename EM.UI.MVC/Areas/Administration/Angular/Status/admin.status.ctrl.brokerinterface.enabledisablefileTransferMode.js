"use strict";
(function () {
    'use strict';
    angular.module("admin.status").controller("statusEnableDisableFileTransferModeModalController", modalCtrl);
    modalCtrl.$inject = ["statusGateway", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.manualExportSelectedFileIds = [];
        me.scheduledExportSelectedFileIds = [];
        me.importSelectedFileIds = [];
        me.manualExportFiles = [];
        me.scheduledExportFiles = [];
        me.importFiles = [];
        me.transferTypeCode = "ALL";
        me.includeConfigurablesOnly = true;
        var companyFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, me.transferTypeCode, me.includeConfigurablesOnly);
        companyFilesPromise.then(function (result) {
            me.files = result.data;
            me.files.forEach(function (item) {
                if (item.transferType === "P") {
                    //Loading scheduled export file options
                    me.scheduledExportFiles.push({
                        id: item.connectorCompanyFileId,
                        label: item.fileName
                    });
                    if (item.included) {
                        me.scheduledExportSelectedFileIds.push({ id: item.connectorCompanyFileId });
                    }
                    //Loading manual export file options
                    me.manualExportFiles.push({
                        id: item.connectorCompanyFileId,
                        label: item.fileName
                    });
                    if (item.includedInManual) {
                        me.manualExportSelectedFileIds.push({ id: item.connectorCompanyFileId });
                    }
                }
                if (item.transferType === "G") {
                    //Loading import file options
                    me.importFiles.push({
                        id: item.connectorCompanyFileId,
                        label: item.fileName
                    });
                    if (item.included || item.includedInManual) {
                        me.importSelectedFileIds.push({ id: item.connectorCompanyFileId });
                    }
                }
            });
            me.initialized = true;
        });
        me.ok = function () {
            var manualExportFileIds = [];
            var scheduledExportFileIds = [];
            var importFileIds = [];
            var returnObj = {};
            returnObj.connectorId = me.profile.connectorId;
            me.scheduledExportSelectedFileIds.forEach(function (item) {
                scheduledExportFileIds.push(item.id);
            });
            returnObj.scheduledExportSelectedFileIds = scheduledExportFileIds;
            me.manualExportSelectedFileIds.forEach(function (item) {
                manualExportFileIds.push(item.id);
            });
            returnObj.manualExportSelectedFileIds = manualExportFileIds;
            me.importSelectedFileIds.forEach(function (item) {
                importFileIds.push(item.id);
            });
            returnObj.importSelectedFileIds = importFileIds;
            $uibModalInstance.close(returnObj);
        };
        me.cancel = function () {
            $uibModalInstance.dismiss();
        };
    }
})();
//# sourceMappingURL=admin.status.ctrl.brokerinterface.enabledisablefileTransferMode.js.map