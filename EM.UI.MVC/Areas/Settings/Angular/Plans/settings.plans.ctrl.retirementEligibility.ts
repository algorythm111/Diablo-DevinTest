namespace settings.plans {

    class SettingsPlansReController {

        newRule: IRule;
        toggleAllText: string;

        dummy = '' as string;

        public static readonly $inject = [
            'planSvc',
            'uiAlertsService',
            '$uibModal'
        ];

        get planService() {
            return this.planSvc;
        }

        constructor(
            private planSvc: PlanService,
            private uiAlertsService: uic.UiAlertsService,
            private $uibModal: ng.ui.bootstrap.IModalService,
        ) {
            this.planService.validationContext.activeForm = 'RetirementEligibility';
            this.toggleAllText = 'Expand All';
        }

        private participantAttribute(index) {
            this.planService.participantAttributes = this.planService.planRules[index].participantAttributes;
            let modalInstance =this.$uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Plans/settings.plans.tmpl.participantAttributePopUp.html',
                controller: 'settingsplanREParticipantAttributeController',
                controllerAs: 'ctrl',
                size: 'lg'
            });
            modalInstance.result.then(result => console.log("result", result)
                ,reason => console.log("reason", reason));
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
            let attributes = this.planService.allRuleDetails.filter(eachRule => eachRule.ruleUID === this.newRule.ruleUID)[0]?.participantAttributes;
            attributes?.forEach(
                (each) => {
                    let paDropdownValues = this.planService.getSelectedCategoryValues(each.participantAttributeId);
                    paDropdownValues.then(result1 => {
                        each.participantAttributeDropdownValues = result1.map(x => x.participantAttributeValue);
                    }).catch((err) => {
                        console.log(err);
                    });
                });
            this.newRule.participantAttributes = attributes;
            this.newRule.attributesText = this.planService.convertAttributeToText(attributes);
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