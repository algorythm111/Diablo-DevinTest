(function() {
    angular.module("settings.plans")
.service("planGatewaySvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];

    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getSecurityListPromise = function () {
            var securityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getPlanListPromise = function () {
            var planListResource = gatewaySvc.createResource('/EM/api/plan');
            var deferredValue = $q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getPlanDetailPromise = function (planId) {
            var planDetailResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId });
            return planDetailResource.query().$promise;
        }

        me.getPlanReserveShareParametersPromise = function (planId) {
            var planReserveShareParametersResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ReserveShareParameters', { id: planId });
            return planReserveShareParametersResource.query().$promise;
        }

        me.getPlanReserveSharesPromise = function (planId) {
            var planReserveSharesResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ReserveShares', { id: planId });
            return planReserveSharesResource.query().$promise;
        }

        me.getPlanGrantNamingRulesPromise = function (planId) {
            var planGrantNamingRulesResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/GrantNamingRules', { id: planId });
            return planGrantNamingRulesResource.query().$promise;
        }

        me.getPlanProvisionsPromise = function (planId) {
            var planProvisionsResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/PlanProvisions', { id: planId });
            return planProvisionsResource.query().$promise;
        }

        me.getPlanFMVDefinitionsPromise = function (planId) {
            var planFMVDefinitionsResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/FairMarketValueDefinitions', { id: planId });
            return planFMVDefinitionsResource.query().$promise;
        }

        me.getPlanRoundingRulesPromise = function (planId) {
            var planRoundingRulesResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/RoundingRuleDefinitions', { id: planId });
            return planRoundingRulesResource.query().$promise;
        }

        me.getPlanTaxPaymentConfigsPromise = function (planId) {
            var planTaxPaymentConfigsResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/TaxPaymentConfigurations', { id: planId });
            return planTaxPaymentConfigsResource.query().$promise;
        }

        me.getPlanDEUConfigsPromise = function (planId) {
            var planDEUConfigsResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/DividendEquivalentConfigurations', { id: planId });
            return planDEUConfigsResource.query().$promise;
        }

        me.getPlanTerminationConfigsPromise = function (planId) {
            var planTerminationConfigsResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/TerminationConfigurations', { id: planId });
            return planTerminationConfigsResource.query().$promise;
        }

        me.getPlanExercisePaymentShareElectionsPromise = function (planId) {
            var planExercisePaymentShareElectionsResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ExercisePaymentShareElections', { id: planId });
            var actualPromise = planExercisePaymentShareElectionsResource.query().$promise;
            return actualPromise;
        }

        me.getPlanExercisePackageList = function() {
            var planRsc = gatewaySvc.createResource('/EM/api/plan/exercisepackages');
            var deferredValue = $q.defer();
            var actualPromise = planRsc.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.updatePlan = function(plan) {
            var updatePlanResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: plan.id }, false);
            return updatePlanResource.update(plan).$promise;
        }

        me.createPlan = function(plan) {
            var createPlanResource = gatewaySvc.createResource('/EM/api/plan');
            return createPlanResource.set(plan).$promise;
        }

        me.deletePlan = function(planId) {
            var deletePlanResource = gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId }, false);
            return deletePlanResource.delete().$promise;
        }

    };

})();