"use strict";
(function () {
    'use strict';
    angular.module('settings.util').service('retirementEligibilityGatewaySvc', gatewaySvcFunction);
    gatewaySvcFunction.$inject = ["gatewaySvc"];
    function gatewaySvcFunction(gatewaySvc) {
        var me = this;
        me.getRules = function () {
            var getRulesPromise = gatewaySvc.createResource('/EM/api/retirementeligibility/rules');
            return getRulesPromise.query().$promise;
        };
        me.getRule = function (ruleId) {
            var getRulePromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: ruleId });
            return getRulePromise.query().$promise;
        };
        me.createRule = function (rule) {
            var createRulePromise = gatewaySvc.createResource('/EM/api/tax/items/detail');
            return createRulePromise.set(rule).$promise;
        };
        me.updateRule = function (rule) {
            var updateRulePromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: rule.id });
            return updateRulePromise.update(rule).$promise;
        };
    }
})();
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.Gateway.js.map