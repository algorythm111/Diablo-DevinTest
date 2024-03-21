namespace settings.plans {

    class SettingsPlansReController {

        newRule: IRule;
        toggleAllText: string;

        dummy = '' as string;

        public static readonly $inject = [
            'planSvc',
            'uiAlertsService'
        ];

        get planService() {
            return this.planSvc;
        }

        constructor(
            private planSvc: PlanService,
            private uiAlertsService: uic.UiAlertsService
        ) {
            this.planService.validationContext.activeForm = 'RetirementEligibility';
            this.toggleAllText = 'Expand All';
        }

        get showToggleAll() {
            return this.planService.planRules?.length > 1; 
        }

        get unassignedRules() {
            return this.planService.rules?.filter(r => {
                return !this.planService.planRules?.map(rule => rule.ruleUID).includes(r.ruleUID);
            });
        }

        toggleAll = () => {
            if (this.toggleAllText === 'Expand All') {
                this.toggleAllText = 'Collapse All';
                this.planService.planRules.forEach(r => r.isAccordianOpen = true);
            } else {
                this.toggleAllText = 'Expand All';
                this.planService.planRules.forEach(r => r.isAccordianOpen = false);
            }
        }

        addRule = () => {
            this.uiAlertsService.clearAlerts();
            if (!this.newRule) {
                this.uiAlertsService.addDanger("No Rule is selected");
                return;
            }

            this.planService.planRules.push({
                ...this.newRule,
                priority: -1
            });
            this.newRule = null;
        }

        removeRule = (ruleUID) => {
            this.planService.planRules = this.planService.planRules.filter(r => {
                return r.ruleUID != ruleUID;
            });
        }
        
    }
    (function () {
        angular.module('settings.plans')
            .controller('settingsPlansReController', SettingsPlansReController);

    })();
}