namespace settings.utilities {
    class GrantAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "grantAttributeSvc", "$state", "uiAlertsService"];
        datasourcepromise: any;
        pageName = "Grant Attributes";
        selectedGrantAttributes: IGrantAttributeGet[] = [];
        columnDefs: uiGrid.IColumnDef[] = [
            { field: 'name', displayName: 'NAME', visible: true },
            { field: 'description', displayName: 'DESCRIPTION', visible: true },
            { field: 'disable', displayName: 'DISABLE', visible: true },
            { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
        ];
        viewDetail = function (rowEntity) {
            this.$state.go("GrantAttribute.Details", { id: rowEntity.id });
        };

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
        constructor(private utilitiesMainSvc: MainUtilitiesService, private grantAttributeSvc: GrantAttributeService, private $state: ng.ui.IStateService, private uiAlertsService: uic.UiAlertsService) {
            this.datasourcepromise = this.grantAttributeSvc.getGrantAttributes();
            // Transforming data to show in grid
            this.datasourcepromise.then((grantAttributes) => {
                for (let grantAttribute of grantAttributes.data) {
                    this.dataTransformOnGrid(grantAttribute);
                }
            });
            this.datasourcepromise.finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        }
        dataTransformOnGrid(grantAttribute: IGrantAttributeGet) {
            if (grantAttribute.disable) grantAttribute.disable = grantAttribute.disable == 'Y' ? "Yes" : "No";
        }
        addNew = () => {
            this.$state.go("GrantAttribute.Details");
        }

        saveReordering = () => {
            let grantAttributeData;
            this.datasourcepromise.then((grantAttributesData) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                grantAttributeData = grantAttributesData.data.filter(ga => ga.isDirty).map(ga => {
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