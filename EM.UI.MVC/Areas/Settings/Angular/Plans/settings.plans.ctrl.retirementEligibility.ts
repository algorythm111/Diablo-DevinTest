namespace settings.plans {

    class SettingsPlansReController {

        newRule: IRule;
        newRulePriority: number;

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
        }

        get unassignedRules() {
            return this.planService.rules?.filter(r => {
                return !this.planService.planDetail.planRules?.map(rule => rule.ruleUID).includes(r.ruleUID);
            });
        }

        addRule = () => {
            this.uiAlertsService.clearAlerts();
            if (!this.newRule) {
                this.uiAlertsService.addDanger("No Rule is selected");
                return;
            }
            if (!this.newRulePriority) {
                this.uiAlertsService.addDanger("Priority should be assigned");
                return;
            }
            let priorityExists = this.planService.planDetail.planRules?.find(r => r.priority == this.newRulePriority);
            if (priorityExists) {
                this.uiAlertsService.addDanger("Priority " + this.newRulePriority + " is already being used");
                return;
            }
            this.planService.planDetail.planRules.push({
                ...this.newRule,
                priority: this.newRulePriority
            });
            this.newRule = null;
            this.newRulePriority = null;
        }

        removeRule = (ruleUID) => {
            this.planService.planDetail.planRules = this.planService.planDetail.planRules.filter(r => {
                return r.ruleUID != ruleUID;
            });
        }
    }
    (function () {
        angular.module('settings.plans')
            .controller('settingsPlansReController', SettingsPlansReController);

    })();
}