namespace settings.utilities {
    class SettingsUtilitiesCustomImportDemographicController implements ng.IController {

        fileName: string;
        fields: string[];
        mappingFields: DemographicMappingField[];
        tableRows: DemographicTableRow[];

        public static readonly $inject = [
            '$stateParams',
            'utilitiesMainSvc',
            '$state',
            '$scope',
            'customImportDemographicSvc',
            '$confirm',
            'uiAlertsService',
        ];

        constructor(
            private $stateParams: DemographicStateParams,
            private utilitiesMainSvc: utilities.MainUtilitiesService,
            private $state: ng.ui.IStateService,
            private $scope: ng.IScope,
            private customImportDemographicSvc: ICustomImportDemographicService,
            private $confirm: IConfirmFactory,
            private uiAlertsService: uic.UiAlertsService,
        ) {
            this.fields = this.$stateParams.fields;
            this.tableRows = this.fields.map(field => ({
                fieldName: field,
                selectedMappingField: ''
            } as DemographicTableRow));
            this.fileName = this.$stateParams.fileName;
            this.init();
        }

        //#region Methods: Public

        public continue(): void {

        }

        public saveForLater(): void {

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
            try {
                this.utilitiesMainSvc.isInitialized.intialized = false;

                let getMappingFieldsResponse = await this.customImportDemographicSvc.getMappingFields();
                this.mappingFields = [
                    ...getMappingFieldsResponse.demographicMappingFields
                ];
            } catch (e) {
                this.uiAlertsService.createErrorAlert(e);
            } finally {
                this.utilitiesMainSvc.isInitialized.intialized = true;
                this.$scope.$apply();
            }
        }

        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('settingsUtilitiesCustomImportDemographicController', SettingsUtilitiesCustomImportDemographicController);
    })();
}