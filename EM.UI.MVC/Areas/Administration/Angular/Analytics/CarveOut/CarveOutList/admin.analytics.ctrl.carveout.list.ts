namespace admin.analytics {

    class AdminAnalyticsCarveOutListController {

        public pageName: string = "Management Carve-Out";

        public columnDefs: uiGrid.IColumnDef[] = [
            { field: nameof<IManagementCarveOut>('carveOutName'), displayName: 'CARVE-OUT NAME', visible: true },
            { field: nameof<IManagementCarveOut>('carveOutBasis'), displayName: 'CARVE-OUT BASIS', filter: { type: 'select' }, visible: true },
            { field: nameof<IManagementCarveOut>('totalAllocated'), displayName: 'TOTAL ALLOCATED %', type: 'number', visible: true },
            { field: nameof<IManagementCarveOut>('createdBy'), displayName: 'CREATED BY', visible: true },
            {
                field: nameof<IManagementCarveOut>('createDate'),
                displayName: 'CREATE DATE',
                cellFilter: "date:'MM/dd/yyyy'",
                filterCellFiltered: true,
                type: 'date',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center',
                visible: true
            },
        ];

        public actionList: uic.types.ICallbackAction[] = [
            { displayName: 'NEW CARVE-OUT', action: () => this.createCarveOut(), safeForReadOnly: false, disabled: false },
            { displayName: 'DELETE SELECTED', action: () => this.deleteCarveOut(), disabled: true, safeForReadOnly: false },
        ];

        public spinnerStatus = { active: true };

        public selectedItems = <IManagementCarveOut[]>[];

        public datasourcepromise = this.analyticsSvc.getCarveOuts();

        public refreshAfterDelDirFn: Function;

        public static $inject: string[] = [
            '$confirm',
            '$q',
            '$scope',
            '$state',
            'analyticsSvc',
            'uiAlertsService',
        ];

        constructor(
            private $confirm: IConfirmFactory,
            private $q: IQService,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private analyticsSvc: AnalyticsGatewayService,
            private uiAlertsService: IUiAlertsService,
        ) {
            this.$scope.$watch(() => this.selectedItems.length,
                (newValue, oldValue) => {
                    this.actionList.filter(x => x.displayName === 'DELETE SELECTED')
                        .forEach(item => item.disabled = newValue === 0);
                });
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public onclickfunc() {
            // open details?
        }

        public transformData(data: IManagementCarveOut[]) {
            return data.map(x => {
                return { ...x, isCheckboxRemoved: x.totalAllocated > 0 };
            });
        }

        public createCarveOut(): void {
            window.location.href = '/em/Administration/Analytics/CarveOut#/NewCarveOut';
        }

        public deleteCarveOut(): void {

            let confirmData: IConfirmFactoryData = {
                text: 'Selected Management Carve-Out(s) will be deleted. This cannot be reversed.',
            };

            let modalSettings: angular.ui.bootstrap.IModalSettings = {
                size: 'sm',
            };

            this.$confirm(confirmData, modalSettings).then(() => {
                this.uiAlertsService.clearAlerts();
                this.spinnerStatus.active = true;
                this.uiAlertsService.addNew('info', undefined, 'Deleting ' + this.selectedItems.length + ' Management Carve-Out(s)...');

                var promises = this.selectedItems.map(item =>
                    this.analyticsSvc.deleteCarveOut(item.id)
                );

                this.$q.all(promises).then(results => {
                    var successfulCount = 0;
                    var warningArray = [];
                    var originalIds = []; // id in this array should not be deleted and should be removed from the selectedGrants list so it won't disappear in the list
                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;

                        if (result.successfulWithWarnings) {

                            if (result.warnings.length === 1 && warningArray.indexOf(result.warnings[0]) === -1) {
                                warningArray.push(result.warnings[0]);
                            }
                            if (result.createdIds && result.createdIds[0] !== 0) {
                                originalIds.push(result.createdIds[0]);
                            }
                        }
                    });

                    this.uiAlertsService.clearAlerts();

                    if (originalIds.length > 0) {
                        this.uiAlertsService.addNew('error', undefined, 'Unable to delete ' + originalIds.length + ' management carve-out(s).');
                    } else if (successfulCount === this.selectedItems.length) {
                        this.uiAlertsService.addNew('success', undefined, 'Deleted ' + successfulCount + ' management carve-out(s).');
                    } else {
                        this.uiAlertsService.addNew('error', undefined, 'Error deleting management carve-out(s).');
                    }

                    if (warningArray.length > 0) {
                        this.uiAlertsService.createWarningAlerts(warningArray);
                    }

                    this.refreshAfterDelDirFn();
                }).catch(err => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.spinnerStatus.active = false;
                });
            });
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('AdminAnalyticsCarveOutListController', AdminAnalyticsCarveOutListController);
    })();
}
