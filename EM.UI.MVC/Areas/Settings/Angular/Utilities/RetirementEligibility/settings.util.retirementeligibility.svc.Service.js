"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RetirementEligibilityService = /** @class */ (function () {
            function RetirementEligibilityService(retirementEligibilityGatewaySvc) {
                this.retirementEligibilityGatewaySvc = retirementEligibilityGatewaySvc;
                //TODO: Dummy Data only to test GUI will replace once API ready
                this.categories = ['Department', 'Alternate Email'];
                this.participantAttributes = [{ category: 'Department', values: ['USA', 'UK'] },
                    { category: 'Alternate Email', values: ['abc@test.com'] }];
            }
            //TODO: Dummy Data only to test GUI will replace once API ready
            RetirementEligibilityService.prototype.getCategoryValues = function (category) {
                if (category === "Department")
                    return ['USA', 'UK', "INDIA"];
                else
                    return ['xyz@test.com', 'abc@test.com', 'test@test.com'];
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
            RetirementEligibilityService.prototype.updateRule = function (rule) {
                var updateRulePromise = this.retirementEligibilityGatewaySvc.updateRule(rule);
                return updateRulePromise;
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
//(function () {
//    'use strict';
//    angular.module('settings.util').service('retirementEligibilitySvc', retirementEligibilitySvcFunction);
//    retirementEligibilitySvcFunction.$inject = ["retirementEligibilityGatewaySvc"];
//    function retirementEligibilitySvcFunction(retirementEligibilityGatewaySvc) {
//        let me = this;
//        me.isInitialized = { intialized: false };
//        //TODO: Dummy Data only to test GUI will replace once API ready
//        me.categories = ['Department', 'Alternate Email'];
//        me.participantAttributes = [{ category: 'Department', values: ['USA', 'UK'] },
//        { category: 'Alternate Email', values: ['abc@test.com'] }];
//        me.getCategoryValues = function (category) {
//            if (category === "Department")
//                return ['USA', 'UK', "INDIA"];
//            else
//                return ['xyz@test.com', 'abc@test.com', 'test@test.com']
//        }
//        me.getRules = function () {
//            let getRulesPromise = retirementEligibilityGatewaySvc.getRules();
//            return getRulesPromise;
//        }
//        me.getRuleDetails = function (ruleId) {
//            let getRuleDetailsPromise = retirementEligibilityGatewaySvc.getRule(ruleId);
//            return getRuleDetailsPromise;
//        }
//        me.createRule = function (rule) {
//            let createRuleGatewaySvcPromise = retirementEligibilityGatewaySvc.createRule(rule);
//            return createRuleGatewaySvcPromise;
//        }
//        me.updateRule = function (rule) {
//            let updateRulePromise = retirementEligibilityGatewaySvc.updateRule(rule);
//            return updateRulePromise;
//        }
//    }
//})();
//# sourceMappingURL=settings.util.retirementeligibility.svc.Service.js.map