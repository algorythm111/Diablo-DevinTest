namespace settings.utilities {
    class ParticipantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "participantAttributeSvc", "$state", "uiAlertsService"];
        datasourcepromise: any;
        pageName: string;
        selectedParticipantAttributes: any;
        spinner: any;
        columnDefs: any;
        viewDetail: any;
        actionList: Readonly<uic.types.ICallbackAction[]>;
        $state: any;
        refreshAfterDelDirFn: Function;
        constructor(utilitiesMainSvc, participantAttributeSvc, $state, uiAlertsService) {
            this.datasourcepromise = participantAttributeSvc.getParticipantAttributes();
            uiAlertsService.clearAlerts();
            this.pageName = "Participant Attributes";
            this.$state = $state;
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
                { field: 'code', displayName: 'CODE', visible: true },
                { field: 'name', displayName: 'NAME', visible: true },
                { field: 'description', displayName: 'DESCRIPTION', visible: true },
                { field: 'isTracked', displayName: 'TRACKED', visible: true },
                { field: 'securityMatrixEnabled', displayName: 'SECURITY MATRIX', visible: true },
                { field: 'disabled', displayName: 'DISABLED', visible: true }
              ];

            utilitiesMainSvc.isInitialized.intialized = true;
        }

        addNew = () => {
            debugger;
            this.$state.go("ParticipantAttribute.Details");
        }
        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }
    }

    angular.module("settings.util")
        .controller("utilParticipantAttributeListController", ParticipantAttributeListController);
}