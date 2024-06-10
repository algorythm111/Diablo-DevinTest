namespace settings.utilities {
    class GrantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "grantAttributeSvc", "$state", "uiAlertsService", "$localStorage"];
        datasourcepromise: any;
        pageName: string;
        selectedGrantAttributes: any;
        spinner: any;
        columnDefs: any;
        viewDetail: any;
        formatDate: any;
        actionList: Readonly<uic.types.ICallbackAction[]>;
        $state: any;
        $localStorage: any;
        refreshAfterDelDirFn: Function;
        uiAlertsService: any;
        constructor(utilitiesMainSvc, private grantAttributeSvc, $state, uiAlertsService, $localStorage) {
            this.datasourcepromise = this.grantAttributeSvc.getGrantAttributes();
            this.uiAlertsService = uiAlertsService;
            // Transforming data to show in grid
            this.datasourcepromise.then((grantAttributes) => {
                for (let grantAttribute of grantAttributes.data) {
                    this.dataTransformOnGrid(grantAttribute);
                }
            });

            this.uiAlertsService.clearAlerts();
            this.pageName = "Grant Attributes";
            this.$state = $state;
            this.$localStorage = $localStorage;
            this.selectedGrantAttributes = [];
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
                { field: 'disable', displayName: 'DISABLE', visible: true },
                { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
            ];

            utilitiesMainSvc.isInitialized.intialized = true;

            this.viewDetail = function (rowEntity) {
                $state.go("GrantAttribute.Details", { id: rowEntity.id });
            }
            this.formatDate = (value) => {
                let date = value;
                let dateFormat = angular.isDefined(this.$localStorage.companyDateFormat) ? this.$localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
                let formattedDate = moment(date).format(dateFormat);
                return formattedDate;
            }
        }
        dataTransformOnGrid(grantAttribute: IGrantAttributeGet) {
            if (grantAttribute.disable) grantAttribute.disable = grantAttribute.disable == 'Y' ? "Yes" : "No";
            if (grantAttribute.lastModDateTime) grantAttribute.lastModDateTime = this.formatDate(new Date(grantAttribute.lastModDateTime));
            if (grantAttribute.isDirty) grantAttribute.isDirty = false;
        }

        addNew = () => {
            this.$state.go("GrantAttribute.Details");
        }

        saveReordering = () => {
            let paData;
            this.datasourcepromise.then((grantAttributesData) => {
                this.uiAlertsService.clearAlerts();
                paData = grantAttributesData.data.filter(pa => pa.isDirty).map(pa => {
                    return {
                        id: pa.id,
                        displayOrder: pa.displayOrder
                    }
                });
                //this.grantAttributeSvc.updateParticipantAttributeReordering(paData).then((result) => {
                //    if (result.successful) {
                //        participantAttributesData.data.map(pa => pa.isDirty = false);
                //        this.uiAlertsService.createSavedAlert();
                //        let saveButton = _.find(this.actionList, { displayName: "SAVE" });
                //        if (angular.isDefined(saveButton)) {
                //            saveButton.disabled = true;
                //        }
                //    }
                //}).catch((error) => {
                //    this.uiAlertsService.createErrorAlert(error);
                //});
            });
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }
    }

    angular.module("settings.util")
        .controller("utilGrantAttributeListController", GrantAttributeListController);
}