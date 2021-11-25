namespace admin.analytics {

    class AdminAnalyticsCarveOutListController {

        //#region Fields: public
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
            { 
                displayName: 'NEW CARVE-OUT',
                action: () => this.createCarveOut(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
                disabled: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: () => this.deleteCarveOut(),
                disabled: () => this.selectedItems.length === 0,
                safeForReadOnly: false
            },
        ];

        public spinnerStatus = { active: true };

        public selectedItems = <IManagementCarveOut[]>[];

        public datasourcepromise = this.analyticsSvc.getCarveOuts();

        public refreshAfterDelDirFn: Function;
        //#endregion

        //#region Accessors: Public
        get onclickFunc() {
            return (carveOut: IManagementCarveOut) => this.modify(carveOut);
        }
        //#endregion

        //#region Ctor
        public static $inject: string[] = [
            '$confirm',
            '$q',
            '$scope',
            '$state',
            '$localStorage',
            'analyticsSvc',
            'uiAlertsService',
            'roleEnum'
        ];

        constructor(
            private $confirm: IConfirmFactory,
            private $q: IQService,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private $localStorage: LocalStorageService,
            private analyticsSvc: AdminAnalyticsService,
            private uiAlertsService: uic.UiAlertsService,
            private roleEnum: RoleEnum
        ) { }
        //#endregion

        //#region Methods: Public

        public get userProfileLocal() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public transformData(data: IManagementCarveOut[]) {
            return data.map(x => {
                return { ...x, isCheckboxRemoved: x.totalAllocated > 0 };
            });
        }

        public createCarveOut(): void {
            this.analyticsSvc.navigateToCarveOutCreatePage();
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

        public onModify() {
            const allocation = this.selectedItems[0];
            if (allocation) {
                this.modify(allocation);
            }
        }
        //#endregion

        //#region Methods: Private
        private modify(carveOut: IManagementCarveOut) {
            if (carveOut) {
                this.analyticsSvc.navigateToCarveOutEditPage(carveOut.id);
            }
        }
    //#endregion
    }

    (function () {
        angular.module('admin.analytics')
            .controller('AdminAnalyticsCarveOutListController', AdminAnalyticsCarveOutListController);
    })();
}
