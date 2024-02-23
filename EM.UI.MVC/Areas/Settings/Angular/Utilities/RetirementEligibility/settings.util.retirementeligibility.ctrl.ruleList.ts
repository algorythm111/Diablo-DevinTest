(function() {
    'use strict';

    angular.module('settings.util').controller('utilRuleListController', ctrlFn);
    ctrlFn.$inject = ["utilitiesMainSvc", "retirementEligibilitySvc", "$state", "uiAlertsService"];
    function ctrlFn(utilitiesMainSvc, retirementEligibilitySvc, $state, uiAlertsService) {
        let vm = this;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.datasourcepromise = retirementEligibilitySvc.getRules();

        // Transforming data to show in grid
        vm.datasourcepromise.then((rules) => {
            for (let rule of rules.data) {
                rule.applicableAwardTypes = rule.companyRuleGrantTypeMappings.map(y => y.awardTypeName).sort().join(', ');
                rule.applyToFRRE = rule.applyToFRRE ? 'Y' : 'N';
                rule.applyToTaxFicaRE = rule.applyToTaxFicaRE ? 'Y' : 'N';
                if (rule.ageRangeFrom) rule.ageRangeFromDtl = rule.ageRangeFrom?.replace('|', 'years ').replace('|', 'months ') + 'days';
                if (rule.ageRangeTo) rule.ageRangeToDtl = rule.ageRangeTo?.replace('|', 'years ').replace('|', 'months ') + 'days';
                if (rule.yearsOfServiceFrom) rule.yearsOfServiceFromDtl = rule.yearsOfServiceFrom?.replace('|', 'Y ').replace('|', 'M ') + 'D';
                if (rule.yearsOfServiceTo) rule.yearsOfServiceToDtl = rule.yearsOfServiceTo?.replace('|', 'Y ').replace('|', 'M ') + 'D';
                if (rule.grantHoldingPeriodFrom) rule.grantHoldingPeriodFromDtl = rule.grantHoldingPeriodFrom?.replace('|', 'y ').replace('|', 'm ') + 'd';
                if (rule.grantHoldingPeriodTo) rule.grantHoldingPeriodToDtl = rule.grantHoldingPeriodTo?.replace('|', 'y ').replace('|', 'm ') + 'd';
            }
        });

        uiAlertsService.clearAlerts();
        vm.selectedTaxItems = [];
        vm.pageName = "Rules";

        vm.spinner = {
            active: true
        };
        vm.columnDefs = [
            { field: 'ruleId', displayName: 'RULE ID', visible: true},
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

        vm.viewDetail = function (rowEntity) {
            debugger;
            $state.go("RetirementEligibility.RuleDetails", { id: rowEntity.ruleUID });
        }

        vm.utilitiesMainService.isInitialized.intialized = true;
        vm.addNew = function() {
            $state.go("RetirementEligibility.RuleDetails");
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        vm.actionList = [
                {
                    displayName: "Create New",
                    action: vm.addNew,
                    safeForReadOnly: false
                }
        ];
    }

})();