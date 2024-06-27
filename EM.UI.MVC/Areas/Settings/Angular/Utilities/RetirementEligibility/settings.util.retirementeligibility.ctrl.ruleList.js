"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RuleListController = /** @class */ (function () {
            function RuleListController($scope, utilitiesMainService, retirementEligibilitySvc, $state, uiAlertsService) {
                var _this = this;
                this.$scope = $scope;
                this.utilitiesMainService = utilitiesMainService;
                this.uiAlertsService = uiAlertsService;
                this.selectedRetirementEligibility = [];
                this.spinnerStatus = { active: true };
                this.setScopeWatchers = function () {
                    _this.currentScope.$watch('ctrl.selectedRetirementEligibility', function () {
                        var selectedRE = _this.selectedRetirementEligibility;
                        if (selectedRE && selectedRE.length === 0) {
                            var action = _this.actionList.find(function (x) { return x.displayName.toLowerCase() === "recalculate"; });
                            action.disabled = true;
                        }
                        else {
                            var action = _this.actionList.find(function (x) { return x.displayName.toLowerCase() === "recalculate"; });
                            action.disabled = false;
                        }
                    });
                };
                this.addNew = function () {
                    _this.$state.go("RetirementEligibility.RuleDetails");
                };
                this.recalculate = function () {
                    var alert = {};
                    if (_this.selectedRetirementEligibility && _this.selectedRetirementEligibility.length > 0) {
                        var ruleUIds = _this.selectedRetirementEligibility.map(function (a) { return a.ruleUID; });
                        var recalculatePromise = _this.retirementEligibilityService.recalculateRules(ruleUIds);
                        //this.utilitiesMainService.isInitialized.intialized = false;
                        _this.spinnerStatus.active = true;
                        recalculatePromise.then(function (result) {
                            if (result.successful) {
                                _this.uiAlertsService.clearAlerts();
                                alert.type = "success";
                                alert.message = "Retirement Eligibilty recalculated sucessfully for " + _this.selectedRetirementEligibility.length + " rule(s).";
                                _this.uiAlertsService.addNewAlert(alert);
                            }
                        });
                        recalculatePromise.catch(function (err) {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.createErrorAlert(err);
                        });
                        recalculatePromise.finally(function () {
                            _this.spinnerStatus.active = false;
                            // this.utilitiesMainService.isInitialized.intialized = true;
                        });
                    }
                };
                utilitiesMainService.isInitialized.intialized = false;
                this.datasourcepromise = retirementEligibilitySvc.getRules();
                uiAlertsService.clearAlerts();
                this.retirementEligibilityService = retirementEligibilitySvc;
                // Transforming data to show in grid
                this.datasourcepromise.then(function (rules) {
                    for (var _i = 0, _a = rules.data; _i < _a.length; _i++) {
                        var rule = _a[_i];
                        rule.applicableAwardTypes = rule.companyRuleGrantTypeMappings.map(function (y) { return y.awardTypeName; }).sort().join(', ');
                        rule.applyToFRRE = rule.applyToFRRE ? 'Y' : 'N';
                        rule.applyToTaxationRE = rule.applyToTaxationRE ? 'Y' : 'N';
                        if (rule.ageRangeType)
                            rule.ageRangeType = (rule.ageRangeType == 'Y' ? ' Years' : (rule.ageRangeType == 'M' ? ' Months' : ' Days'));
                        if (rule.yearsOfServiceType)
                            rule.yearsOfServiceType = (rule.yearsOfServiceType == 'Y' ? ' Years' : (rule.yearsOfServiceType == 'M' ? ' Months' : ' Days'));
                        if (rule.grantHoldingPeriodType)
                            rule.grantHoldingPeriodType = (rule.grantHoldingPeriodType == 'Y' ? ' Years' : (rule.grantHoldingPeriodType == 'M' ? ' Months' : ' Days'));
                        if (rule.ageRangeTypeDerivation)
                            rule.ageRangeTypeDerivation = (rule.ageRangeTypeDerivation == 'Y' ? ' Years' : (rule.ageRangeTypeDerivation == 'M' ? ' Months' : ' Days'));
                        if (rule.yearsOfServiceTypeDerivation)
                            rule.yearsOfServiceTypeDerivation = (rule.yearsOfServiceTypeDerivation == 'Y' ? ' Years' : (rule.yearsOfServiceTypeDerivation == 'M' ? ' Months' : ' Days'));
                        if (rule.grantHoldingPeriodTypeDerivation)
                            rule.grantHoldingPeriodTypeDerivation = (rule.grantHoldingPeriodTypeDerivation == 'Y' ? ' Years' : (rule.grantHoldingPeriodTypeDerivation == 'M' ? ' Months' : ' Days'));
                        if (rule.grantDateSelectionType)
                            rule.grantDateSelectionType = rule.grantDateSelectionType == 'A' ? 'After' : (rule.grantDateSelectionType == 'B' ? ' Before' : '');
                    }
                });
                uiAlertsService.clearAlerts();
                this.pageName = "Rules";
                this.$state = $state;
                this.setScopeWatchers();
                this.actionList = [
                    {
                        displayName: "Create New",
                        action: this.addNew,
                        safeForReadOnly: false
                    },
                    {
                        displayName: "Recalculate",
                        action: this.recalculate,
                        disabled: true,
                        safeForReadOnly: false
                    }
                ];
                this.spinner = {
                    active: true
                };
                this.columnDefs = [
                    { field: 'ruleId', displayName: 'RULE ID', visible: true },
                    { field: 'applicableAwardTypes', displayName: 'APPLICABLE GRANT TYPES', visible: true },
                    { field: 'applyToFRRE', displayName: 'APPLY TO R.E', visible: true },
                    { field: 'applyToTaxationRE', displayName: 'APPLY TO TAXATION R.E', visible: true },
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
                    { field: 'grantDateSelectionType', displayName: 'GRANT DATE SELECTION TYPE', visible: true, filterCellFiltered: true, cellFilter: 'suffix:(row.entity.grantDate || entity.grantDate)' },
                    { field: 'grantDate', displayName: 'GRANT DATE', visible: false }
                ];
                this.utilitiesMainService.isInitialized.intialized = true;
                this.viewDetail = function (rowEntity) {
                    $state.go("RetirementEligibility.RuleDetails", { id: rowEntity.ruleUID });
                };
            }
            Object.defineProperty(RuleListController.prototype, "currentScope", {
                get: function () {
                    return this.$scope;
                },
                enumerable: false,
                configurable: true
            });
            RuleListController.$inject = ["$scope", "utilitiesMainSvc", "retirementEligibilitySvc", "$state", "uiAlertsService"];
            return RuleListController;
        }());
        angular.module("settings.util")
            .controller("utilRuleListController", RuleListController);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.ruleList.js.map