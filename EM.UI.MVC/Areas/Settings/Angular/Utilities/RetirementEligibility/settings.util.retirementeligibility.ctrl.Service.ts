(function () {
    'use strict';

    angular.module('settings.util').service('retirementEligibilitySvc', retirementEligibilitySvcFunction);

    retirementEligibilitySvcFunction.$inject = ["retirementEligibilityGatewaySvc"];
    function retirementEligibilitySvcFunction(retirementEligibilityGatewaySvc) {
        let me = this;
        me.isInitialized = { intialized: false };
        me.participantAttributes = {};

        me.getRules = function () {
            let getRulesPromise = retirementEligibilityGatewaySvc.getRules();
            return getRulesPromise;
        }
        me.getRuleDetails = function (ruleId) {
            let getRuleDetailsPromise = retirementEligibilityGatewaySvc.getRule(ruleId);
            return getRuleDetailsPromise;
        }

        me.createRule = function (rule) {
            let createRuleGatewaySvcPromise = retirementEligibilityGatewaySvc.createRule(rule);
            return createRuleGatewaySvcPromise;
        }

        me.updateRule = function (rule) {
            var updateRulePromise = retirementEligibilityGatewaySvc.updateRule(rule);
            return updateRulePromise;
        }

    }

})();