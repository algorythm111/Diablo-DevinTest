"use strict";
(function () {
    'use strict';
    angular.module("admin.status").controller("statusEnableDisableEsppNGFileTransferModeModalController", modalCtrl);
    modalCtrl.$inject = ["statusGateway", "$uibModalInstance", "gatewaySvc", "profile", "uiAlertsService"];
    function modalCtrl(statusGateway, $uibModalInstance, gatewaySvc, profile, uiAlertsService: uic.UiAlertsService) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.manualExportSelectedFileIds = [];
        me.scheduledExportSelectedFileIds = [];
        me.manualExportFiles = [];
        me.scheduledExportFiles = [];
        me.transferTypeCode = "ALL";
        me.includeConfigurablesOnly = true;
        me.esppFile = true;

        // Initialize hold options
        me.holdIndefinitely = false;
        me.holdUntilTime = false;
        uiAlertsService.clearAlerts();

        var companyFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, me.transferTypeCode, me.includeConfigurablesOnly, me.esppFile);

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
            });

            me.initialized = true;
        });

        // Fetch the hold option from the server
        me.statusGateway.enableDisableFilesHoldExportOptions().then(function (response) {
            // Update the UI based on the response
            me.holdIndefinitely = response.holdIndefinitely;
            me.holdUntilTime = response.holdUntilTime;
        }).catch(function (err) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createErrorAlert(err);
        });

        me.ok = function () {

            if (me.ExportFileActiveCount > 0) { return; }

            var manualExportFileIds = [];
            var scheduledExportFileIds = [];
            var returnObj: Record<string, any> = {};

            returnObj.connectorId = me.profile.connectorId;

            me.scheduledExportSelectedFileIds.forEach(function (item) {
                scheduledExportFileIds.push(item.id);
            });
            returnObj.scheduledExportSelectedFileIds = scheduledExportFileIds;

            me.manualExportSelectedFileIds.forEach(function (item) {
                manualExportFileIds.push(item.id);
            });
            returnObj.manualExportSelectedFileIds = manualExportFileIds;

            // Include hold export options in the return object
            returnObj.holdIndefinitely = me.holdIndefinitely;
            returnObj.holdUntilTime = me.holdUntilTime;

            $uibModalInstance.close(returnObj);
        };
        me.cancel = function () {
            $uibModalInstance.dismiss();
        };
    }
})();
