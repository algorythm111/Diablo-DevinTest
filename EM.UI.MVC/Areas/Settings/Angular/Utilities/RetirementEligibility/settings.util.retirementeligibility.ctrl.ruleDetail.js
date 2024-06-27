"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RuleDetailController = /** @class */ (function () {
            function RuleDetailController($scope, utilitiesMainService, retirementEligibilitySvc, validationService, stateParams, uiAlertsService, $uibModal, $state, $confirm) {
                var _this = this;
                this.$scope = $scope;
                this.utilitiesMainService = utilitiesMainService;
                this.retirementEligibilitySvc = retirementEligibilitySvc;
                this.validationService = validationService;
                this.stateParams = stateParams;
                this.uiAlertsService = uiAlertsService;
                this.$uibModal = $uibModal;
                this.$state = $state;
                this.$confirm = $confirm;
                this.yearMonthDays = this.getYearMonthDays("");
                this.grantDateTypes = [{ key: "B", value: "BEFORE", placeholder: "" }, { key: "A", value: "AFTER", placeholder: "" }];
                this.applyToFR = true;
                this.applyToTaxation = true;
                this.selectedAgeRangeType = this.getYearMonthDays("Y")[0];
                this.selectedGrantHoldingPeriodType = this.getYearMonthDays("Y")[0];
                this.selectedServicePeriodType = this.getYearMonthDays("Y")[0];
                this.selectedAgeRangeTypeDerivation = this.getYearMonthDays("Y")[0];
                this.selectedGrantHoldingPeriodTypeDerivation = this.getYearMonthDays("Y")[0];
                this.selectedServicePeriodTypeDerivation = this.getYearMonthDays("Y")[0];
                this.validationContext = {};
                this.selectedGrantDateType = this.grantDateTypes[0];
                this.validateDisabled = function (fromVal) {
                    var result = !(fromVal != null && fromVal >= 0);
                    return result;
                };
                this.validateRequiredTo = function (fromVal) {
                    var result = !!(fromVal != null && fromVal >= 0);
                    return result;
                };
                this.validateRequiredFrom = function () {
                    var rule = _this.rule;
                    if (rule) {
                        if ((rule.ageRangeFrom != null && rule.ageRangeFrom >= 0
                            || rule.grantHoldingPeriodFrom != null && rule.grantHoldingPeriodFrom >= 0
                            || rule.yearsOfServiceFrom != null && rule.yearsOfServiceFrom >= 0)) {
                            return _this.validateRequired(rule);
                        }
                        else
                            return true;
                    }
                };
                this.saveChanges = function () {
                    _this.persistRule(false);
                };
                this.saveChangesAndExit = function () {
                    _this.persistRule(true);
                };
                this.isValid = function () {
                    //multiselect require case
                    if (!_this.selectedGrantTypes || _this.selectedGrantTypes.length == 0) {
                        _this.selectedGrantTypes = [];
                        return false;
                    }
                    return _this.validationContext.ruleDetailForm;
                };
                this.limitTo = function (event, maxLength) {
                    if (event.target.value.length == maxLength)
                        event.preventDefault();
                };
                this.savePromise = function () {
                    var savePromise;
                    _this.rule.companyRuleGrantTypeMappings = _this.selectedGrantTypes;
                    _this.handleFromAndTo();
                    _this.rule.applyToFRRE = _this.applyToFR;
                    _this.rule.applyToTaxationRE = _this.applyToTaxation;
                    if (_this.grantDate)
                        _this.rule.grantDateSelectionType = _this.selectedGrantDateType.key;
                    else {
                        _this.rule.grantDateSelectionType = null;
                        _this.selectedGrantDateType = null;
                    }
                    _this.rule.grantDate = _this.grantDate;
                    if (_this.isCreatingNew)
                        savePromise = _this.retirementEligibilitySvc.createRule(_this.rule);
                    else
                        savePromise = _this.retirementEligibilitySvc.updateRule(_this.rule);
                    return savePromise;
                };
                //Handle From and To
                this.handleFromAndTo = function () {
                    if (_this.rule.ageRangeTo)
                        _this.rule.ageRangeType = _this.selectedAgeRangeType.key;
                    if (_this.rule.yearsOfServiceTo)
                        _this.rule.yearsOfServiceType = _this.selectedServicePeriodType.key;
                    if (_this.rule.grantHoldingPeriodTo)
                        _this.rule.grantHoldingPeriodType = _this.selectedGrantHoldingPeriodType.key;
                    if (_this.rule.ageRangeDerivation)
                        _this.rule.ageRangeTypeDerivation = _this.selectedAgeRangeTypeDerivation.key;
                    if (_this.rule.yearsOfServiceDerivation)
                        _this.rule.yearsOfServiceTypeDerivation = _this.selectedServicePeriodTypeDerivation.key;
                    if (_this.rule.grantHoldingPeriodDerivation)
                        _this.rule.grantHoldingPeriodTypeDerivation = _this.selectedGrantHoldingPeriodTypeDerivation.key;
                    if (_this.rule.ageRangeTo == 0)
                        _this.rule.ageRangeTo = null;
                    if (_this.rule.yearsOfServiceFrom != 0 && _this.rule.yearsOfServiceTo == 0)
                        _this.rule.yearsOfServiceTo = null;
                    if (_this.rule.grantHoldingPeriodFrom != 0 && _this.rule.grantHoldingPeriodTo == 0)
                        _this.rule.grantHoldingPeriodTo = null;
                };
                this.deleteRule = function () {
                    _this.delete();
                };
                this.exitWithoutSaving = function () {
                    _this.$state.go("RetirementEligibility", {}, { reload: true });
                };
                this.ruleUId = stateParams === null || stateParams === void 0 ? void 0 : stateParams.id;
                utilitiesMainService.isInitialized.intialized = false;
                uiAlertsService.clearAlerts();
                this.isCreatingNew = this.isNewItem(this.ruleUId);
                this.attributes = this.retirementEligibilitySvc.participantAttributes;
                this.attributesText = this.convertAttributeToText(this.attributes);
                var grantTypePromise = this.retirementEligibilitySvc.getGrantTypes();
                grantTypePromise.then(function (result) {
                    _this.grantTypes = result.data;
                });
                if (!this.isNewItem(this.ruleUId)) {
                    this.loadData(this.ruleUId);
                }
                this.setScopeWatchers();
                this.actionList = [
                    {
                        displayName: "Save",
                        action: this.saveChanges,
                        safeForReadOnly: false
                    },
                    {
                        displayName: "Save & Exit",
                        action: this.saveChangesAndExit,
                        safeForReadOnly: false
                    },
                    {
                        displayName: "Exit Without Saving",
                        action: this.exitWithoutSaving
                    },
                    {
                        displayName: "Delete",
                        action: this.deleteRule,
                        safeForReadOnly: false
                    }
                ];
                ///Removing the Delete action button from create flow.
                if (this.isCreatingNew) {
                    this.actionList = this.actionList.filter(function (f) { return f.displayName !== "Delete"; });
                }
            }
            RuleDetailController.prototype.getYearMonthDays = function (key) {
                var yearMonthDays = [{ key: "Y", value: "YEARS", placeholder: "Years" }, { key: "M", value: "MONTHS", placeholder: "Months" },
                    { key: "D", value: "DAYS", placeholder: "Days" }];
                if (key) {
                    return yearMonthDays.filter(function (val) {
                        return val.key === key;
                    });
                }
                return yearMonthDays;
            };
            Object.defineProperty(RuleDetailController.prototype, "currentScope", {
                get: function () {
                    return this.$scope;
                },
                enumerable: false,
                configurable: true
            });
            RuleDetailController.prototype.setScopeWatchers = function () {
                var _this = this;
                this.currentScope.$watch('ruleDetailForm.$valid', function (value) {
                    if (!angular.isUndefined(value)) {
                        _this.validationContext.ruleDetailForm = value;
                    }
                });
                this.currentScope.$on("manualValidation", function () {
                    _this.validationService.setFormDirty(_this.currentScope.ruleDetailForm);
                });
            };
            RuleDetailController.prototype.participantAttribute = function () {
                var _this = this;
                var modalInstance = this.$uibModal.open({
                    templateUrl: "/EM/Areas/Settings/Angular/Utilities/RetirementEligibility/settings.util.retirementeligibility.tmpl.participantAttribute.html",
                    controller: "settingsUtilParticpantAttributeController",
                    controllerAs: 'ctrl',
                    size: 'lg',
                });
                modalInstance.result.then(function (result) {
                    if (result.updatedSuccessful) {
                        _this.attributes = result.attributes;
                        _this.attributesText = _this.convertAttributeToText(_this.attributes);
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createSavedAlert();
                    }
                });
            };
            RuleDetailController.prototype.loadData = function (ruleUId) {
                var _this = this;
                this.utilitiesMainService.isInitialized.intialized = false;
                var getRetirementEligibilityPromise = this.retirementEligibilitySvc.getRuleDetails(ruleUId);
                getRetirementEligibilityPromise.then(function (result) {
                    _this.rule = result.data;
                    _this.selectedAgeRangeType = _this.getYearMonthDays(_this.rule.ageRangeType)[0];
                    ;
                    _this.selectedServicePeriodType = _this.getYearMonthDays(_this.rule.yearsOfServiceType)[0];
                    _this.selectedGrantHoldingPeriodType = _this.getYearMonthDays(_this.rule.grantHoldingPeriodType)[0];
                    _this.selectedAgeRangeTypeDerivation = _this.getYearMonthDays(_this.rule.ageRangeTypeDerivation)[0];
                    ;
                    _this.selectedServicePeriodTypeDerivation = _this.getYearMonthDays(_this.rule.yearsOfServiceTypeDerivation)[0];
                    _this.selectedGrantHoldingPeriodTypeDerivation = _this.getYearMonthDays(_this.rule.grantHoldingPeriodTypeDerivation)[0];
                    _this.applyToFR = _this.rule.applyToFRRE;
                    _this.applyToTaxation = _this.rule.applyToTaxationRE;
                    _this.selectedGrantTypes = _this.rule.companyRuleGrantTypeMappings;
                    if (_this.rule.grantDateSelectionType)
                        _this.selectedGrantDateType = _this.grantDateTypes.filter(function (i) { return i.key === _this.rule.grantDateSelectionType; })[0];
                    if (_this.rule.grantDate)
                        _this.grantDate = new Date(_this.rule.grantDate);
                });
                getRetirementEligibilityPromise.finally(function () {
                    _this.utilitiesMainService.isInitialized.intialized = true;
                });
            };
            RuleDetailController.prototype.validateRequired = function (rule) {
                if ((rule.ageRangeTo != undefined && rule.ageRangeTo > 0)
                    && (rule.ageRangeFrom < 0 || rule.ageRangeFrom == undefined)) {
                    return true;
                }
                if ((rule.yearsOfServiceTo != undefined && rule.yearsOfServiceTo > 0)
                    && (rule.yearsOfServiceFrom < 0 || rule.yearsOfServiceFrom == undefined)) {
                    return true;
                }
                if ((rule.grantHoldingPeriodTo != undefined && rule.grantHoldingPeriodTo > 0)
                    && (rule.grantHoldingPeriodFrom < 0 || rule.grantHoldingPeriodFrom == undefined)) {
                    return true;
                }
                return false;
            };
            RuleDetailController.prototype.persistRule = function (exitAfterSaving) {
                var _this = this;
                var isValid = this.isValid();
                var alert = {};
                if (isValid) {
                    this.utilitiesMainService.isInitialized.intialized = false;
                    this.uiAlertsService.createSavingAlert();
                    this.currentScope.ruleDetailForm.$setPristine();
                    var savePromise = this.savePromise();
                    savePromise.then(function (result) {
                        if (result.successful) {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.createSavedAlert();
                            if (_this.isCreatingNew) {
                                _this.ruleUId = result.createdIds[0];
                                _this.rule.ruleUID = _this.ruleUId;
                                _this.isCreatingNew = false;
                            }
                            _this.loadData(_this.ruleUId);
                        }
                    });
                    savePromise.catch(function (err) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createErrorAlert(err);
                    });
                    savePromise.finally(function () {
                        _this.utilitiesMainService.isInitialized.intialized = true;
                        if (exitAfterSaving) {
                            _this.$state.go("RetirementEligibility", {}, { reload: true });
                        }
                    });
                }
                else {
                    this.uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                    this.uiAlertsService.addNewAlert(alert);
                    this.$scope.$broadcast("manualValidation", true);
                }
                ;
            };
            RuleDetailController.prototype.delete = function () {
                var _this = this;
                var ruleId = this.rule.ruleId;
                this.$confirm({ text: "Delete rule : ".concat(ruleId, " ?"), ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(function () {
                    _this.uiAlertsService.clearAlerts();
                    _this.uiAlertsService.createSavingAlert();
                    var deletePromise = _this.retirementEligibilitySvc.deleteRule(_this.ruleUId);
                    deletePromise.then(function (result) {
                        if (result.successful) {
                            _this.uiAlertsService.success("RE rule deleted: ".concat(ruleId));
                            _this.$state.go("RetirementEligibility", {}, { reload: true });
                        }
                    }).catch(function (err) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createErrorAlert(err);
                    });
                });
            };
            RuleDetailController.prototype.isNewItem = function (id) {
                this.utilitiesMainService.isInitialized.intialized = true;
                return !id;
            };
            RuleDetailController.prototype.convertAttributeToText = function (attributes) {
                var result = "";
                attributes.forEach(function (arrayItem) {
                    result += arrayItem.category + " - " + arrayItem.values.toString() + '\r\n';
                });
                return result;
            };
            RuleDetailController.$inject = [
                "$scope",
                "utilitiesMainSvc",
                "retirementEligibilitySvc",
                "validationService",
                "$stateParams",
                "uiAlertsService",
                "$uibModal",
                "$state",
                "$confirm"
            ];
            return RuleDetailController;
        }());
        angular.module("settings.util")
            .controller("settingsUtilRuleDetailController", RuleDetailController);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.ruleDetail.js.map