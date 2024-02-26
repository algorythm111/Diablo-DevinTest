"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var RuleDetailController = /** @class */ (function () {
            function RuleDetailController($scope, utilitiesMainService, retirementEligibilitySvc, validationService, stateParams, uiAlertsService, $uibModal, $state) {
                var _this = this;
                this.$scope = $scope;
                this.utilitiesMainService = utilitiesMainService;
                this.retirementEligibilitySvc = retirementEligibilitySvc;
                this.validationService = validationService;
                this.stateParams = stateParams;
                this.uiAlertsService = uiAlertsService;
                this.$uibModal = $uibModal;
                this.$state = $state;
                this.yearMonthDays = ["YEAR", "MONTH", "DAY"];
                this.selectedAgeRangeType = "YEAR";
                this.selectedGrantHoldingPeriodType = "YEAR";
                this.selectedYearsOfServiceType = "YEAR";
                this.selctedGrantTypes = [];
                this.years = [];
                this.months = [];
                this.days = [];
                this.validationContext = {
                    persistTabErrors: false,
                };
                this.saveChanges = function () {
                    //  this.persistRule(false);
                    debugger;
                    // let isValid = this.validationContext.isValid();
                    var alert = {};
                    //  if (isValid) {
                    _this.utilitiesMainService.isInitialized.intialized = false;
                    _this.uiAlertsService.createSavingAlert();
                    _this.currentScope.ruleDetailForm.$setPristine();
                    var savePromise;
                    _this.rule.companyRuleGrantTypeMappings = _this.selctedGrantTypes;
                    _this.rule.ageRangeType = _this.selectedAgeRangeType;
                    _this.rule.yearsOfServiceType = _this.selectedYearsOfServiceType;
                    _this.rule.grantHoldingPeriodType = _this.selectedGrantHoldingPeriodType;
                    if (_this.isCreatingNew) {
                        savePromise = _this.retirementEligibilitySvc.createRule(_this.rule);
                    }
                    else {
                        savePromise = _this.retirementEligibilitySvc.updateRule(_this.rule);
                    }
                    savePromise.then(function (result) {
                        if (result.successful) {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.createSavedAlert();
                            if (_this.isNewItem(_this.ruleUId)) {
                                _this.ruleUId = result.createdIds[0];
                            }
                            _this.loadData(_this.ruleUId);
                            _this.utilitiesMainService.isInitialized.intialized = true;
                        }
                    });
                    savePromise.catch(function (err) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createErrorAlert(err);
                    });
                    savePromise.finally(function () {
                        debugger;
                        _this.utilitiesMainService.isInitialized.intialized = true;
                    });
                    //} else {
                    //  this.uiAlertsService.clearAlerts();
                    //  alert.type = "danger";
                    //  alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                    //  this.uiAlertsService.addNewAlert(alert);
                    //    this.$scope.$broadcast("manualValidation", true);
                    // }
                };
                this.saveChangesAndExit = function () {
                    _this.persistRule(true);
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
                this.validationContext.persistTabErrors = false;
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
                    }
                ];
            }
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
                    _this.selectedAgeRangeType = _this.rule.ageRangeType;
                    _this.selectedYearsOfServiceType = _this.rule.yearsOfServiceType;
                    _this.selectedGrantHoldingPeriodType = _this.rule.grantHoldingPeriodType;
                    _this.selctedGrantTypes = _this.rule.companyRuleGrantTypeMappings;
                });
                getRetirementEligibilityPromise.finally(function () {
                    _this.utilitiesMainService.isInitialized.intialized = true;
                });
            };
            RuleDetailController.prototype.isValid = function () {
                return this.validationContext.ruleDetailForm;
            };
            ;
            RuleDetailController.prototype.persistRule = function (exitAfterSaving) {
                var _this = this;
                debugger;
                //let isValid = this.validationContext.isValid();
                var alert = {};
                // if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.ruleDetailForm.$setPristine();
                var savePromise;
                if (this.isCreatingNew) {
                    savePromise = this.retirementEligibilitySvc.createRule(this.rule);
                }
                else {
                    savePromise = this.retirementEligibilitySvc.updateRule(this.rule);
                }
                savePromise.then(function (result) {
                    if (result.successful) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createSavedAlert();
                        if (_this.isCreatingNew) {
                            _this.ruleUId = result.createdIds[0];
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
                // } else {
                //   this.uiAlertsService.clearAlerts();
                //  alert.type = "danger";
                //  alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                //  this.uiAlertsService.addNewAlert(alert);
                //  this.$scope.$broadcast("manualValidation", true);
            };
            ;
            RuleDetailController.prototype.deleteRule = function () {
                var deletePromise = this.retirementEligibilitySvc.deleteRule(this.ruleUId);
                deletePromise.then(function (result) {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                    }
                });
                deletePromise.catch(function (err) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                deletePromise.finally(function () {
                    this.utilitiesMainService.isInitialized.intialized = true;
                    this.loadData();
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
                "$state"
            ];
            return RuleDetailController;
        }());
        angular.module("settings.util")
            .controller("settingsUtilRuleDetailController", RuleDetailController);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.ruleDetail.js.map