"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RetirementEligibilityService = /** @class */ (function () {
            function RetirementEligibilityService(retirementEligibilityGatewaySvc) {
                this.retirementEligibilityGatewaySvc = retirementEligibilityGatewaySvc;
                //TODO: Employee Group - Dummy Data only to test GUI will replace once API ready
                this.categories = ['Department', 'Alternate Email'];
                this.participantAttributes = [{ category: 'Department', values: ['USA', 'UK'] },
                    { category: 'Alternate Email', values: ['abc@test.com'] }];
            }
            //TODO: Employee Group -  Dummy Data only to test GUI will replace once API ready
            RetirementEligibilityService.prototype.getCategoryValues = function (category) {
                if (category === "Department")
                    return ['USA', 'UK', "INDIA"];
                else
                    return ['xyz@test.com', 'abc@test.com', 'test@test.com'];
            };
            RetirementEligibilityService.prototype.getGrantTypes = function () {
                var getGrantTypesPromise = this.retirementEligibilityGatewaySvc.getGrantTypes();
                return getGrantTypesPromise;
            };
            RetirementEligibilityService.prototype.getRules = function () {
                var getRulesPromise = this.retirementEligibilityGatewaySvc.getRules();
                return getRulesPromise;
            };
            RetirementEligibilityService.prototype.getRuleDetails = function (ruleId) {
                var getRuleDetailsPromise = this.retirementEligibilityGatewaySvc.getRule(ruleId);
                return getRuleDetailsPromise;
            };
            RetirementEligibilityService.prototype.createRule = function (rule) {
                var createRuleGatewaySvcPromise = this.retirementEligibilityGatewaySvc.createRule(rule);
                return createRuleGatewaySvcPromise;
            };
            RetirementEligibilityService.prototype.recalculateRules = function (rules) {
                var recalculateRuleGatewaySvcPromise = this.retirementEligibilityGatewaySvc.recalculateRules(rules);
                return recalculateRuleGatewaySvcPromise;
            };
            RetirementEligibilityService.prototype.updateRule = function (rule) {
                var updateRulePromise = this.retirementEligibilityGatewaySvc.updateRule(rule);
                return updateRulePromise;
            };
            RetirementEligibilityService.prototype.deleteRule = function (ruleId) {
                var deleteRulePromise = this.retirementEligibilityGatewaySvc.deleteRule(ruleId);
                return deleteRulePromise;
            };
            RetirementEligibilityService.$inject = [
                "retirementEligibilityGatewaySvc"
            ];
            return RetirementEligibilityService;
        }());
        utilities.RetirementEligibilityService = RetirementEligibilityService;
        angular.module('settings.util').service('retirementEligibilitySvc', RetirementEligibilityService);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.retirementeligibility.svc.Service.js.map