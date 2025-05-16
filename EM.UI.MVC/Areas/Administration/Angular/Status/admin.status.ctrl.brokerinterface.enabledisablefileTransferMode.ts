"use strict";
(function () {
    'use strict';
    angular.module("admin.status").controller("statusEnableDisableFileTransferModeModalController", modalCtrl);
    modalCtrl.$inject = ["statusGateway", "$uibModalInstance", "gatewaySvc", "profile","uiAlertsService"];
    function modalCtrl(statusGateway, $uibModalInstance, gatewaySvc, profile,uiAlertsService: uic.UiAlertsService) {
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

        // Initialize hold options
        me.holdIndefinitely = false;
        me.holdUntilTime = false;
        uiAlertsService.clearAlerts();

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

        // Fetch the hold option from the server
        me.statusGateway.enableDisableFilesHoldExportOptions().then(function (response) {
            // Update the UI based on the response
            me.holdIndefinitely = response.holdIndefinitely;
            me.holdUntilTime = response.holdUntilTime;
        }).catch(function (err) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createErrorAlert(err);
        });       


        me.toggleHold = function (option) {

            me.statusGateway.checkActiveExports(me.profile.connectorId).then(function (result) { 
                me.ExportFileActiveCount = 0;
                if (result.value > 0) {
                    me.ExportFileActiveCount = result.value;
                        return;
                }
                }).catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

                if (option === 'indefinitely') {
                    if (me.holdIndefinitely) {
                        // Select "Indefinitely" and deselect "Till 8PM"
                        me.holdUntilTime = false;
                    } else {
                        // Deselect "Indefinitely"
                        me.holdIndefinitely = false;
                    }
                } else if (option === 'till8PM') {
                    if (me.holdUntilTime) {
                        // Select "Till 8PM" and deselect "Indefinitely"
                        me.holdIndefinitely = false;
                    } else {
                        // Deselect "Till 8PM"
                        me.holdUntilTime = false;
                    }
                }                
        };

        me.isCheckboxDisabled = function (option) {
            // Get the current time in EST
            var estTimeZone = "America/New_York"; // Time zone for EST
            var now = new Date();
            var estNow = new Date(now.toLocaleString("en-US", { timeZone: estTimeZone }));

            // Check if the current time is after 3:45 PM EST
            var cutoffTime = new Date(estNow.getFullYear(), estNow.getMonth(), estNow.getDate(), 15, 45, 0); // 3:45 PM EST

            var afterCutoff = estNow > cutoffTime;

            // If after cutoff and any checkbox is selected, only allow unselecting the selected one
            if (afterCutoff) {
                if (me.holdIndefinitely && option === 'till8PM') {
                    return true; // Can't select "Till 8PM" if "Indefinitely" is already selected
                }
                if (me.holdUntilTime && option === 'indefinitely') {
                    return true; // Can't select "Indefinitely" if "Till 8PM" is already selected
                }
                // If neither is selected, both are disabled after cutoff
                if (!me.holdIndefinitely && !me.holdUntilTime) {
                    return true;
                }
            }
            return false;            
        };        

        me.ok = function () {

           if (me.ExportFileActiveCount > 0) { return; }

            var manualExportFileIds = [];
            var scheduledExportFileIds = [];
            var importFileIds = [];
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

            me.importSelectedFileIds.forEach(function (item) {
                importFileIds.push(item.id);
            });
            returnObj.importSelectedFileIds = importFileIds;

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
