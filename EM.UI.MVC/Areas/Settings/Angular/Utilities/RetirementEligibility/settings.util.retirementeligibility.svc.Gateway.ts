namespace settings.utilities {
    export class RetirementEligibilityGatewayService {

        private reRuleUrl: string = '/em/api/retirementeligibility/rules';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getRules() {
            let getRulesPromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules');
            return getRulesPromise.query().$promise;
        }
        getRule(ruleUId) {
            debugger;
            let getRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/:ruleUID', { ruleUID: ruleUId.toUpperCase() });
            return getRulePromise.query().$promise;
        }

        createRule = function (rule) {
            let createRulePromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules');
            return createRulePromise.set(rule).$promise;
        }

        updateRule = function (rule) {
            let updateRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/:id', { id: rule.id });
            return updateRulePromise.update(rule).$promise;
        }

        deleteRule = function (ruleId) {
            let deleteRulePromise = this.gatewaySvc.createResourceWithParams(this.reRuleUrl, { ruleId: ruleId });
            return deleteRulePromise.delete().$promise;
        }

    }
    angular.module('settings.util')
        .service('retirementEligibilityGatewaySvc', RetirementEligibilityGatewayService);
}




//(function () {
//    'use strict';

//    angular.module('settings.util').service('retirementEligibilityGatewaySvc', gatewaySvcFunction);

//    gatewaySvcFunction.$inject = ["gatewaySvc"];
//    function gatewaySvcFunction(gatewaySvc) {
//        let me = this;
//        me.getRules = function () {
//            let getRulesPromise = gatewaySvc.createResource('/EM/api/tax/items');
//            return getRulesPromise.query().$promise;
//        }
//        me.getRule = function (ruleId) {
//            let getRulePromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: ruleId });
//            return getRulePromise.query().$promise;
//        }

//        me.createRule = function (rule) {
//            let createRulePromise = gatewaySvc.createResource('/EM/api/tax/items/detail');
//            return createRulePromise.set(rule).$promise;
//        }

//        me.updateRule = function (rule) {
//            let updateRulePromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: rule.id });
//            return updateRulePromise.update(rule).$promise;
//        }
//    }

//})();