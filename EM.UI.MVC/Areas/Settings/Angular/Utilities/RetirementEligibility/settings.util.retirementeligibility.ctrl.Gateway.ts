(function () {
    'use strict';

    angular.module('settings.util').service('retirementEligibilityGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["gatewaySvc"];
    function gatewaySvcFunction(gatewaySvc) {
        let me = this;
        me.getRules = function () {
            let getRulesPromise = gatewaySvc.createResource('/EM/api/retirementeligibility/rules');
            return getRulesPromise.query().$promise;
        }
        me.getRule = function (ruleId) {
            let getRulePromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: ruleId });
            return getRulePromise.query().$promise;
        }

        me.createRule = function (rule) {
            let createRulePromise = gatewaySvc.createResource('/EM/api/tax/items/detail');
            return createRulePromise.set(rule).$promise;
        }

        me.updateRule = function (rule) {
            let updateRulePromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: rule.id });
            return updateRulePromise.update(rule).$promise;
        }
    }

})();