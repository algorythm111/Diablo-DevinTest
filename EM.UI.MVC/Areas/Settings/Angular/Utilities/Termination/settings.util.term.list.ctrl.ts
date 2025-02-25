(() => {
    class SettingsUtilTermListController {

        public selectedItems = [];
        public spinnerStatus = { active: false };
        public refreshAfterDelDirFn = angular.noop;
        public dataSource = this.settingsUtilTermService.getTerminationRulesList();

        columnDefs: Readonly<uiGrid.IColumnDef[]> = [
            {
                field: 'terminationReason.value',
                displayName: 'Termination Reason',
                cellFilter: "join", // eastern time
                //cellTemplate: '<div class="ui-grid-cell-contents" title="{{row.entity.terminationReason.value}} - {{row.entity.terminationReason.description}}">{{row.entity.terminationReason.value}} - {{row.entity.terminationReason.description}} </div>',
                visible: true,
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'awardTypes',
                displayName: 'Grant Types',
                visible: true,
                cellFilter: "join", // ui-grid does not like double quotes here
                filterCellFiltered: true,
                cellTooltip: true,
            },
            {
                field: 'plans',
                displayName: 'Plans',
                visible: true,
                cellFilter: "pluck:'value' | join", // ui-grid does not like double quotes here
                filterCellFiltered: true,
                cellTooltip: true,
            }
        ];

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Create New',
                action: () => this.$state.go('Termination.Details'),
                safeForReadOnly: false,
            }, {
                displayName: 'Delete Selected',
                action: () => this.deleteSelected(),
                safeForReadOnly: false,
                disabled: () => !this.selectedItems.length || this.spinnerStatus.active,
            },
        ];

        public static readonly $inject = [
            'utilitiesMainSvc',
            '$state',
            '$q',
            '$confirm',
            'uiAlertsService',
            'settingsUtilTermService',
        ];

        constructor(
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
            private readonly $state: ng.ui.IStateService,
            private readonly $q: ng.IQService,
            private readonly $confirm: IConfirmFactory,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly settingsUtilTermService: SettingsUtilTermService,
        ) {
            this.utilitiesMainSvc.isInitialized.intialized = true;
            this.uiAlertsService.clearAlerts();
        }

        setRefreshAfterDelFn = (directiveFn) => {
            this.refreshAfterDelDirFn = directiveFn;
        };

        private deleteSelected = () => {
            if (!this.selectedItems.length) return;

            this.$confirm({
                text: 'Are you sure you want to delete the selected termination rules?',
                ok: 'Delete Selected'
            }, { size: 'sm' }).then(() => {
                this.spinnerStatus.active = true;
                const promises = this.selectedItems.map(x => this.settingsUtilTermService.deleteTerminationRule(x.id));
                this.$q.all(promises).then(saveResults => {
                    this.uiAlertsService.success(`Successfully deleted ${saveResults.length} termination rule(s).`);
                    this.refreshAfterDelDirFn();
                }).catch(e => {
                    this.uiAlertsService.danger('Failed to delete some termination rules.');
                }).finally(() => {
                    this.spinnerStatus.active = false;
                });
            });
        };
    }

    angular.module('settings.util').controller('settingsUtilTermListController', SettingsUtilTermListController);
})();