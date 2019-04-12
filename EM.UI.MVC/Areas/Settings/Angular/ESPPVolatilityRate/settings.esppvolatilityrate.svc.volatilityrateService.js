(function () {
    angular.module("settings.esppvolatilityrate").service("settingsEsppVolatilityRateService", svcFn);

    svcFn.$inject = ["settingsEsppVolatilityRateGateway", "$q"];

    function svcFn(settingsEsppVolatilityRateGateway, $q) {
        var me = this;
        me.volatilityRateId = 0;
        me.isInitialized = { intialized: false };
        me.esppVolatilityRateList = {};
        me.validationContext = {};

        me.gateway = settingsEsppVolatilityRateGateway;

        me.isLoading = true; // spinner

        // api calls
        me.getEsppSecurityList = function () {
            return me.gateway.getEsppSecurityListPromise();
        }

        me.getEsppPlanList = function (securityId) {
            return me.gateway.getEsppPlanListPromise(securityId);
        }

        me.getEsppOfferingPeriods = function (planId) {
            return me.gateway.getEsppOfferingPeriodsPromise(planId);
        }

        me.getEsppPurchasePeriods = function (offeringPeriodId) {
            return me.gateway.getEsppPurchasePeriodsPromise(offeringPeriodId);
        }

        me.getEsppVolatilityRateList = function () {
            return me.gateway.getEsppVolatilityRateListPromise();
        }

        me.deleteEsppVolatilityRate = function (volatilityRateId) {
            return me.gateway.deleteEsppVolatilityRatePromise(volatilityRateId);
        }

        me.getEsppVolatilityRateDetail = function (volatilityRateId) {
            return me.gateway.getEsppVolatilityRateDetailPromise(volatilityRateId);
        }

        me.createEsppVolatilityRate = function (volatilityRate) {
            return me.gateway.createEsppVolatilityRatePromise(volatilityRate);
        }

        me.updateEsppVolatilityRate = function (volatilityRate, volatilityRateId) {
            return me.gateway.updateEsppVolatilityRatePromise(volatilityRate, volatilityRateId);
        }

    }
})();