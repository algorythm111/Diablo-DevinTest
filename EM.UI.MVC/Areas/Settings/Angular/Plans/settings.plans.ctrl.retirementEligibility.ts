namespace settings.plans {

    class SettingsPlansReController {

        newRule: IRule;
        toggleAllText: string;

        dummy = '' as string;
        userProfile: UserProfileLocalStorage;
        public static readonly $inject = [
            'planSvc',
            'uiAlertsService',
            '$localStorage'
        ];

        constructor(
            private planSvc: PlanService,
            private uiAlertsService: uic.UiAlertsService,
            private $localStorage: LocalStorageService,
        ) {
            this.planSvc.validationContext.activeForm = 'RetirementEligibility';
            this.toggleAllText = 'Expand All';
            this.userProfile = (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        get showToggleAll() {
            return this.planSvc.planRules?.length > 1;
        }

        get unassignedRules() {
            return this.planSvc.rules?.filter(r => {
                return !this.planSvc.planRules?.map(rule => rule.ruleUID).includes(r.ruleUID);
            });
        }

        get isUserRoleReadOnly() {
            return (this.userProfile && this.userProfile.securityLevel === 1) ? true : false
        }

        toggleAll = () => {
            if (this.toggleAllText === 'Expand All') {
                this.toggleAllText = 'Collapse All';
                this.planSvc.planRules.forEach(r => r.isAccordianOpen = true);
            } else {
                this.toggleAllText = 'Expand All';
                this.planSvc.planRules.forEach(r => r.isAccordianOpen = false);
            }
        }

        addRule = () => {
            this.uiAlertsService.clearAlerts();
            let apiresponse = 0;
            if (!this.newRule) {
                this.uiAlertsService.addDanger("No Rule is selected");
                return;
            }
            let attributes = this.planSvc.allRuleDetails.filter(eachRule => eachRule.ruleUID === this.newRule.ruleUID)[0]?.participantAttributes;
            if (attributes?.length === 0) {
                this.newRule.participantAttributes = attributes;
                this.planSvc.planRules.push({
                    ...this.newRule,
                    priority: -1
                });
                this.newRule = null;
            } else {
                attributes?.forEach(
                    (each) => {
                        let paDropdownValues = this.planSvc.getSelectedCategoryValues(each.participantAttributeId);
                        paDropdownValues.then(result1 => {
                            apiresponse++;
                            let allDropdownValuesFromAPI = [];
                            let unavailableSelectedValues = [];
                            let selectedValuesfromAPI = [];
                            result1.forEach(each => {
                                allDropdownValuesFromAPI.push({
                                    equityHolderAttributeValue: each.equityHolderAttributeValue,
                                    disabled: false
                                })
                            });
                            let unavailableValues = each.participantAttributeValues.filter(selectedValue =>
                                !allDropdownValuesFromAPI.some(val =>
                                    val.equityHolderAttributeValue === selectedValue));
                            unavailableValues.forEach(eachDelVal => {
                                unavailableSelectedValues.push({
                                    equityHolderAttributeValue: eachDelVal,
                                    disabled: true
                                })
                            });
                            each.participantAttributeDropdownValues = [...allDropdownValuesFromAPI, ...unavailableSelectedValues];
                            each.participantAttributeValues.filter(selectedValue => {
                                let valueAvailable = allDropdownValuesFromAPI.find(val => val.equityHolderAttributeValue === selectedValue);
                                if (valueAvailable) {
                                    selectedValuesfromAPI.push({
                                        equityHolderAttributeValue: valueAvailable.equityHolderAttributeValue,
                                        disabled: false
                                    });
                                } else {
                                    selectedValuesfromAPI.push({
                                        equityHolderAttributeValue: selectedValue,
                                        disabled: true
                                    });
                                }
                            });
                            each.participantAttributeValues = selectedValuesfromAPI;
                        })
                            .catch((err) => {
                                apiresponse++;
                            });
                        paDropdownValues.finally(() => {
                            if (apiresponse === attributes.length) {
                                this.newRule.participantAttributes = attributes;
                                this.planSvc.planRules.push({
                                    ...this.newRule,
                                    priority: -1
                                });
                                this.newRule = null;
                            }
                        });
                    });
            }

        }

        removeRule = (ruleUID) => {
            this.planSvc.planRules = this.planSvc.planRules.filter(r => {
                return r.ruleUID != ruleUID;
            });
        }

    }
    (function () {
        angular.module('settings.plans')
            .controller('settingsPlansReController', SettingsPlansReController);

    })();
}