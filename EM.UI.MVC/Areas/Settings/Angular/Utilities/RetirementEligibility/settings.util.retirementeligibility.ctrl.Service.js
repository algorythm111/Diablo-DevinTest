"use strict";
(function () {
    'use strict';
    angular.module('settings.util').service('retirementEligibilitySvc', retirementEligibilitySvcFunction);
    retirementEligibilitySvcFunction.$inject = ["retirementEligibilityGatewaySvc"];
    function retirementEligibilitySvcFunction(retirementEligibilityGatewaySvc) {
        var me = this;
        me.isInitialized = { intialized: false };
        me.participantAttributes = {};
        me.getRules = function () {
            var getRulesPromise = retirementEligibilityGatewaySvc.getRules();
            return getRulesPromise;
        };
        me.getRuleDetails = function (ruleId) {
            var getRuleDetailsPromise = retirementEligibilityGatewaySvc.getRule(ruleId);
            return getRuleDetailsPromise;
        };
        me.createRule = function (rule) {
            var createRuleGatewaySvcPromise = retirementEligibilityGatewaySvc.createRule(rule);
            return createRuleGatewaySvcPromise;
        };
        me.updateRule = function (rule) {
            var updateRulePromise = retirementEligibilityGatewaySvc.updateRule(rule);
            return updateRulePromise;
        };
    }
})();
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.Service.js.map