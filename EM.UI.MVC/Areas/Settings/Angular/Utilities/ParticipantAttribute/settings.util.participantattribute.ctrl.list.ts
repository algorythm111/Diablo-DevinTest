namespace settings.utilities {
    class ParticipantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "participantAttributeSvc", "$state", "uiAlertsService", "$localStorage"];
        datasourcepromise: any;
        pageName = "Participant Attributes";
        selectedParticipantAttributes: IParticipantAttributeGet[];
        spinner = {
            active: true
        };
        columnDefs: uiGrid.IColumnDef[];
        viewDetail: any;
        actionList: Readonly<uic.types.ICallbackAction[]>;
        refreshAfterDelDirFn: Function;
        constructor(private utilitiesMainSvc: MainUtilitiesService, private participantAttributeSvc: ParticipantAttributeService, private $state: ng.ui.IStateService, private uiAlertsService: uic.UiAlertsService) {
            this.datasourcepromise = this.participantAttributeSvc.getParticipantAttributes();
            // Transforming data to show in grid
            this.datasourcepromise.then((participantAttributes) => {
                for (let participantAttribute of participantAttributes.data) {
                    this.dataTransformOnGrid(participantAttribute);
                }
            });

            this.uiAlertsService.clearAlerts();
            this.pageName = "Participant Attributes";
            this.$state = $state;
            this.selectedParticipantAttributes = [];
            this.actionList = [
                {
                    displayName: "Save",
                    action: this.saveReordering,
                    safeForReadOnly: false
                },
                {
                    displayName: "Create New",
                    action: this.addNew,
                    safeForReadOnly: false
                }
            ];
            this.spinner = {
                active: true
            };
            this.columnDefs = [
                { field: 'name', displayName: 'NAME', visible: true },
                { field: 'description', displayName: 'DESCRIPTION', visible: true },
                { field: 'isTracked', displayName: 'TRACKED', visible: true, cellFilter: "friendlyBoolFilter" },
                { field: 'securityMatrixEnabled', displayName: 'SECURITY MATRIX', visible: true, cellFilter: "friendlyBoolFilter" },
                { field: 'disable', displayName: 'DISABLE', visible: true, cellFilter: "friendlyBoolFilter" },
                { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
            ];

            utilitiesMainSvc.isInitialized.intialized = true;

            this.viewDetail = function (rowEntity) {
                $state.go("ParticipantAttribute.Details", { id: rowEntity.id });
            }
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
                paData = participantAttributesData.data.filter(pa => pa.isDirty).map(pa => {
                    return {
                        id: pa.id,
                        displayOrder: pa.displayOrder
                    }
                });
                this.participantAttributeSvc.updateParticipantAttributeReordering(paData).then((result) => {
                    if (result.successful) {
                        participantAttributesData.data.map(pa => pa.isDirty = false);
                        this.uiAlertsService.createSavedAlert();
                    }
                }).catch((error) => {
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