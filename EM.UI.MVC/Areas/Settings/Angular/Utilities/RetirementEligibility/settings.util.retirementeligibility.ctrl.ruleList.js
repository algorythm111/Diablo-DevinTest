"use strict";
(function () {
    'use strict';
    angular.module('settings.util').controller('utilRuleListController', ctrlFn);
    ctrlFn.$inject = ["utilitiesMainSvc", "retirementEligibilitySvc", "$state", "uiAlertsService"];
    function ctrlFn(utilitiesMainSvc, retirementEligibilitySvc, $state, uiAlertsService) {
        var vm = this;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.datasourcepromise = retirementEligibilitySvc.getRules();
        // Transforming data to show in grid
        vm.datasourcepromise.then(function (rules) {
            var _a, _b, _c, _d, _e, _f;
            for (var _i = 0, _g = rules.data; _i < _g.length; _i++) {
                var rule = _g[_i];
                rule.applicableAwardTypes = rule.companyRuleGrantTypeMappings.map(function (y) { return y.awardTypeName; }).sort().join(', ');
                rule.applyToFRRE = rule.applyToFRRE ? 'Y' : 'N';
                rule.applyToTaxFicaRE = rule.applyToTaxFicaRE ? 'Y' : 'N';
                if (rule.ageRangeFrom)
                    rule.ageRangeFromDtl = ((_a = rule.ageRangeFrom) === null || _a === void 0 ? void 0 : _a.replace('|', 'years ').replace('|', 'months ')) + 'days';
                if (rule.ageRangeTo)
                    rule.ageRangeToDtl = ((_b = rule.ageRangeTo) === null || _b === void 0 ? void 0 : _b.replace('|', 'years ').replace('|', 'months ')) + 'days';
                if (rule.yearsOfServiceFrom)
                    rule.yearsOfServiceFromDtl = ((_c = rule.yearsOfServiceFrom) === null || _c === void 0 ? void 0 : _c.replace('|', 'Y ').replace('|', 'M ')) + 'D';
                if (rule.yearsOfServiceTo)
                    rule.yearsOfServiceToDtl = ((_d = rule.yearsOfServiceTo) === null || _d === void 0 ? void 0 : _d.replace('|', 'Y ').replace('|', 'M ')) + 'D';
                if (rule.grantHoldingPeriodFrom)
                    rule.grantHoldingPeriodFromDtl = ((_e = rule.grantHoldingPeriodFrom) === null || _e === void 0 ? void 0 : _e.replace('|', 'y ').replace('|', 'm ')) + 'd';
                if (rule.grantHoldingPeriodTo)
                    rule.grantHoldingPeriodToDtl = ((_f = rule.grantHoldingPeriodTo) === null || _f === void 0 ? void 0 : _f.replace('|', 'y ').replace('|', 'm ')) + 'd';
            }
        });
        uiAlertsService.clearAlerts();
        vm.selectedTaxItems = [];
        vm.pageName = "Rules";
        vm.spinner = {
            active: true
        };
        vm.columnDefs = [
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
        vm.viewDetail = function (rowEntity) {
            debugger;
            $state.go("RetirementEligibility.RuleDetails", { id: rowEntity.ruleUID });
        };
        vm.utilitiesMainService.isInitialized.intialized = true;
        vm.addNew = function () {
            $state.go("RetirementEligibility.RuleDetails");
        };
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
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.ruleList.js.map