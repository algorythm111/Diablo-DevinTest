namespace settings.plans {

    class SettingsPlansReController {

        newRule: IRule;
        toggleAllText: string;

        dummy = '' as string;
        userProfile: UserProfileLocalStorage;
        public static readonly $inject = [
            'planSvc',
            'uiAlertsService',
            '$localStorage',
            '$uibModal'
        ];

        constructor(
            private readonly planSvc: PlanService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $localStorage: LocalStorageService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService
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

        public cleanProrationSetting() {
            delete this.planSvc.prorationSettings;
            const setting = this.planSvc.planRetirementEligibilitySetting;
            if (setting != null) {
                Object.keys(setting).forEach(key => {
                    if (key !== 'planId' && key !== 'tranchesProRate') {
                        delete setting[key as keyof typeof setting];
                    }
                });
            }
        }

        public openProrationSettings = () => {
            this.uiAlertsService.clearAlerts();
            const instance: ng.ui.bootstrap.IModalInstanceService = this.$uibModal.open({
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/prorationModal.html",
                controller: 'ProrationController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                size: 'xl-auto',
                keyboard: true,
                resolve: {
                    prorationSettings: () => this.planSvc.prorationSettings,
                    retirementElgibilityOptionDisabled: () => false,
                    usePerformancePeriodOptionDisabled: () => false,
                },
            });

            instance.result.then((result: ProrationSettings) => {
                this.planSvc.prorationSettings = result;
                this.mapToREProrationSettings();
            });
        }

        private readonly mapToREProrationSettings = () => {
            this.planSvc.planRetirementEligibilitySetting.constantRatioOf = this.planSvc.prorationSettings.ratio == "Constant" ? this.planSvc.prorationSettings.constantProrationOf : null;
            this.planSvc.planRetirementEligibilitySetting.prorationType = this.planSvc.prorationSettings.ratio;
            this.planSvc.planRetirementEligibilitySetting.tranchesProRateType = this.planSvc.prorationSettings.tranchesToProrate;
            const proRateTypeMap: { [key: string]: TranchesToProrateType } = {
                'A': 'GrantLevelAll',
                'F': 'FutureUnvested',
                'C': 'Current'
            };

            this.planSvc.planRetirementEligibilitySetting.tranchesProRateType = proRateTypeMap[this.planSvc.planRetirementEligibilitySetting.tranchesProRateType];
            this.planSvc.planRetirementEligibilitySetting.numeratorRounding = this.planSvc.prorationSettings.numerator.rounding;
            this.planSvc.planRetirementEligibilitySetting.numeratorStartDate = this.planSvc.prorationSettings.numerator.startDate;
            this.planSvc.planRetirementEligibilitySetting.numeratorStartDateType = this.planSvc.prorationSettings.numerator.startDateType;
            this.planSvc.planRetirementEligibilitySetting.numeratorEndDate = this.planSvc.prorationSettings.numerator.endDateType;
            this.planSvc.planRetirementEligibilitySetting.denominatorRounding = this.planSvc.prorationSettings.denominator.rounding;
            this.planSvc.planRetirementEligibilitySetting.denominatorStartDate = this.planSvc.prorationSettings.denominator.startDate;
            this.planSvc.planRetirementEligibilitySetting.denominatorStartDateType = this.planSvc.prorationSettings.denominator.startDateType;
            this.planSvc.planRetirementEligibilitySetting.denominatorEndDate = this.planSvc.prorationSettings.denominator.endDate;
            this.planSvc.planRetirementEligibilitySetting.denominatorEndDateType = this.planSvc.prorationSettings.denominator.endDateType;
            this.planSvc.planRetirementEligibilitySetting.monthsConstant = this.planSvc.prorationSettings.monthsConstant;
            this.planSvc.planRetirementEligibilitySetting.includeEndDateInProrationPeriod = this.planSvc.prorationSettings.includeEndDateInProrationPeriod;
        }

    }
    (function () {
        angular.module('settings.plans')
            .controller('settingsPlansReController', SettingsPlansReController);

    })();
}