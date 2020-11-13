namespace settings.plans {

    export class PlanGetawayService {

        static readonly $inject = ["$resource", "gatewaySvc", "$q"];
        constructor(
            private $resource,
            private gatewaySvc: GatewayService,
            private $q: ng.IQService
        ) { }

        getSecurityListPromise() {
            var securityListResource = this.gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = this.$q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        getPlanListPromise() {
            var planListResource = this.gatewaySvc.createResource('/EM/api/plan');
            var deferredValue = this.$q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        getPlanDetailPromise(planId) {
            var planDetailResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId });
            return planDetailResource.query().$promise;
        }

        getPlanReserveShareParametersPromise(planId) {
            var planReserveShareParametersResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ReserveShareParameters', { id: planId });
            return planReserveShareParametersResource.query().$promise;
        }

        getPlanReserveSharesPromise(planId) {
            var planReserveSharesResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ReserveShares', { id: planId });
            return planReserveSharesResource.query().$promise;
        }

        getPlanGrantNamingRulesPromise(planId) {
            var planGrantNamingRulesResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/GrantNamingRules', { id: planId });
            return planGrantNamingRulesResource.query().$promise;
        }

        getPlanProvisionsPromise(planId) {
            var planProvisionsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/PlanProvisions', { id: planId });
            return planProvisionsResource.query().$promise;
        }

        getPlanFMVDefinitionsPromise(planId) {
            var planFMVDefinitionsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/FairMarketValueDefinitions', { id: planId });
            return planFMVDefinitionsResource.query().$promise;
        }

        getPlanRoundingRulesPromise(planId) {
            var planRoundingRulesResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/RoundingRuleDefinitions', { id: planId });
            return planRoundingRulesResource.query().$promise;
        }

        getPlanTaxPaymentConfigsPromise(planId) {
            var planTaxPaymentConfigsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/TaxPaymentConfigurations', { id: planId });
            return planTaxPaymentConfigsResource.query().$promise;
        }

        getPlanDEUConfigsPromise(planId) {
            var planDEUConfigsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/DividendEquivalentConfigurations', { id: planId });
            return planDEUConfigsResource.query().$promise;
        }

        getPlanTerminationConfigsPromise(planId) {
            var planTerminationConfigsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/TerminationConfigurations', { id: planId });
            return planTerminationConfigsResource.query().$promise;
        }

        getPlanExercisePaymentShareElectionsPromise(planId) {
            var planExercisePaymentShareElectionsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ExercisePaymentShareElections', { id: planId });
            var actualPromise = planExercisePaymentShareElectionsResource.query().$promise;
            return actualPromise;
        }

        getPlanExercisePackageList() {
            var planRsc = this.gatewaySvc.createResource('/EM/api/plan/exercisepackages');
            var deferredValue = this.$q.defer();
            var actualPromise = planRsc.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        updatePlan(plan) {
            var updatePlanResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: plan.id }, false);
            return updatePlanResource.update(plan).$promise;
        }

        createPlan(plan) {
            var createPlanResource = this.gatewaySvc.createResource('/EM/api/plan');
            return createPlanResource.set(plan).$promise;
        }

        deletePlan(planId) {
            var deletePlanResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId }, false);
            return deletePlanResource.delete().$promise;
        }
    }

    (function () {
        angular.module("settings.plans")
            .service("planGatewaySvc", PlanGetawayService);

    })();

}