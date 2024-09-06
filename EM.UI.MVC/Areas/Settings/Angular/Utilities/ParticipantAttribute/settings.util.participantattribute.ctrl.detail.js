"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var ParticipantAttributeDetailController = /** @class */ (function () {
            function ParticipantAttributeDetailController($scope, utilitiesMainService, participantAttributeSvc, validationService, stateParams, uiAlertsService, $uibModal, $state, $confirm) {
                var _this = this;
                this.$scope = $scope;
                this.utilitiesMainService = utilitiesMainService;
                this.participantAttributeSvc = participantAttributeSvc;
                this.validationService = validationService;
                this.stateParams = stateParams;
                this.uiAlertsService = uiAlertsService;
                this.$uibModal = $uibModal;
                this.$state = $state;
                this.$confirm = $confirm;
                this.isCreatingNew = false;
                this.validationContext = {};
                this.actionList = [
                    {
                        displayName: "Save",
                        action: function () { return _this.saveChanges(); },
                        safeForReadOnly: false
                    },
                    {
                        displayName: "Save & Exit",
                        action: function () { return _this.saveChangesAndExit(); },
                        safeForReadOnly: false
                    },
                    {
                        displayName: "Exit Without Saving",
                        action: function () { return _this.exitWithoutSaving(); }
                    },
                    {
                        displayName: "Delete",
                        action: function () { return _this.deleteParticipantAttribute(); },
                        safeForReadOnly: false,
                        hide: function () { return _this.isCreatingNew; }
                    }
                ];
                this.saveChanges = function () {
                    _this.persistParticipantAttribute(false);
                };
                this.saveChangesAndExit = function () {
                    _this.persistParticipantAttribute(true);
                };
                this.isValid = function () {
                    return _this.validationContext.participantAttributeDetailForm;
                };
                this.savePromise = function () {
                    var savePromise;
                    if (_this.isCreatingNew) {
                        savePromise = _this.participantAttributeSvc.createParticipantAttribute(_this.participantAttribute);
                    }
                    else {
                        _this.participantAttributeUpdate = {
                            description: _this.participantAttribute.description, disable: _this.participantAttribute.disable,
                            id: _this.participantAttributeId, isTracked: _this.participantAttribute.isTracked, name: _this.participantAttribute.name,
                            securityMatrixEnabled: _this.participantAttribute.securityMatrixEnabled
                        };
                        savePromise = _this.participantAttributeSvc.updateParticipantAttribute(_this.participantAttributeUpdate);
                    }
                    return savePromise;
                };
                this.exitWithoutSaving = function () {
                    _this.$state.go("ParticipantAttribute", {}, { reload: true });
                };
                this.deleteParticipantAttribute = function () {
                    _this.removeParticipantAttribute();
                };
                this.participantAttributeId = stateParams === null || stateParams === void 0 ? void 0 : stateParams.id;
                this.isCreatingNew = this.isNewItem(this.participantAttributeId);
                this.setScopeWatchers();
                if (!this.isNewItem(this.participantAttributeId)) {
                    this.loadData(this.participantAttributeId);
                }
            }
            ;
            Object.defineProperty(ParticipantAttributeDetailController.prototype, "currentScope", {
                get: function () {
                    return this.$scope;
                },
                enumerable: false,
                configurable: true
            });
            ParticipantAttributeDetailController.prototype.setScopeWatchers = function () {
                var _this = this;
                this.currentScope.$watch('participantAttributeDetailForm.$valid', function (value) {
                    if (!angular.isUndefined(value)) {
                        _this.validationContext.participantAttributeDetailForm = value;
                    }
                });
                this.currentScope.$on("manualValidation", function () {
                    _this.validationService.setFormDirty(_this.currentScope.participantAttributeDetailForm);
                });
            };
            ParticipantAttributeDetailController.prototype.loadData = function (participantAttributeId) {
                var _this = this;
                this.utilitiesMainService.isInitialized.intialized = false;
                var getparticipantAttributePromise = this.participantAttributeSvc.getParticipantAttribute(participantAttributeId);
                getparticipantAttributePromise.then(function (result) {
                    _this.participantAttribute = result;
                });
                getparticipantAttributePromise.finally(function () {
                    _this.utilitiesMainService.isInitialized.intialized = true;
                });
            };
            ParticipantAttributeDetailController.prototype.persistParticipantAttribute = function (exitAfterSaving) {
                var _this = this;
                var isValid = this.isValid();
                if (isValid) {
                    this.uiAlertsService.createSavingAlert();
                    this.currentScope.participantAttributeDetailForm.$setPristine();
                    var savePromise = this.savePromise();
                    savePromise.then(function (result) {
                        if (result.successful) {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.createSavedAlert();
                            if (exitAfterSaving) {
                                _this.$state.go("ParticipantAttribute", {}, { reload: true });
                                return;
                            }
                            if (_this.isCreatingNew) {
                                _this.participantAttributeId = result.createdIds[0];
                                _this.isCreatingNew = false;
                                _this.$state.go("ParticipantAttribute.Details", { id: result.createdIds[0] });
                                return;
                            }
                        }
                    });
                    savePromise.catch(function (err) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createErrorAlert(err);
                    });
                    savePromise.finally(function () {
                        _this.utilitiesMainService.isInitialized.intialized = true;
                    });
                }
                else {
                    this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.");
                    this.$scope.$broadcast("manualValidation", true);
                }
                ;
            };
            ParticipantAttributeDetailController.prototype.isNewItem = function (id) {
                this.utilitiesMainService.isInitialized.intialized = true;
                return !id;
            };
            ParticipantAttributeDetailController.prototype.removeParticipantAttribute = function () {
                var _this = this;
                this.$confirm({ text: "Delete Participant Attribute : ".concat(this.participantAttribute.name, " ?"), ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(function () {
                    _this.uiAlertsService.clearAlerts();
                    _this.uiAlertsService.createSavingAlert();
                    var deletePromise = _this.participantAttributeSvc.deleteParticipantAttribute(_this.participantAttributeId);
                    deletePromise.then(function (result) {
                        if (result.successful) {
                            _this.uiAlertsService.success("Participant Attribute deleted: ".concat(_this.participantAttribute.name));
                            _this.$state.go("ParticipantAttribute", {}, { reload: true });
                        }
                    }).catch(function (err) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createErrorAlert(err);
                    });
                });
            };
            ParticipantAttributeDetailController.$inject = [
                "$scope",
                "utilitiesMainSvc",
                "participantAttributeSvc",
                "validationService",
                "$stateParams",
                "uiAlertsService",
                "$uibModal",
                "$state",
                "$confirm"
            ];
            return ParticipantAttributeDetailController;
        }());
        angular.module("settings.util")
            .controller("settingsUtilParticipantAttributeDetailController", ParticipantAttributeDetailController);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.participantattribute.ctrl.detail.js.map