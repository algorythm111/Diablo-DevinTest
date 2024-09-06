"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var ParticipantAttributeListController = /** @class */ (function () {
            function ParticipantAttributeListController(utilitiesMainSvc, participantAttributeSvc, $state, uiAlertsService) {
                var _this = this;
                this.utilitiesMainSvc = utilitiesMainSvc;
                this.participantAttributeSvc = participantAttributeSvc;
                this.$state = $state;
                this.uiAlertsService = uiAlertsService;
                this.pageName = "Participant Attributes";
                this.selectedParticipantAttributes = [];
                this.columnDefs = [
                    { field: 'name', displayName: 'NAME', visible: true },
                    { field: 'description', displayName: 'DESCRIPTION', visible: true },
                    { field: 'isTracked', displayName: 'TRACKED', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
                    { field: 'securityMatrixEnabled', displayName: 'SECURITY PARAMETER', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
                    { field: 'disable', displayName: 'DISABLE', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
                    { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
                ];
                this.viewDetail = function (rowEntity) {
                    _this.$state.go("ParticipantAttribute.Details", { id: rowEntity.id });
                };
                this.actionList = [
                    {
                        displayName: "Save",
                        action: function () { return _this.saveReordering(); },
                        safeForReadOnly: false
                    },
                    {
                        displayName: "Create New",
                        action: function () { return _this.addNew(); },
                        safeForReadOnly: false
                    }
                ];
                this.addNew = function () {
                    _this.$state.go("ParticipantAttribute.Details");
                };
                this.saveReordering = function () {
                    var paData;
                    _this.datasourcepromise.then(function (participantAttributesData) {
                        _this.uiAlertsService.clearAlerts();
                        _this.uiAlertsService.createSavingAlert();
                        paData = participantAttributesData.data.filter(function (pa) { return pa.isDirty; }).map(function (pa) {
                            return {
                                id: pa.id,
                                displayOrder: pa.displayOrder
                            };
                        });
                        _this.participantAttributeSvc.updateParticipantAttributeReordering(paData).then(function (result) {
                            if (result.successful) {
                                participantAttributesData.data.map(function (pa) { return pa.isDirty = false; });
                                _this.uiAlertsService.clearAlerts();
                                _this.uiAlertsService.createSavedAlert();
                            }
                        }).catch(function (error) {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.createErrorAlert(error);
                        });
                    });
                };
                this.uiAlertsService.clearAlerts(); //Clearing alert message on Participant-Attribute Tab loading if any exists from another Tab operation.
                this.datasourcepromise = this.participantAttributeSvc.getParticipantAttributes();
                // Transforming data to show in grid
                this.datasourcepromise.then(function (participantAttributes) {
                    for (var _i = 0, _a = participantAttributes.data; _i < _a.length; _i++) {
                        var participantAttribute = _a[_i];
                        _this.dataTransformOnGrid(participantAttribute);
                    }
                });
                this.datasourcepromise.finally(function () {
                    _this.utilitiesMainSvc.isInitialized.intialized = true;
                });
            }
            ParticipantAttributeListController.prototype.dataTransformOnGrid = function (participantAttribute) {
                if (participantAttribute.isDirty)
                    participantAttribute.isDirty = false;
            };
            ParticipantAttributeListController.prototype.setRefreshAfterDelFn = function (directiveFn) {
                this.refreshAfterDelDirFn = directiveFn;
            };
            ParticipantAttributeListController.$inject = ["utilitiesMainSvc", "participantAttributeSvc", "$state", "uiAlertsService", "$localStorage"];
            return ParticipantAttributeListController;
        }());
        angular.module("settings.util")
            .controller("utilParticipantAttributeListController", ParticipantAttributeListController);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.participantattribute.ctrl.list.js.map