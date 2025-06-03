namespace settings.utilities {
    class RuleListController {
        get currentScope() {
            return this.$scope as any;
        }
        public static readonly $inject = ["$scope", "utilitiesMainSvc", "retirementEligibilitySvc", "$state", "uiAlertsService"];

        datasourcepromise: any = [];
        selectedRetirementEligibility: any = [];
        pageName = "Rules";
        columnDefs: any = [];
        viewDetail: any = () => { };
        actionList: Readonly<uic.types.ICallbackAction[]>;
        spinnerStatus = { active: true };
        constructor(
            private $scope: ng.IScope,
            private utilitiesMainService: utilities.MainUtilitiesService,
            private retirementEligibilitySvc: utilities.RetirementEligibilityService,
            private $state: ng.ui.IStateService,
            private uiAlertsService: uic.UiAlertsService
        ) {
            this.datasourcepromise = retirementEligibilitySvc.getRules();
            uiAlertsService.clearAlerts();
            // Transforming data to show in grid
            this.datasourcepromise.then((rules) => {
                for (let rule of rules.data) {
                    rule.applicableAwardTypes = rule.companyRuleGrantTypeMappings.map(y => y.awardTypeName).sort().join(', ');
                    rule.applyToFRRE = rule.applyToFRRE;
                    rule.applyToTaxationRE = rule.applyToTaxationRE;
                    if (rule.participantAttributes && rule.participantAttributes.length > 0) {
                        rule.participantAttributesAndValues = rule.participantAttributes.map(attr => {
                            const name = attr.participantAttributeName || '';
                            const values = (attr.participantAttributeValues || []).join(', ');
                            return `${name}: ${values}`;
                        }).join('; ');
                    } else {
                        rule.participantAttributesAndValues = '';
                    }
                    if (rule.ageRangeType) rule.ageRangeType = (rule.ageRangeType == 'Y' ? ' Years' : (rule.ageRangeType == 'M' ? ' Months' : ' Days'));
                    if (rule.yearsOfServiceType) rule.yearsOfServiceType = (rule.yearsOfServiceType == 'Y' ? ' Years' : (rule.yearsOfServiceType == 'M' ? ' Months' : ' Days'));
                    if (rule.grantHoldingPeriodType) rule.grantHoldingPeriodType = (rule.grantHoldingPeriodType == 'Y' ? ' Years' : (rule.grantHoldingPeriodType == 'M' ? ' Months' : ' Days'));
                    if (rule.ageRangeTypeDerivation) rule.ageRangeTypeDerivation = (rule.ageRangeTypeDerivation == 'Y' ? ' Years' : (rule.ageRangeTypeDerivation == 'M' ? ' Months' : ' Days'));
                    if (rule.yearsOfServiceTypeDerivation) rule.yearsOfServiceTypeDerivation = (rule.yearsOfServiceTypeDerivation == 'Y' ? ' Years' : (rule.yearsOfServiceTypeDerivation == 'M' ? ' Months' : ' Days'));
                    if (rule.grantHoldingPeriodTypeDerivation) rule.grantHoldingPeriodTypeDerivation = (rule.grantHoldingPeriodTypeDerivation == 'Y' ? ' Years' : (rule.grantHoldingPeriodTypeDerivation == 'M' ? ' Months' : ' Days'));
                    if (rule.grantDateSelectionType) rule.grantDateSelectionType = rule.grantDateSelectionType == 'A' ? 'After' : (rule.grantDateSelectionType == 'B' ? ' Before' : '');
                }
            });

            this.actionList = [
                {
                    displayName: "Create New",
                    action: this.addNew,
                    safeForReadOnly: false
                },
                {
                    displayName: "Recalculate",
                    action: this.recalculate,
                    disabled: () => !this.selectedRetirementEligibility?.length,
                    safeForReadOnly: false
                }
            ];
            this.columnDefs = [
                { field: 'ruleId', displayName: 'RULE ID', visible: true },
                { field: 'applicableAwardTypes', displayName: 'APPLICABLE GRANT TYPES', visible: true },
                { field: 'applyToFRRE', displayName: 'APPLY TO R.E', visible: true, filter: { type: 'select' }, cellFilter: 'friendlyBoolToCharFilter', filterCellFiltered: true },
                { field: 'applyToTaxationRE', displayName: 'APPLY TO TAXATION R.E', visible: true, filter: { type: 'select' }, cellFilter: 'friendlyBoolToCharFilter', filterCellFiltered: true },
                { field: 'ageRangeFrom', displayName: 'AGE FROM', visible: false, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.ageRangeType || entity.ageRangeType)' },
                { field: 'ageRangeTo', displayName: 'AGE TO', visible: false, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.ageRangeType || entity.ageRangeType)' },
                { field: 'ageRangeType', displayName: 'AGE UNIT', visible: false },
                { field: 'yearsOfServiceFrom', displayName: 'PERIOD OF SERVICE FROM', visible: false },
                { field: 'yearsOfServiceTo', displayName: 'PERIOD OF SERVICE TO', visible: false },
                { field: 'yearsOfServiceType', displayName: 'PERIOD OF SERVICE UNIT', visible: false },
                { field: 'grantHoldingPeriodFrom', displayName: 'GRANT HOLDING PERIOD FROM', visible: false },
                { field: 'grantHoldingPeriodTo', displayName: 'GRANT HOLDING PERIOD TO', visible: false },
                { field: 'grantHoldingPeriodType', displayName: 'GRANT HOLDING PERIOD UNIT', visible: false },
                { field: 'ageRangeDerivation', displayName: 'AGE DERIVATION', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.ageRangeTypeDerivation || entity.ageRangeTypeDerivation)' },
                { field: 'ageRangeTypeDerivation', displayName: 'AGE RANGE DERIVATION UNIT', visible: false },
                { field: 'yearsOfServiceDerivation', displayName: 'PERIOD OF SERVICE DERIVATION', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.yearsOfServiceTypeDerivation || entity.yearsOfServiceTypeDerivation)' },
                { field: 'yearsOfServiceTypeDerivation', displayName: 'PERIOD OF SERVICE DERIVATION UNIT', visible: false },
                { field: 'grantHoldingPeriodDerivation', displayName: 'GRANT HOLDING PERIOD DERIVATION', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.grantHoldingPeriodTypeDerivation || entity.grantHoldingPeriodTypeDerivation)' },
                { field: 'grantHoldingPeriodTypeDerivation', displayName: 'GRANT HOLDING PERIOD DERIVATION UNIT', visible: false },
                { field: 'grantDateSelectionType', displayName: 'GRANT DATE SELECTION TYPE', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.grantDate || entity.grantDate)' },
                { field: 'grantDate', displayName: 'GRANT DATE', visible: false },
                { field: 'participantAttributesAndValues', displayName: 'PARTICIPANT ATTRIBUTES AND VALUES', visible: true }
            ];

            this.utilitiesMainService.isInitialized.intialized = true;

            this.viewDetail =  (rowEntity) => {
                $state.go("RetirementEligibility.RuleDetails", { id: rowEntity.ruleUID });
            }
        }
        addNew = () => {
            this.$state.go("RetirementEligibility.RuleDetails");
        }
        recalculate = () => {
            if (this.selectedRetirementEligibility?.length) {
                const ruleUIds = this.selectedRetirementEligibility.map(a => a.ruleUID);
                const recalculatePromise = this.retirementEligibilitySvc.recalculateRules(ruleUIds);
                this.spinnerStatus.active = true;
                recalculatePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success("Retirement Eligibility recalculated successfully for " + this.selectedRetirementEligibility.length + " rule(s).");
                    }
                });
                recalculatePromise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                recalculatePromise.finally(() => {
                    this.spinnerStatus.active = false;
                });
               
            }
        }

    }

    angular.module("settings.util")
        .controller("utilRuleListController", RuleListController);
}