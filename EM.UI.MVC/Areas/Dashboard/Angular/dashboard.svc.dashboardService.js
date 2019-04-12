(function() {

    angular.module('dashboard').service('dashboardSvc',svcFn);

    svcFn.$inject = ["dashboardGatewaySvc"];
    function svcFn(dashboardGatewaySvc) {
        var me = this;
        me.gateway = dashboardGatewaySvc;

        me.getDashboardMessages = function () {
            return me.gateway.getDashboardMessagesPromise();
        };

        me.getEsppMilestone = function () {
            return me.gateway.getEsppMilestone();
        };

        me.getEsppUploadStatus = function () {
            return me.gateway.getEsppUploadStatus();
        };
        

        me.getShareBalancePromise = function() {
            return me.gateway.getPlanListPromise();
        };

        me.getSecuritiesPromise = function() {
            return me.gateway.getSecurityListPromise();
        };

        me.getPricesPromise = function(securityId) {
            return me.gateway.getPriceListPromise(securityId);
        };

        me.getBatchReportsPromise = function() {
            return me.gateway.getBatchReportsPromise();
        };

    }

})();