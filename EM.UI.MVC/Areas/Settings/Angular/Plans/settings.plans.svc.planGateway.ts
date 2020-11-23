namespace settings.plans {

    export class PlanGetawayService {

        static readonly $inject = ["$resource", "gatewaySvc", "$q"];
        constructor(
            private $resource,
            private gatewaySvc: GatewayService,
            private $q: ng.IQService
        ) { }

        getSecurityListPromise() {
            const securityListResource = this.gatewaySvc.createResource('/EM/api/securities');
            const deferredValue = this.$q.defer();
            const actualPromise = securityListResource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        getPlanListPromise(includeProposed = false) {
            const planListResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan', { includeProposed });
            const deferredValue = this.$q.defer();
            const actualPromise = planListResource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        getPlanDetailPromise(planId) {
            const planDetailResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId });
            return planDetailResource.query().$promise;
        }

        getPlanReserveShareParametersPromise(planId) {
            const planReserveShareParametersResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ReserveShareParameters', { id: planId });
            return planReserveShareParametersResource.query().$promise;
        }

        getPlanReserveSharesPromise(planId) {
            const planReserveSharesResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ReserveShares', { id: planId });
            return planReserveSharesResource.query().$promise;
        }

        getPlanGrantNamingRulesPromise(planId) {
            const planGrantNamingRulesResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/GrantNamingRules', { id: planId });
            return planGrantNamingRulesResource.query().$promise;
        }

        getPlanProvisionsPromise(planId) {
            const planProvisionsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/PlanProvisions', { id: planId });
            return planProvisionsResource.query().$promise;
        }

        getPlanFMVDefinitionsPromise(planId) {
            const planFMVDefinitionsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/FairMarketValueDefinitions', { id: planId });
            return planFMVDefinitionsResource.query().$promise;
        }

        getPlanRoundingRulesPromise(planId) {
            const planRoundingRulesResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/RoundingRuleDefinitions', { id: planId });
            return planRoundingRulesResource.query().$promise;
        }

        getPlanTaxPaymentConfigsPromise(planId) {
            const planTaxPaymentConfigsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/TaxPaymentConfigurations', { id: planId });
            return planTaxPaymentConfigsResource.query().$promise;
        }

        getPlanDEUConfigsPromise(planId) {
            const planDEUConfigsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/DividendEquivalentConfigurations', { id: planId });
            return planDEUConfigsResource.query().$promise;
        }

        getPlanTerminationConfigsPromise(planId) {
            const planTerminationConfigsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/TerminationConfigurations', { id: planId });
            return planTerminationConfigsResource.query().$promise;
        }

        getPlanExercisePaymentShareElectionsPromise(planId) {
            const planExercisePaymentShareElectionsResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id/ExercisePaymentShareElections', { id: planId });
            const actualPromise = planExercisePaymentShareElectionsResource.query().$promise;
            return actualPromise;
        }

        getPlanExercisePackageList() {
            const planRsc = this.gatewaySvc.createResource('/EM/api/plan/exercisepackages');
            const deferredValue = this.$q.defer();
            const actualPromise = planRsc.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        updatePlan(plan) {
            const updatePlanResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: plan.id }, false);
            return updatePlanResource.update(plan).$promise;
        }

        createPlan(plan) {
            const createPlanResource = this.gatewaySvc.createResource('/EM/api/plan');
            return createPlanResource.set(plan).$promise;
        }

        deletePlan(planId) {
            const deletePlanResource = this.gatewaySvc.createResourceWithParams('/EM/api/plan/detail/:id', { id: planId }, false);
            return deletePlanResource.delete().$promise;
        }
    }

    (function () {
        angular.module("settings.plans")
            .service("planGatewaySvc", PlanGetawayService);

    })();

}