namespace settings.utilities {
    class ParticipantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "participantAttributeSvc", "$state", "uiAlertsService", "$localStorage"];
        datasourcepromise: any;
        pageName = "Participant Attributes";
        selectedParticipantAttributes: IParticipantAttributeGet[] = [];
        columnDefs: uiGrid.IColumnDef[] = [
            { field: 'name', displayName: 'NAME', visible: true },
            { field: 'description', displayName: 'DESCRIPTION', visible: true },
            { field: 'isTracked', displayName: 'TRACKED', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'securityMatrixEnabled', displayName: 'SECURITY PARAMETER', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'disable', displayName: 'DISABLE', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
        ];
        viewDetail = (rowEntity) => {
            this.$state.go("ParticipantAttribute.Details", { id: rowEntity.id });
        }
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveReordering(),
                safeForReadOnly: false
            },
            {
                displayName: "Create New",
                action: () => this.addNew(),
                safeForReadOnly: false
            }
        ];
        refreshAfterDelDirFn: Function;
        constructor(private utilitiesMainSvc: MainUtilitiesService, private participantAttributeSvc: ParticipantAttributeService, private $state: ng.ui.IStateService, private uiAlertsService: uic.UiAlertsService) {
            this.uiAlertsService.clearAlerts(); //Clearing alert message on Participant-Attribute Tab loading if any exists from another Tab operation.
            this.datasourcepromise = this.participantAttributeSvc.getParticipantAttributes();
            // Transforming data to show in grid
            this.datasourcepromise.then((participantAttributes) => {
                for (let participantAttribute of participantAttributes.data) {
                    this.dataTransformOnGrid(participantAttribute);
                }
            });
            this.datasourcepromise.finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        }
        dataTransformOnGrid(participantAttribute: IParticipantAttributeGet) {
            if (participantAttribute.isDirty) participantAttribute.isDirty = false;
        }

        addNew = () => {
            this.$state.go("ParticipantAttribute.Details");
        }

        saveReordering = () => {
            let paData;
            this.datasourcepromise.then((participantAttributesData) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                paData = participantAttributesData.data.filter(pa => pa.isDirty).map(pa => {
                    return {
                        id: pa.id,
                        displayOrder: pa.displayOrder
                    }
                });
                this.participantAttributeSvc.updateParticipantAttributeReordering(paData).then((result) => {
                    if (result.successful) {
                        participantAttributesData.data.map(pa => pa.isDirty = false);
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        let saveButton = _.find(this.actionList, { displayName: "SAVE" });
                        if (angular.isDefined(saveButton)) {
                            saveButton.disabled = true;
                        }
                    }                        
                }).catch((error) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(error);
                });
            });
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }
    }

    angular.module("settings.util")
        .controller("utilParticipantAttributeListController", ParticipantAttributeListController);
}