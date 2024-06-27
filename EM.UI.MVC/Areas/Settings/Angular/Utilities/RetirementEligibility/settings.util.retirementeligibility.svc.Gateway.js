"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RetirementEligibilityGatewayService = /** @class */ (function () {
            function RetirementEligibilityGatewayService(gatewaySvc) {
                this.gatewaySvc = gatewaySvc;
                this.reRuleUrl = '/em/api/retirementeligibility/rules';
                this.createRule = function (rule) {
                    var createRulePromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules/create');
                    return createRulePromise.set(rule).$promise;
                };
                this.recalculateRules = function (rules) {
                    var recalculateRulePromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules/update');
                    return recalculateRulePromise.set(rules).$promise;
                };
                this.updateRule = function (rule) {
                    var updateRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/update');
                    return updateRulePromise.update(rule).$promise;
                };
                this.deleteRule = function (ruleId) {
                    var deleteRulePromise = this.gatewaySvc.createResourceWithParams(this.reRuleUrl, { ruleId: ruleId.toUpperCase() });
                    return deleteRulePromise.delete().$promise;
                };
            }
            //Methods: Public
            RetirementEligibilityGatewayService.prototype.getGrantTypes = function () {
                var getGrantTypesPromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules/GetGrantTypes');
                return getGrantTypesPromise.query().$promise;
            };
            RetirementEligibilityGatewayService.prototype.getRules = function () {
                var getRulesPromise = this.gatewaySvc.createResource('/EM/api/RetirementEligibility/rules');
                return getRulesPromise.query().$promise;
            };
            RetirementEligibilityGatewayService.prototype.getRule = function (ruleUId) {
                var getRulePromise = this.gatewaySvc.createResourceWithParams('/EM/api/RetirementEligibility/rules/detail/?ruleUID=' + ruleUId.toUpperCase());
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
//# sourceMappingURL=settings.util.retirementeligibility.svc.Gateway.js.map