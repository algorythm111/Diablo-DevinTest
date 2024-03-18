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
        constructor(utilitiesMainSvc, participantAttributeSvc, $state, uiAlertsService, $localStorage) {
            this.datasourcepromise = participantAttributeSvc.getParticipantAttributes();

            // Transforming data to show in grid
            this.datasourcepromise.then((participantAttributes) => {
                for (let participantAttribute of participantAttributes.data) {
                    this.dataTransformOnGrid(participantAttribute);
                }
            });

            uiAlertsService.clearAlerts();
            this.pageName = "Participant Attributes";
            this.$state = $state;
            this.$localStorage = $localStorage;
            this.selectedParticipantAttributes = [];
            this.actionList = [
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
                { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "date:'MM/dd/yyyy'", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false }
            ];

            utilitiesMainSvc.isInitialized.intialized = true;

            this.viewDetail = function (rowEntity) {
                // TODO:Add when detail api available
                // $state.go("ParticipantAttribute.Details", { id: rowEntity.id });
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

        }

        addNew = () => {
            this.$state.go("ParticipantAttribute.Details");
        }
        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }
    }

    angular.module("settings.util")
        .controller("utilParticipantAttributeListController", ParticipantAttributeListController);
}