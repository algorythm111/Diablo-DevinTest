(function () {
    angular.module("settings.esppvolatilityrate").service("settingsEsppVolatilityRateGateway", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q"];

    function svcFn(gatewaySvc, $q) {
        var me = this;
        me.getEsppVolatilityRateListPromise = function () {
            var resource = gatewaySvc.createResource("/em/api/espp/volatilityrate");
            return resource.query().$promise;
        }
        me.deleteEsppVolatilityRatePromise = function (volatilityRateId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/volatilityrate/:volatilityRateId", { volatilityRateId: volatilityRateId }, false);
            return resource.delete().$promise;
        }
        me.updateEsppVolatilityRatePromise = function (volatilityRate, volatilityRateId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/volatilityrate/:volatilityRateId', { volatilityRateId: volatilityRateId }, false);
            return resource.update(volatilityRate).$promise;
        }

        me.getEsppVolatilityRateDetailPromise = function (volatilityRateId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/volatilityrate/detail/:volatilityRateId', { volatilityRateId: volatilityRateId });
            return resource.query().$promise;
        }
        me.createEsppVolatilityRatePromise = function (volatilityRate) {
            var resource = gatewaySvc.createResource('/EM/api/espp/volatilityrate');
            return resource.set(volatilityRate).$promise;
        }

        me.getEsppSecurityListPromise = function () {
            var resource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getEsppPlanListPromise = function (securityId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/planslistbysecurity/:securityId', { securityId: securityId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getEsppOfferingPeriodsPromise = function (planId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiodsbyplan/:planId', { planId: planId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.getEsppPurchasePeriodsPromise = function (offeringPeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods', { offeringPeriodId: offeringPeriodId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

    }
})();