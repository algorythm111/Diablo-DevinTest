(function() {

    angular.module("settings.esppplans").service("esppPlansGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];

    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getEsppSecurityListPromise = function () {
            var esppSecurityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = esppSecurityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getEsppPlanListPromise = function() {
            var esppplanListResource = gatewaySvc.createResource('/EM/api/espp/planslist');
            var deferredValue = $q.defer();
            var actualPromise = esppplanListResource.query().$promise;
            actualPromise.then(function(result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getEsppPlanDetailPromise = function(planId) {
            var esppPlanDetailResource =
                gatewaySvc.createResourceWithParams('/EM/api/espp/planslist/detail/:id', { id: planId });
            return esppPlanDetailResource.query().$promise;
        }

        me.updatePlan = function(plan, planId) {
            var updateEsppPlanResource =
                gatewaySvc.createResourceWithParams('/EM/api/espp/planslist/detail/:id', { id: planId }, false);
            return updateEsppPlanResource.update(plan).$promise;
        }

        me.createPlan = function(plan) {
            var createEsppPlanResource = gatewaySvc.createResource('/EM/api/espp/planslist');
            return createEsppPlanResource.set(plan).$promise;
        }

        me.deletePlan = function(planId) {
            var deleteEsppPlanResource =
                gatewaySvc.createResourceWithParams('/EM/api/espp/planslist/detail/:id', { id: planId }, false);
            return deleteEsppPlanResource.delete().$promise;
        }

        me.getPlanReserveSharesPromise = function(planId) {
            var esppPlanReserveSharesResource =
                gatewaySvc.createResourceWithParams('/EM/api/espp/planslist/detail/:id/ReserveShares', { id: planId });
            return esppPlanReserveSharesResource.query().$promise;
        }

        me.getPlanFMVDefinitionsPromise = function (planId) {
            var planFmvDefinitionsResource = gatewaySvc.createResourceWithParams('/EM/api/espp/planslist/detail/:id/FMV', { id: planId });
            return planFmvDefinitionsResource.query().$promise;
        }

    };
})();