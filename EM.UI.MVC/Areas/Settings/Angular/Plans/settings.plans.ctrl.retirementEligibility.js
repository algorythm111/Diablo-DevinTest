"use strict";
var __assign = (this && this.__assign) || function () {
    __assign = Object.assign || function(t) {
        for (var s, i = 1, n = arguments.length; i < n; i++) {
            s = arguments[i];
            for (var p in s) if (Object.prototype.hasOwnProperty.call(s, p))
                t[p] = s[p];
        }
        return t;
    };
    return __assign.apply(this, arguments);
};
var settings;
(function (settings) {
    var plans;
    (function (plans) {
        var SettingsPlansReController = /** @class */ (function () {
            function SettingsPlansReController(planSvc, uiAlertsService) {
                var _this = this;
                this.planSvc = planSvc;
                this.uiAlertsService = uiAlertsService;
                this.dummy = '';
                this.toggleAll = function () {
                    if (_this.toggleAllText === 'Expand All') {
                        _this.toggleAllText = 'Collapse All';
                        _this.planService.planRules.forEach(function (r) { return r.isAccordianOpen = true; });
                    }
                    else {
                        _this.toggleAllText = 'Expand All';
                        _this.planService.planRules.forEach(function (r) { return r.isAccordianOpen = false; });
                    }
                };
                this.addRule = function () {
                    _this.uiAlertsService.clearAlerts();
                    if (!_this.newRule) {
                        _this.uiAlertsService.addDanger("No Rule is selected");
                        return;
                    }
                    _this.planService.planRules.push(__assign(__assign({}, _this.newRule), { priority: -1 }));
                    _this.newRule = null;
                };
                this.removeRule = function (ruleUID) {
                    _this.planService.planRules = _this.planService.planRules.filter(function (r) {
                        return r.ruleUID != ruleUID;
                    });
                };
                this.planService.validationContext.activeForm = 'RetirementEligibility';
                this.toggleAllText = 'Expand All';
            }
            Object.defineProperty(SettingsPlansReController.prototype, "planService", {
                get: function () {
                    return this.planSvc;
                },
                enumerable: false,
                configurable: true
            });
            Object.defineProperty(SettingsPlansReController.prototype, "showToggleAll", {
                get: function () {
                    var _a;
                    return ((_a = this.planService.planRules) === null || _a === void 0 ? void 0 : _a.length) > 1;
                },
                enumerable: false,
                configurable: true
            });
            Object.defineProperty(SettingsPlansReController.prototype, "unassignedRules", {
                get: function () {
                    var _this = this;
                    var _a;
                    return (_a = this.planService.rules) === null || _a === void 0 ? void 0 : _a.filter(function (r) {
                        var _a;
                        return !((_a = _this.planService.planRules) === null || _a === void 0 ? void 0 : _a.map(function (rule) { return rule.ruleUID; }).includes(r.ruleUID));
                    });
                },
                enumerable: false,
                configurable: true
            });
            SettingsPlansReController.$inject = [
                'planSvc',
                'uiAlertsService'
            ];
            return SettingsPlansReController;
        }());
        (function () {
            angular.module('settings.plans')
                .controller('settingsPlansReController', SettingsPlansReController);
        })();
    })(plans = settings.plans || (settings.plans = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.plans.ctrl.retirementEligibility.js.map