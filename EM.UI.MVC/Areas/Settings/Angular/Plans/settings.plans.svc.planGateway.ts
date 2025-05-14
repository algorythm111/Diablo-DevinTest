namespace settings.plans {

    export class PlanGetawayService {

        static readonly $inject = [
            "$resource",
            "gatewaySvc",
            "$q"
        ];

        constructor(
            private $resource,
            private gatewaySvc: GatewayService,
            private $q: ng.IQService
        ) { }

        getSecurityListPromise() {
            const securityListResource = this.gatewaySvc.createResource(`/EM/api/securities`);
            const deferredValue = this.$q.defer();
            const actualPromise = securityListResource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        getVestingTemplateListPromise() {
            const securityListResource = this.gatewaySvc.createResource('/em/api/award/vestingtemplates');
            const deferredValue = this.$q.defer();
            const actualPromise = securityListResource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        getPlanListPromise(includeProposed = false) {
            const planListResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan`, { includeProposed });
            const deferredValue = this.$q.defer();
            const actualPromise = planListResource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        getPlanDetailPromise(planId: number, isProposed?: boolean) {
            const planDetailResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}`, { isProposed });
            return planDetailResource.query().$promise;
        }

        getPlanReserveShareParametersPromise(planId: number, isProposed?: boolean) {
            const planReserveShareParametersResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/ReserveShareParameters`, { isProposed });
            return planReserveShareParametersResource.query().$promise;
        }

        getPlanReserveSharesPromise(planId: number, isProposed?: boolean) {
            const planReserveSharesResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/ReserveShares`, { isProposed });
            return planReserveSharesResource.query().$promise;
        }

        getPlanGrantNamingRulesPromise(planId: number, isProposed?: boolean) {
            const planGrantNamingRulesResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/GrantNamingRules`, { isProposed });
            return planGrantNamingRulesResource.query().$promise;
        }

        getPlanProvisionsPromise(planId: number, isProposed?: boolean) {
            const planProvisionsResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/PlanProvisions`, { isProposed });
            return planProvisionsResource.query().$promise;
        }

        getPlanFMVDefinitionsPromise(planId: number) {
            const planFMVDefinitionsResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/FairMarketValueDefinitions`, { id: planId });
            return planFMVDefinitionsResource.query().$promise;
        }

        getPlanRoundingRulesPromise(planId: number) {
            const planRoundingRulesResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/RoundingRuleDefinitions`, { id: planId });
            return planRoundingRulesResource.query().$promise;
        }

        getPlanTaxPaymentConfigsPromise(planId: number, isProposed?: boolean) {
            const planTaxPaymentConfigsResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/TaxPaymentConfigurations`, { isProposed });
            return planTaxPaymentConfigsResource.query().$promise;
        }

        getPlanDEUConfigsPromise(planId: number) {
            const planDEUConfigsResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/DividendEquivalentConfigurations`, { id: planId });
            return planDEUConfigsResource.query().$promise;
        }

        getPlanTerminationConfigsPromise(planId: number, isProposed?: boolean) {
            const planTerminationConfigsResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/TerminationConfigurations`, { isProposed });
            return planTerminationConfigsResource.query().$promise as Promise<any>;
        }

        getPlanExercisePaymentShareElectionsPromise(planId: number, isProposed?: boolean) {
            const planExercisePaymentShareElectionsResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/ExercisePaymentShareElections`, { isProposed });
            const actualPromise = planExercisePaymentShareElectionsResource.query().$promise;
            return actualPromise;
        }

        getPlanExercisePackageList() {
            const planRsc = this.gatewaySvc.createResource(`/EM/api/plan/exercisepackages`);
            const deferredValue = this.$q.defer();
            const actualPromise = planRsc.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        getPlanPourOver(planId: number) {
            const getPlanPourOverResource = this.gatewaySvc.createResource(`/EM/api/PourOver/${planId}`);
            return getPlanPourOverResource.query().$promise;
        }

        getPourOverActivityTypes() {
            const getPourOverActivityTypesResource = this.gatewaySvc.createResource(`/EM/api/PourOver/GetPourOverActivityTypes`);
            return getPourOverActivityTypesResource.query().$promise;
            }


        updatePlan(plan: IStockIncentivePlan) {
            const updatePlanResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${plan.id}`, {}, false);
            return updatePlanResource.update(plan).$promise;
        }

        createPlan(plan: IStockIncentivePlan) {
            const createPlanResource = this.gatewaySvc.createResource(`/EM/api/plan`);
            return createPlanResource.set(plan).$promise;
        }
        createSharePoolPourOver(pourOver) {
            const createSharePoolPourOverResource = this.gatewaySvc.createResource(`/EM/api/pourover`);
            return createSharePoolPourOverResource.set(pourOver).$promise;
        }

        convertProposedPlan(plan: IStockIncentivePlan): ng.IPromise<ISaveResult> {
            const createPlanResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/:id/convertProposed`, { id: plan.id });
            return createPlanResource.update(plan).$promise;
        }

        deletePlan(planId: number, isProposed?: boolean) {
            const deletePlanResource = this.gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}`, { isProposed }, false);
            return deletePlanResource.delete().$promise;
        }

        getCompanyRules() {
            const resource = this.gatewaySvc.createResource(`/EM/api/RetirementEligibility/rules`);
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        getPlanRules(planId: number) {
            const resource = this.gatewaySvc.createResourceWithParams(`/EM/api/RetirementEligibility/rules/Plan/GetPlanRules`, { planId: planId });
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then((result) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        savePlanRule(newRules: INewRule[], updatedRules: IUpdatedRule[], removedRules: IRemovedRule[], toRecalculateRE: boolean, planId: number, planRetirementEligibilitySetting: IPLanRetirementEligibilitySetting) {
            const savePlanRuleResource = this.gatewaySvc.createResourceWithParams(`/EM/api/RetirementEligibility/rules/Plan/AddRule`, {}, false);
            return savePlanRuleResource.set({ SavePlanRuleDTO: { newRules: newRules, updatedRules: updatedRules, removedRules: removedRules, IsToRecalculate: toRecalculateRE, StockOptionPlanId: planId }, planRetirementEligibilitySettingDTO: planRetirementEligibilitySetting }).$promise;
        }
        getSelectedCategoryValues = function (categoryid) {
            const getSelectedCategorValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/EquityHolderAttributeMapping/:id/participantValues', { id: categoryid }, true);
            return getSelectedCategorValuesPromise.query({ id: categoryid }).$promise;
        }

        getOptions = () => {
            const resource = this.gatewaySvc.createResource('/EM/api/equityholder/options');
            const promise = resource.query().$promise as Promise<any>;

            promise.then(x => {
                x.terminationTypes = this.gatewaySvc.propToArray(x.terminationTypes);
                return x;
            });

            return promise;
        }
    }

    (function () {
        angular.module("settings.plans")
            .service("planGatewaySvc", PlanGetawayService);

    })();

}
