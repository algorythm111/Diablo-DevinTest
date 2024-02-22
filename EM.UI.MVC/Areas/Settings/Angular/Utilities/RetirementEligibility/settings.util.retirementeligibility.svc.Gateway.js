"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RetirementEligibilityGatewayService = /** @class */ (function () {
            function RetirementEligibilityGatewayService(gatewaySvc) {
                this.gatewaySvc = gatewaySvc;
                this.createRule = function (rule) {
                    var createRulePromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules');
                    return createRulePromise.set(rule).$promise;
                };
                this.updateRule = function (rule) {
                    var updateRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/:id', { id: rule.id });
                    return updateRulePromise.update(rule).$promise;
                };
            }
            //Methods: Public
            RetirementEligibilityGatewayService.prototype.getRules = function () {
                var getRulesPromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules');
                return getRulesPromise.query().$promise;
            };
            RetirementEligibilityGatewayService.prototype.getRule = function (ruleUId) {
                debugger;
                var getRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/:ruleUID', { ruleUID: ruleUId.toUpperCase() });
                return getRulePromise.query().$promise;
            };
            RetirementEligibilityGatewayService.$inject = ['gatewaySvc'];
            return RetirementEligibilityGatewayService;
        }());
        utilities.RetirementEligibilityGatewayService = RetirementEligibilityGatewayService;
        angular.module('settings.util')
            .service('retirementEligibilityGatewaySvc', RetirementEligibilityGatewayService);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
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
//# sourceMappingURL=settings.util.retirementeligibility.svc.Gateway.js.map