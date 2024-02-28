"use strict";
var settings;
(function (settings) {
    var plans;
    (function (plans) {
        var SettingsPlansReController = /** @class */ (function () {
            function SettingsPlansReController(planSvc) {
                this.planSvc = planSvc;
                this.test = 'hello121';
                this.planService.validationContext.activeForm = 'RetirementEligibility';
                this.planService.rules = [
                    {
                        ruleUId: '1',
                        ruleId: 'Rule004',
                        ageRange: '18-65',
                        yearsOfService: '5-20',
                        grantHoldPeriod: '1-10',
                        applicableGrantTypes: 'ISO, NQSO',
                        applyToRE: true,
                        applyToTaxFicaRE: false,
                        ageDerivation: 'Derived from age calculation',
                        yearsOfServiceDerivation: 'Derived from years of service calculation',
                        grantHoldingPeriodDerivation: 'Derived from grant holding period calculation'
                    },
                    {
                        ruleUId: '2',
                        ruleId: 'Rule002',
                        ageRange: '21-60',
                        yearsOfService: '3-15',
                        grantHoldPeriod: '2-8',
                        applicableGrantTypes: 'RSU, SAR',
                        applyToRE: false,
                        applyToTaxFicaRE: true,
                        ageDerivation: 'Derived from age calculation',
                        yearsOfServiceDerivation: 'Derived from years of service calculation',
                        grantHoldingPeriodDerivation: 'Derived from grant holding period calculation'
                    }
                ];
            }
            Object.defineProperty(SettingsPlansReController.prototype, "planService", {
                get: function () {
                    return this.planSvc;
                },
                enumerable: false,
                configurable: true
            });
            Object.defineProperty(SettingsPlansReController.prototype, "unassignedRules", {
                get: function () {
                    return this.planService.rules;
                },
                enumerable: false,
                configurable: true
            });
            SettingsPlansReController.$inject = [
                'planSvc'
            ];
            return SettingsPlansReController;
        }());
        (function () {
            angular.module('settings.plans')
                .controller('settingsPlansReController', SettingsPlansReController);
        })();
    })(plans = settings.plans || (settings.plans = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.plans.ctrl.retirementEligibility.js.map