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
                    rule.applyToTaxFicaRE = rule.applyToTaxFicaRE ? 'Y' : 'N';
                    if (rule.ageRangeFrom) rule.ageRangeFromDtl = rule.ageRangeFrom + (rule.ageRangeType == 'Y' ? ' year(s)' : (rule.ageRangeType == 'M' ? ' month(s)' : ' day(s)'));
                    if (rule.ageRangeTo) rule.ageRangeToDtl = rule.ageRangeTo + (rule.ageRangeType == 'Y' ? ' year(s)' : (rule.ageRangeType == 'M' ? ' month(s)' : ' day(s)'));
                    if (rule.yearsOfServiceFrom) rule.yearsOfServiceFromDtl = rule.yearsOfServiceFrom + (rule.yearsOfServiceType == 'Y' ? ' year(s)' : (rule.yearsOfServiceType == 'M' ? ' month(s)' : ' day(s)'));
                    if (rule.yearsOfServiceTo) rule.yearsOfServiceToDtl = rule.yearsOfServiceTo + (rule.yearsOfServiceType == 'Y' ? ' year(s)' : (rule.yearsOfServiceType == 'M' ? ' month(s)' : ' day(s)'));
                    if (rule.grantHoldingPeriodFrom) rule.grantHoldingPeriodFromDtl = rule.grantHoldingPeriodFrom + (rule.grantHoldingPeriodType == 'Y' ? ' year(s)' : (rule.grantHoldingPeriodType == 'M' ? ' month(s)' : ' day(s)'));
                    if (rule.grantHoldingPeriodTo) rule.grantHoldingPeriodToDtl = rule.grantHoldingPeriodTo + (rule.grantHoldingPeriodType == 'Y' ? ' year(s)' : (rule.grantHoldingPeriodType == 'M' ? ' month(s)' : ' day(s)'));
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
                { field: 'applyToTaxFicaRE', displayName: 'APPLY TO TAX/FICA R.E DATE', visible: true },
                { field: 'ageRangeFromDtl', displayName: 'AGE FROM', visible: false },
                { field: 'ageRangeToDtl', displayName: 'AGE TO', visible: false },
                { field: 'yearsOfServiceFromDtl', displayName: 'YEARS OF SERVICE FROM', visible: false },
                { field: 'yearsOfServiceToDtl', displayName: 'YEARS OF SERVICE TO', visible: false },
                { field: 'grantHoldingPeriodFromDtl', displayName: 'GRANT HOLDING PERIOD FROM', visible: false },
                { field: 'grantHoldingPeriodToDtl', displayName: 'GRANT HOLDING PERIOD TO', visible: false },
                { field: 'employeeGroup', displayName: 'EMPLOYEEGROUP', visible: false }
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