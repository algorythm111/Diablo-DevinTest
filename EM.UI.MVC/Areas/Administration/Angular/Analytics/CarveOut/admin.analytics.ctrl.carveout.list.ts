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

        public static $inject: string[] = [
            "$confirm",
            "$q",
            "$scope",
            "$state",
            "analyticsSvc",
            "uiAlertsService",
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

        public transformData(data) {
            data.forEach(function (item) {
                //item.isCheckboxRemoved = item.totalAllocated > 0;
            });
            return data;
        }

        public createCarveOut(): void {
            window.location.href = "/em/Administration/Analytics/CarveOut#/NewCarveOut";
        }

        public deleteCarveOut(): void {

            let confirmData: IConfirmFactoryData = {
                title: 'Delete Carve-Out',
                text: 'Selected Management Carve-Out(s) will be deleted. This cannot be reversed.',
            };

            let modalSettings: angular.ui.bootstrap.IModalSettings = {
                size: 'sm',
            };

            this.$confirm(confirmData, modalSettings)
                .then(() => {
                    this.uiAlertsService.clearAlerts();
                    this.spinnerStatus.active = true;

                    var alert: IAlert = {
                        type: 'info',
                        message: 'Deleting ' + this.selectedItems.length + ' Management Carve-Out(s)...'
                    }
                    this.uiAlertsService.addNewAlert(alert);

                    var promises = [];
                    this.selectedItems.forEach(item => {
                        promises.push(this.analyticsSvc.deleteCarveOut(item.id));
                    });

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

                        if (originalIds.length > 0) {
                            alert.type = 'warning';
                            alert.message = 'Unable to delete ' + originalIds.length + ' management carve-out(s).';
                        } else if (successfulCount === this.selectedItems.length) {
                            alert.type = 'success';
                            alert.message = 'Deleted ' + successfulCount + ' management carve-out(s).';
                        } else {
                            alert.type = 'danger';
                            alert.message = 'Error deleting management carve-out(s).';
                        }

                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert(alert);

                        if (warningArray.length > 0) {
                            this.uiAlertsService.createWarningAlerts(warningArray);
                        }

                        this.spinnerStatus.active = false;

                    }, err => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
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
