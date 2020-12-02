namespace settings.securities {

    class SettingsSecurityListController implements ng.IController {

        /** action list to be passed into the list page directive */
        public actionList = [
            {
                action: () => this.newSecurity(),
                displayName: "NEW SECURITY",
                safeForReadOnly: false,
                disabled: false,
                hide: () => this.roleId === this.roleEnum.ESPP_Plan_Admin
            },
            {
                action: () => this.newProposedSecurity(),
                displayName: "NEW PROPOSED SECURITY",
                safeForReadOnly: false,
                disabled: false,
                hide: () => !this.securityService.capTableAnalyticsEnabled,
            },
            {
                action: () => this.convertProposedSecurity(),
                displayName: "CONVERT PROPOSED SECURITY",
                safeForReadOnly: false,
                disabled: () => !this.selectedItems.some(x => x.isProposed),
                hide: () => !this.securityService.capTableAnalyticsEnabled,
            },
            {
                action: () => this.deleteSecurities(false),
                disabled: () => !this.selectedItems.length,
                displayName: "DELETE SELECTED",
                safeForReadOnly: false,
                hide: () => this.roleId !== this.roleEnum.Implementation_Admin
            },
            {
                action: () => this.deleteSecurities(true),
                disabled: () => !this.selectedItems.length || this.selectedItems.some(x => !x.isProposed),
                displayName: "DELETE PROPOSED SECURITY",
                safeForReadOnly: false,
                hide: () => !this.securityService.capTableAnalyticsEnabled,
            }
        ] as uic.types.ICallbackAction[];

        /** data to be passed into the list page directive */
        public datasourcePromise: IPromise<ISecurityOrSeedCapital[]>;

        public roleId: number;

        public spinnerStatus = { active: true };

        /** name of the page to be passed into the list page directive */
        public pageName = "Securities";

        /** column definitions to be passed into the list page directive */
        public columnDefs: uiGrid.IColumnDef[];

        public refreshAfterDelDirFn: Function;

        /** Selected securities */
        public selectedItems: ISecurityOrSeedCapital[];

        /**
         * Handles the click event on any ui-grid row.
         * @param {any} row The data object associated with the row that was clicked.
         */
        public get onRowClick() {
            return (row) => {
                this.securityService.navigateToSecurityDetails(row);
            }
        };

        /** Injection notation needed for proper minification */
        public static $inject = [
            "$confirm",
            "$q",
            "$window",
            "profileState",
            "roleEnum",
            "securitySvc",
            "uiAlertsService",
            "uiGridConstants",
            "$state",
        ];

        constructor(
            private $confirm: IConfirmFactory,
            private $q: ng.IQService,
            private $window: ng.IWindowService,
            private profileState,
            private roleEnum: RoleEnum,
            private securityService: SecuritySvc,
            private uiAlertsService: IUiAlertsService,
            private uiGridConstants: uiGrid.IUiGridConstants,
            private $state: ng.ui.IStateService,
        ) {
            this.roleId = this.profileState.storage.roleId;

            // TODO call currentContext.set without setTimeout?
            setTimeout(function () { currentContext.set("SETTINGS.SECURITIES.LIST"); }, 10);

            // Data load
            this.datasourcePromise = this.securityService.getAllSecuritiesList(this.roleId);

            this.columnDefs = this.getColumnDefs();
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        /** redirect to the MVC controller */
        public newSecurity() {
            this.$window.location.href = "/em/Settings/Securities/Detail";
        }

        /** redirect to the MVC controller */
        public newProposedSecurity() {
            this.$window.location.href = "/em/Settings/Securities/Detail#/General?proposed=true";
        }

        private deleteSecurities(isProposed: boolean): void {
            const confirmMessage = isProposed
                ? 'Deleting a Proposed Security is permanent and cannot be undone. Associated data may also be permanently deleted. Continue?'
                : 'Deleting a Security is permanent and cannot be undone. Associated data may also be permanently deleted. Continue?';

            this.$confirm({ text: confirmMessage }, { size: 'sm' })
                .then(() => {
                    var itemName = (isProposed ? 'proposed ' : "")
                        + (this.selectedItems.length > 1 ? "securities" : "security");

                    var promises = this.selectedItems
                        .filter(x => x.isProposed === isProposed)
                        .map(x => this.securityService.deleteSecurity(x));

                    this.uiAlertsService.addNewAlert({
                        type: 'info',
                        message: `Deleting ${promises.length} ${itemName}...`,
                    });

                    this.spinnerStatus.active = true;
                    this.$q.all(promises).then(results => {
                        this.uiAlertsService.clearAlerts();
                        var successfulCount = results.filter(result => result.successful).length;
                        if (successfulCount === promises.length) {
                            this.uiAlertsService.addNewAlert({
                                type: "success",
                                message: `Deleted ${successfulCount} ${itemName}.`,
                            });
                        } else {
                            this.uiAlertsService.addNewAlert({
                                type: "warning",
                                message: `Unable to delete all ${itemName}.`,
                            });
                        }
                        this.refreshAfterDelDirFn();
                    }).catch(error => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(`Error deleting ${itemName}`);
                    }).finally(() => {
                        this.spinnerStatus.active = false;
                    });
                });
        }

        private convertProposedSecurity() {
            this.$confirm({ text: 'Converting proposed security is permanent and cannot be undone. Continue?' }, { size: 'sm' })
                .then(() => {

                    var promises = this.selectedItems
                        .filter(x => x.isProposed === true)
                        .map(x => this.securityService.convertProposedSecurity(x));

                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        type: 'info',
                        message: `Converting ${promises.length} securities...`,
                    });

                    this.spinnerStatus.active = true;
                    this.$q.all(promises).then(results => {
                        this.uiAlertsService.clearAlerts();
                        var successfulCount = results.filter(result => result.successful).length;
                        if (successfulCount === promises.length) {
                            this.uiAlertsService.addNewAlert({
                                type: "success",
                                message: `Converted ${successfulCount} security(ies).`,
                            });
                        } else {
                            this.uiAlertsService.addNewAlert({
                                type: "warning",
                                message: `Unable to convert all securities.`,
                            });
                        }

                        // TODO refresh properly
                        this.$window.location.reload();

                        //this.$route.reload();

                        //var successfulResults = results.filter(result => result.successful);
                        //var p = this.datasourcePromise.then(securityList => {
                        //    securityList.forEach(security => {
                        //        var convertResult = successfulResults.find(c => c.originalId === security.id);
                        //        if (convertResult) {
                        //            security.isProposed = false;
                        //            security.id = convertResult.createdIds[0];
                        //        }
                        //    });
                        //    return securityList;
                        //});

                        //this.datasourcePromise = Promise.resolve(p);

                    }).catch(e => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(`Error converting proposed security(ies).`);
                    }).finally(() => {
                        this.spinnerStatus.active = false;
                    });
                });
        }

        private getColumnDefs(): uiGrid.IColumnDef[] {
            var columnDefs = [
                {
                    field: nameof<ISecurity>("sequenceNumber"),
                    displayName: "ID NUMBER",
                    visible: true,
                    enableColumnMenu: false,
                    defaultSort: { direction: this.uiGridConstants.ASC, priority: 0 },
                    type: "number"
                },
                {
                    field: nameof<ISecurity>("displaySecurityName"),
                    displayName: "SECURITY NAME",
                    visible: true,
                    enableColumnMenu: false
                },
                {
                    field: nameof<ISecurity>("tickerSymbol"),
                    displayName: "TICKER SYMBOL",
                    visible: true,
                    enableColumnMenu: false
                },
                {
                    field: nameof<ISecurity>("dateCreated"),
                    displayName: "DATE CREATED",
                    visible: true,
                    enableColumnMenu: false,
                    cellFilter: "date:'MM/dd/yyyy'",
                    filterCellFiltered: true,
                    type: "date",
                    cellClass: "grid-align-center",
                    headerCellClass: "grid-align-center"
                },
                {
                    field: nameof<ISecurity>("currentAuthorizedShares"),
                    displayName: "AUTHORIZED SHARES", visible: true,
                    enableColumnMenu: false,
                    cellClass: "grid-align-number-right",
                    headerCellClass: "grid-align-number-right-header",
                    cellFilter: this.securityService.formatShareNumber()
                },
                {
                    field: nameof<ISecurity>("totalOutstandingShares"),
                    displayName: "OUTSTANDING SHARES", visible: true,
                    enableColumnMenu: false,
                    cellClass: "grid-align-number-right",
                    headerCellClass: "grid-align-number-right-header",
                    cellFilter: this.securityService.formatShareNumber()
                }
            ] as uiGrid.IColumnDef[];

            if (this.securityService.capTableAnalyticsEnabled) {
                columnDefs.push(
                    {
                        field: nameof<ISecurity>("isProposed"),
                        displayName: "PROPOSED",
                        visible: false,
                        enableColumnMenu: false,
                        cellFilter: "friendlyBoolFilter",
                        filterCellFiltered: true,
                        filter: {
                            type: this.uiGridConstants.filter.SELECT,
                        }
                    }
                );
            }

            return columnDefs;
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("settingsSecurityListController", SettingsSecurityListController);
    })();
}