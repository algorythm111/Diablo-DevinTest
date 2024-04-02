namespace settings.utilities {
    class RuleListController {
        public static readonly $inject = ["utilitiesMainSvc", "retirementEligibilitySvc", "$state", "uiAlertsService"];

        //utilitiesMainService: any;
        datasourcepromise: any;
        selectedTaxItems: any;
        pageName: string;
        spinner: any;
        columnDefs: any;
        viewDetail: any;
        actionList: Readonly<uic.types.ICallbackAction[]>;
        $state: any;
        constructor(utilitiesMainSvc, retirementEligibilitySvc, $state, uiAlertsService) {
            this.datasourcepromise = retirementEligibilitySvc.getRules();

            // Transforming data to show in grid
            this.datasourcepromise.then((rules) => {
                for (let rule of rules.data) {
                    rule.applicableAwardTypes = rule.companyRuleGrantTypeMappings.map(y => y.awardTypeName).sort().join(', ');
                    rule.applyToFRRE = rule.applyToFRRE ? 'Y' : 'N';
                    rule.applyToTaxationRE = rule.applyToTaxationRE ? 'Y' : 'N';
                    if (rule.ageRangeType) rule.ageRangeType = (rule.ageRangeType == 'Y' ? ' Years' : (rule.ageRangeType == 'M' ? ' Months' : ' Days'));
                    if (rule.yearsOfServiceType) rule.yearsOfServiceType =  (rule.yearsOfServiceType == 'Y' ? ' Years' : (rule.yearsOfServiceType == 'M' ? ' Months' : ' Days'));
                    if (rule.grantHoldingPeriodType) rule.grantHoldingPeriodType =  (rule.grantHoldingPeriodType == 'Y' ? ' Years' : (rule.grantHoldingPeriodType == 'M' ? ' Months' : ' Days'));
                    if (rule.ageRangeTypeDerivation) rule.ageRangeTypeDerivation =  (rule.ageRangeTypeDerivation == 'Y' ? ' Years' : (rule.ageRangeTypeDerivation == 'M' ? ' Months' : ' Days'));
                    if (rule.yearsOfServiceTypeDerivation) rule.yearsOfServiceTypeDerivation = (rule.yearsOfServiceTypeDerivation == 'Y' ? ' Years' : (rule.yearsOfServiceTypeDerivation == 'M' ? ' Months' : ' Days'));
                    if (rule.grantHoldingPeriodTypeDerivation) rule.grantHoldingPeriodTypeDerivation = (rule.grantHoldingPeriodTypeDerivation == 'Y' ? ' Years' : (rule.grantHoldingPeriodTypeDerivation == 'M' ? ' Months' : ' Days'));
                }
            });

            uiAlertsService.clearAlerts();
            this.selectedTaxItems = [];
            this.pageName = "Rules";
            this.$state = $state;
            this.actionList = [
                {
                    displayName: "Create New",
                    action: this.addNew,
                    safeForReadOnly: false
                }
            ];
            this.spinner = {
                active: true
            };
            this.columnDefs = [
                { field: 'ruleId', displayName: 'RULE ID', visible: true },
                { field: 'applicableAwardTypes', displayName: 'APPLICABLE GRANT TYPES', visible: true },
                { field: 'applyToFRRE', displayName: 'APPLY TO R.E DATE', visible: true },
                { field: 'applyToTaxationRE', displayName: 'TAXATION R.E DATE', visible: true },
                { field: 'ageRangeFrom', displayName: 'AGE FROM', visible: false, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.ageRangeType || entity.ageRangeType)' },
                { field: 'ageRangeTo', displayName: 'AGE TO', visible: false, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.ageRangeType || entity.ageRangeType)' },
                { field: 'ageRangeType', displayName: 'AGE UNIT', visible: false },
                { field: 'yearsOfServiceFrom', displayName: 'SERVICE PERIOD FROM', visible: false },
                { field: 'yearsOfServiceTo', displayName: 'SERVICE PERIOD TO', visible: false },
                { field: 'yearsOfServiceType', displayName: 'SERVICE PERIOD UNIT', visible: false },
                { field: 'grantHoldingPeriodFrom', displayName: 'GRANT HOLDING PERIOD FROM', visible: false },
                { field: 'grantHoldingPeriodTo', displayName: 'GRANT HOLDING PERIOD TO', visible: false },
                { field: 'grantHoldingPeriodType', displayName: 'GRANT HOLDING PERIOD UNIT', visible: false },
                { field: 'participantAttribute', displayName: 'PARTICIPANT ATTRIBUTE', visible: false },
                { field: 'ageRangeDerivation', displayName: 'AGE DERIVATION', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.ageRangeTypeDerivation || entity.ageRangeTypeDerivation)' },
                { field: 'ageRangeTypeDerivation', displayName: 'AGE RANGE DERIVATION UNIT', visible: false },
                { field: 'yearsOfServiceDerivation', displayName: 'SERVICE PERIOD DERIVATION', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.yearsOfServiceTypeDerivation || entity.yearsOfServiceTypeDerivation)' },
                { field: 'yearsOfServiceTypeDerivation', displayName: 'SERVICE PERIOD DERIVATION UNIT', visible: false },
                { field: 'grantHoldingPeriodDerivation', displayName: 'GRANT HOLDING PERIOD DERIVATION', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.grantHoldingPeriodTypeDerivation || entity.grantHoldingPeriodTypeDerivation)' },
                { field: 'grantHoldingPeriodTypeDerivation', displayName: 'GRANT HOLDING PERIOD DERIVATION UNIT', visible: false },
                { field: 'grantdate', displayName: 'GRANT DATE', visible: true },
                { field: 'GrantDateSelectionType', displayName: 'GRANT DATE SELECTION TYPE', visible: true }
            ];

            utilitiesMainSvc.isInitialized.intialized = true;

            this.viewDetail = function (rowEntity) {
                $state.go("RetirementEligibility.RuleDetails", { id: rowEntity.ruleUID });
            }
        }

        addNew = () => {
            this.$state.go("RetirementEligibility.RuleDetails");
        }

    }

    angular.module("settings.util")
        .controller("utilRuleListController", RuleListController);
}