namespace settings.utilities {
    class SettingsUtilitiesCustomImportMappingController implements ng.IController {

        fileType: FileType;
        fields: string[];
        mappingFields: MappingField[];
        tableRows: TableRow[];
        layoutName: string;

        public static readonly $inject = [
            '$stateParams',
            'utilitiesMainSvc',
            '$state',
            '$scope',
            'customImportGateway',
            '$confirm',
            'uiAlertsService',
        ];

        constructor(
            private $stateParams: StateParams,
            private utilitiesMainSvc: utilities.MainUtilitiesService,
            private $state: ng.ui.IStateService,
            private $scope: ng.IScope,
            private customImportGateway: ISettingsUtilitiesCustomImportGateway,
            private $confirm: IConfirmFactory,
            private uiAlertsService: uic.UiAlertsService,
        ) {
            this.fields = this.$stateParams.fields;
            this.tableRows = this.fields.map(field => ({
                fieldName: field,
                selectedMappingField: null,
                updateWithNull: false
            } as TableRow));
            this.fileType = this.$stateParams.fileType;
            this.init();
        }

        //#region Methods: Public

        public continue(): void {

        }

        public saveForLater(): void {
            if (this.layoutName) {
                this.utilitiesMainSvc.isInitialized.intialized = false;

                let layout = {
                    fileTypeId: this.fileType.id,
                    layoutName: this.layoutName,
                    connectorFileDataTypeId: this.fileType.connectorFileDataTypeId,
                    layoutColumns: this.tableRows.filter(x => x.selectedMappingField).map((x, index) => {
                        return {
                            columnId: x.selectedMappingField.id,
                            columnOrder: index + 1,
                            title: x.fieldName,
                            updateWithNull: x.updateWithNull
                        }
                    }),
                } as CustomImportLayout;

                this.customImportGateway.saveLayout(layout).then(result => {
                    this.utilitiesMainSvc.isInitialized.intialized = true;

                    if (result.successful) {
                        this.uiAlertsService.createSavedAlert();
                        this.$state.go("CustomImport", null, { reload: true });
                    } else {
                        result.errors.forEach(error => this.uiAlertsService.createErrorAlert(error));
                    }
                });
            }
            else {
                this.uiAlertsService.createWarningAlerts(["Layout Name is empty"]);
            }
        }

        public cancel($event): void {
            this.$confirm({ text: 'There are unsaved changes, continue?' }, { size: 'sm' })
                .then(() => {
                    this.$state.go("CustomImport", null, {reload: true});
                }, () => {
                    $event.preventDefault();
                });
        }

        //#endregion

        //#region Methods: Private
        private async init(): Promise<void> {
            setTimeout(async () => {
                try {
                    this.utilitiesMainSvc.isInitialized.intialized = false;
                    let getMappingFieldsResponse = await this.customImportGateway.getMappingFields(this.fileType.id);
                    this.mappingFields = getMappingFieldsResponse.value;

                } catch (e) {
                    this.uiAlertsService.createErrorAlert(e);
                } finally {
                    this.utilitiesMainSvc.isInitialized.intialized = true;
                    this.$scope.$apply();
                }
            }, 0);
        }

        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('settingsUtilitiesCustomImportMappingController', SettingsUtilitiesCustomImportMappingController);
    })();
}