namespace settings.plans {

    class SettingsPlansReController {

        test = 'hello121' as any;
        newRule: IRule;
        newRulePriority: number;

        public static readonly $inject = [
            'planSvc'
        ];

        get planService() {
            return this.planSvc;
        }

        get unassignedRules() {
            return this.planService.rules.filter(r => {
                return !this.planService.planRules.map(rule => rule.ruleUId).includes(r.ruleUId);
            });
        }

        constructor(
            private planSvc: PlanService
        ) {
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
    }
    (function () {
        angular.module('settings.plans')
            .controller('settingsPlansReController', SettingsPlansReController);

    })();
}