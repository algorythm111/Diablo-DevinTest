(function () {
    'use strict';
    angular.module("admin.status").controller("statusEsppNGBrokerExportModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.asOfDate = new Date(profile.exportNextAsOfDate);
        me.exportType = "K";
        me.includeFilters = false;
        me.useDates = "defaultDates";
        me.includePrevious = false;
        me.isDelta = false;
        me.fileTypes = [];
        me.selectedFileType = {};
        var fileTypesPromise = me.statusGateway.getEsppExportFileTypes(me.profile.connectorId);
        fileTypesPromise.then(function (result) {
            me.fileTypes = me.gateway.propToArray(result.data);
            me.selectedFileType = me.fileTypes[0];
            me.initialized = true;
        });

        if (!me.profile.releaseLookbackDays) {
            me.profile.releaseLookbackDays = 0;
        }
        if (!me.profile.releaseLookForwardDays) {
            me.profile.releaseLookForwardDays = 0;
        }

        me.defaultStart = addDays(me.asOfDate, (0 - me.profile.releaseLookbackDays));
        me.defaultEnd = addDays(me.asOfDate, (0 - me.profile.releaseLookForwardDays));
        me.specificStart = me.defaultStart;
        me.specificEnd = me.defaultEnd;

        me.ok = function () {
            var returnObj = {
                selectedFileType: me.selectedFileType,
                connectorId: me.profile.connectorId,
                exportType: me.exportType,
                asOfDate: me.asOfDate,
                exportStart: me.defaultStart,
                exportEnd: me.defaultEnd,
                includePrevious: me.includePrevious,
                isDelta: me.isDelta,
                includeFilters: me.includeFilters
            };

            if (me.useDates !== 'defaultDates') {
                returnObj.exportStart = me.specificStart;
                returnObj.exportEnd = me.specificEnd;
            }

            $uibModalInstance.close(returnObj);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function addDays(date, days) {
            var result = new Date(date);
            result.setDate(result.getDate() + days);
            return result;
        }
    }
})();