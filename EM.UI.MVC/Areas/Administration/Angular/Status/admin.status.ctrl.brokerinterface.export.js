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
        me.enableBamlExports = (profile.connectorCompanyName.substr(0, 4) === "BAML");
        me.exportType = "K";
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
            var returnObj = {};
            returnObj.connectorId = me.profile.connectorId;
            returnObj.exportType = me.exportType;
            returnObj.asOfDate = me.asOfDate;
            returnObj.exportStart = me.defaultStart;
            returnObj.exportEnd = me.defaultEnd;
            returnObj.includePrevious = me.includePrevious;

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