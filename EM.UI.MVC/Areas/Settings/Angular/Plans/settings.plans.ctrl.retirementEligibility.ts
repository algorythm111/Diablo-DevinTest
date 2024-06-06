namespace settings.plans {

    class SettingsPlansReController {

        newRule: IRule;
        toggleAllText: string;

        dummy = '' as string;
        userProfile: UserProfileLocalStorage;
        public static readonly $inject = [
            'planSvc',
            'uiAlertsService',
            '$uibModal',
            '$localStorage'
        ];

        get planService() {
            return this.planSvc;
        }

        constructor(
            private planSvc: PlanService,
            private uiAlertsService: uic.UiAlertsService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $localStorage: LocalStorageService, 
        ) {
            this.planService.validationContext.activeForm = 'RetirementEligibility';
            this.toggleAllText = 'Expand All';
            this.userProfile = (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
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

        get isUserRoleReadOnly() {
            return (this.userProfile && this.userProfile.securityLevel === 1) ? true : false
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
            let apiresponse = 0;
            if (!this.newRule) {
                this.uiAlertsService.addDanger("No Rule is selected");
                return;
            }
            let attributes = this.planService.allRuleDetails.filter(eachRule => eachRule.ruleUID === this.newRule.ruleUID)[0]?.participantAttributes;
            if (attributes?.length === 0) {
                this.newRule.participantAttributes = attributes;
                this.newRule.attributesText = this.planService.formattAttributeToText(attributes);
                this.planService.planRules.push({
                    ...this.newRule,
                    priority: -1
                });
                this.newRule = null;
            } else {
                attributes?.forEach(
                    (each) => {
                        let paDropdownValues = this.planService.getSelectedCategoryValues(each.participantAttributeId);
                        paDropdownValues.then(result1 => {
                            apiresponse++;
                            let allDropdownValuesFromAPI = [];
                            let unavailableSelectedValues = [];
                            let selectedValuesfromAPI = [];
                            result1.forEach(each => {
                                allDropdownValuesFromAPI.push({
                                    participantAttributeValue: each.participantAttributeValue,
                                    disabled: false
                                })
                            });
                            let unavailableValues = each.participantAttributeValues.filter(selectedValue =>
                                !allDropdownValuesFromAPI.some(val =>
                                    val.participantAttributeValue === selectedValue));
                            unavailableValues.forEach(eachDelVal => {
                                unavailableSelectedValues.push({
                                    participantAttributeValue: eachDelVal,
                                    disabled: true
                                })
                            });
                            each.participantAttributeDropdownValues = [...allDropdownValuesFromAPI, ...unavailableSelectedValues];
                            each.participantAttributeValues.filter(selectedValue => {
                                let valueAvailable = allDropdownValuesFromAPI.find(val => val.participantAttributeValue === selectedValue);
                                if (valueAvailable) {
                                    selectedValuesfromAPI.push({
                                        participantAttributeValue: valueAvailable.participantAttributeValue,
                                        disabled: false
                                    });
                                } else {
                                    selectedValuesfromAPI.push({
                                        participantAttributeValue: selectedValue,
                                        disabled: true
                                    });
                                }
                            });
                            each.participantAttributeValues = selectedValuesfromAPI;
                        })
                            .catch((err) => {
                                apiresponse++;
                                console.log(err);
                            });
                        paDropdownValues.finally(() => {
                            if (apiresponse === attributes.length) {
                                this.newRule.participantAttributes = attributes;
                                this.newRule.attributesText = this.planService.formattAttributeToText(attributes);
                                this.planService.planRules.push({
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