namespace settings.utilities {
    class ParticipantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "participantAttributeSvc", "$state", "uiAlertsService", "$localStorage"];
        datasourcepromise: any;
        pageName: string;
        selectedParticipantAttributes: any;
        spinner: any;
        columnDefs: any;
        viewDetail: any;
        formatDate: any;
        actionList: Readonly<uic.types.ICallbackAction[]>;
        $state: any;
        $localStorage: any;
        refreshAfterDelDirFn: Function;
        uiAlertsService: any;
        constructor(utilitiesMainSvc, private participantAttributeSvc, $state, uiAlertsService, $localStorage) {
            this.datasourcepromise = this.participantAttributeSvc.getParticipantAttributes();
            this.uiAlertsService = uiAlertsService;
            // Transforming data to show in grid
            this.datasourcepromise.then((participantAttributes) => {
                for (let participantAttribute of participantAttributes.data) {
                    this.dataTransformOnGrid(participantAttribute);
                }
            });

            this.uiAlertsService.clearAlerts();
            this.pageName = "Participant Attributes";
            this.$state = $state;
            this.$localStorage = $localStorage;
            this.selectedParticipantAttributes = [];
            this.actionList = [
                {
                    displayName: "Save",
                    action: this.saveReordering,
                    safeForReadOnly: false,
                    disabled: true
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
                { field: 'isTracked', displayName: 'TRACKED', visible: true },
                { field: 'securityMatrixEnabled', displayName: 'SECURITY MATRIX', visible: true },
                { field: 'disable', displayName: 'DISABLE', visible: true },
                { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
            ];

            utilitiesMainSvc.isInitialized.intialized = true;

            this.viewDetail = function (rowEntity) {
                $state.go("ParticipantAttribute.Details", { id: rowEntity.id });
            }
            this.formatDate = (value) => {
                let date = value;
                let dateFormat = angular.isDefined(this.$localStorage.companyDateFormat) ? this.$localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
                let formattedDate = moment(date).format(dateFormat);
                return formattedDate;
            }
        }
        dataTransformOnGrid(participantAttribute: IParticipantAttributeGet) {
            if (participantAttribute.isTracked) participantAttribute.isTracked = participantAttribute.isTracked == 'Y' ? "Yes" : "No";
            if (participantAttribute.securityMatrixEnabled) participantAttribute.securityMatrixEnabled = participantAttribute.securityMatrixEnabled == 'Y' ? "Yes" : "No";
            if (participantAttribute.disable) participantAttribute.disable = participantAttribute.disable == 'Y' ? "Yes" : "No";
            if (participantAttribute.lastModDateTime) participantAttribute.lastModDateTime = this.formatDate(new Date(participantAttribute.lastModDateTime));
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
                        let saveButton = _.find(this.actionList, { displayName: "SAVE" });
                        if (angular.isDefined(saveButton)) {
                            saveButton.disabled = true;
                        }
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