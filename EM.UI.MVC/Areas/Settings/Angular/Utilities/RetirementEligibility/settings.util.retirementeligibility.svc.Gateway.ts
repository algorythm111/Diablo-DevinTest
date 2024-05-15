namespace settings.utilities {
    export class RetirementEligibilityGatewayService {

        private reRuleUrl: string = '/em/api/retirementeligibility/rules';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getGrantTypes() {
            let getGrantTypesPromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules/GetGrantTypes');
            return getGrantTypesPromise.query().$promise;
        }
        getRules() {
            let getRulesPromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules');
            return getRulesPromise.query().$promise;
        }
        getRule(ruleUId) {
            let getRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/detail/?ruleUID='+ ruleUId.toUpperCase());
            return getRulePromise.query().$promise;
        }

        createRule = function (rule) {
            let createRulePromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules/create');
            return createRulePromise.set(rule).$promise;
        }
        recalculateRules = function (rules) {
            let recalculateRulePromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules/update');
            return  recalculateRulePromise.set(rules).$promise;
        }
        updateRule = function (rule) {
            let updateRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/update');
            return updateRulePromise.update(rule).$promise;
        }

        deleteRule = function (ruleId) {
            let deleteRulePromise = this.gatewaySvc.createResourceWithParams(this.reRuleUrl, { ruleId: ruleId.toUpperCase() });
            return deleteRulePromise.delete().$promise;
        }
        getCategoryName = function () {
            let getCategoryNamePromise = this.gatewaySvc.createResource('/EM/api/ParticipantAttribute/names');
            console.log("from gateway12", getCategoryNamePromise, getCategoryNamePromise.query().$promise);

            return getCategoryNamePromise.query().$promise;
        }
        getSelectedCategoryValues = function (categoryid) {
            let getSelectedCategorValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/pamapping/:id/participantValues', { id: categoryid }, true);
            //console.log("from gateway", getSelectedCategorValuesPromise);
            getSelectedCategorValuesPromise.query({ id: categoryid }).$promise.then(d =>console.log("query",d));
            return getSelectedCategorValuesPromise.query({ id: categoryid }).$promise;
        }

    }
    angular.module('settings.util')
        .service('retirementEligibilityGatewaySvc', RetirementEligibilityGatewayService);
}