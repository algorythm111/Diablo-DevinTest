namespace settings.utilities {
    class GrantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "grantAttributeSvc", "$state", "uiAlertsService"];
        datasourcepromise: any;
        pageName = "Grant Attributes";
        selectedGrantAttributes: IGrantAttributeGet[] = [];
        columnDefs: uiGrid.IColumnDef[] = [
            { field: 'name', displayName: 'NAME', visible: true },
            { field: 'description', displayName: 'DESCRIPTION', visible: true },
            { field: 'disable', displayName: 'DISABLE', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'listValue', displayName: 'LIST VALUE', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
        ];
        viewDetail = function (rowEntity) {
            this.$state.go("GrantAttribute.Details", { id: rowEntity.id });
        };

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveReordering(),
                safeForReadOnly: false,
                disabled: true
            },
            {
                displayName: "Create New",
                action: () => this.addNew(),
                safeForReadOnly: false
            }
        ];
        refreshAfterDelDirFn: Function;
        constructor(private utilitiesMainSvc: MainUtilitiesService, private grantAttributeSvc: GrantAttributeService, private $state: ng.ui.IStateService, private uiAlertsService: uic.UiAlertsService) {
            this.datasourcepromise = this.grantAttributeSvc.getGrantAttributes();
            this.datasourcepromise.finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        }
        addNew = () => {
            this.$state.go("GrantAttribute.Details");
        }

        saveReordering = () => {
            this.datasourcepromise.then((grantAttributesData) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                const grantAttributeData = grantAttributesData.data.filter(ga => ga.isDirty).map(ga => {
                    return {
                        id: ga.id,
                        displayOrder: ga.displayOrder
                    }
                });
                this.grantAttributeSvc.updateGrantAttributeOrder(grantAttributeData).then((result) => {
                    if (result.successful) {
                        grantAttributesData.data.map(ga => ga.isDirty = false);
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
        .controller("utilGrantAttributeListController", GrantAttributeListController);
}