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
                this.addRule = function () {
                    var _a;
                    _this.uiAlertsService.clearAlerts();
                    if (!_this.newRule) {
                        _this.uiAlertsService.addDanger("No Rule is selected");
                        return;
                    }
                    if (!_this.newRulePriority) {
                        _this.uiAlertsService.addDanger("Priority should be assigned");
                        return;
                    }
                    var priorityExists = (_a = _this.planService.planDetail.planRules) === null || _a === void 0 ? void 0 : _a.find(function (r) { return r.priority == _this.newRulePriority; });
                    if (priorityExists) {
                        _this.uiAlertsService.addDanger("Priority " + _this.newRulePriority + " is already being used");
                        return;
                    }
                    _this.planService.planDetail.planRules.push(__assign(__assign({}, _this.newRule), { priority: _this.newRulePriority }));
                    _this.newRule = null;
                    _this.newRulePriority = null;
                };
                this.removeRule = function (ruleUID) {
                    _this.planService.planDetail.planRules = _this.planService.planDetail.planRules.filter(function (r) {
                        return r.ruleUID != ruleUID;
                    });
                };
                this.planService.validationContext.activeForm = 'RetirementEligibility';
            }
            Object.defineProperty(SettingsPlansReController.prototype, "planService", {
                get: function () {
                    return this.planSvc;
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
                        return !((_a = _this.planService.planDetail.planRules) === null || _a === void 0 ? void 0 : _a.map(function (rule) { return rule.ruleUID; }).includes(r.ruleUID));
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