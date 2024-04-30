(function () {
    'use strict';
    angular.module("admin.status").controller("statusBrokerExportModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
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
            var returnObj = {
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