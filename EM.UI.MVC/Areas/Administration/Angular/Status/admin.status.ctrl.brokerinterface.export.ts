(function () {
    'use strict';
    angular.module("admin.status").controller("statusBrokerExportModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile", "uiAlertsService"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile, uiAlertsService) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.uiAlertsService = uiAlertsService;
        me.asOfDate = new Date(profile.exportNextAsOfDate);
        me.enableLookahead = profile.enableRsReleaseLookbackAheadExport;
        me.hideIncludePreviouslySentRecords = (profile.connectorCompanyName.substr(0, 4) === "BAML") || profile.hideIncludePreviouslySentRecords;
        me.exportType = "K";
        me.isDelta = 'false';
        me.enableDeltaExport = profile.enableDeltaExport;
        me.showIncludeFilters = profile.showIncludeFilters;
        me.includeFilters = true;
        me.useDates = "defaultDates";
        me.includePrevious = false;
        me.initialized = false;

        me.manualExportFiles = [];
        me.manualExportSelectedFileIds = [];

        var transferTypeCode = "P";
        var includeConfigurablesOnly = true;
        var esppFile = false;

        // need to remove this
        this.uiAlertsService.addNew(null, 'Error while getting export files types');

        statusGateway.getConnectorFiles(profile.connectorId, transferTypeCode, includeConfigurablesOnly, esppFile).then(function(result) {
            
            result.data.forEach(function(item) {
                me.manualExportFiles.push({
                    id: item.connectorCompanyFileId,
                    label: item.fileName
                });
                
                if (item.includedInManual) {
                    me.manualExportSelectedFileIds.push({
                        id: item.connectorCompanyFileId,
                        label: item.fileName
                    });
                }
            });

            me.initialized = true;
        }).catch(function(err) {
            me.initialized = true;
            uiAlertsService.createErrorAlert('Error while getting export files types');
        });

        if (!me.profile.releaseLookbackDays) {
            me.profile.releaseLookbackDays = 0;
        }
        if (!me.profile.releaseLookForwardDays) {
            me.profile.releaseLookForwardDays = 0;
        }

        me.defaultStart = addDays(me.asOfDate,(0 - me.profile.releaseLookbackDays));
        me.defaultEnd = addDays(me.asOfDate,(0 - me.profile.releaseLookForwardDays));
        me.specificStart = me.defaultStart;
        me.specificEnd = me.defaultEnd;

        me.ok = function () {
            var manualExportFileIds = [];

            if (me.manualExportSelectedFileIds && me.manualExportSelectedFileIds.length > 0) {
                me.manualExportSelectedFileIds.forEach(function (item) {
                    if (item && item.id) {
                        manualExportFileIds.push(item.id);
                    }
                });
            }

            if (manualExportFileIds.length === 0) {
                uiAlertsService.createErrorAlert('Please select at least one export file to continue.');
                return;
            }

            var returnObj = {
                connectorId: me.profile.connectorId,
                brokerId: me.profile.brokerId || 0,
                exportType: me.exportType,
                asOfDate: me.asOfDate,
                startDate: me.defaultStart,
                endDate: me.defaultEnd,
                includePrevious: me.includePrevious,
                isDelta: me.isDelta,
                includeFilters: me.includeFilters,
                manualExportFileIds: manualExportFileIds
            };

            if (me.useDates !== 'defaultDates') {
                returnObj.startDate = me.specificStart;
                returnObj.endDate = me.specificEnd;
            }

            $uibModalInstance.close(returnObj);
        }

        me.cancel = function() {
            $uibModalInstance.dismiss();
        }

        function addDays(date, days) {
            var result = new Date(date);
            result.setDate(result.getDate() + days);
            return result;
        }

    }

})();