namespace settings.securities {

    class SettingsSecurityListController implements ng.IController {

        /** action list to be passed into the list page directive */
        public actionList = [] as uic.types.ICallbackAction[];

        /** data to be passed into the list page directive */
        public datasourcePromise: Promise<any>;

        public roleId: number;

        public spinnerStatus = { active: true };

        /** name of the page to be passed into the list page directive */
        public pageName = "Securities";

        /** column definitions to be passed into the list page directive */
        public columnDefs: uiGrid.IColumnDef[];

        public refreshAfterDelDirFn: Function;

        /** Selected securities */
        public selectedItems: ISecurity[];

        /**
         * Handles the click event on any ui-grid row.
         * @param {any} row The data object associated with the row that was clicked.
         */
        public get onRowClick() {
            return (row) => {
                var isSeedCapital = row.hasOwnProperty("securityTypeId") &&
                    (row.securityTypeId === this.securityTypeEnum.ConvertibleDebt ||
                        row.securityTypeId === this.securityTypeEnum.Safe),
                    path = isSeedCapital ? this.$state.href("SeedCapital") : "",
                    newLocation = "/em/Settings/Securities/Detail/" + row.id + path;

                this.$window.location.href = newLocation;
            }
        };

        /** Injection notation needed for proper minification */
        public static $inject = [
            "$confirm",
            "$q",
            "$state",
            "$window",
            "profileState",
            "roleEnum",
            "securitySvc",
            "securityTypeEnum",
            "uiAlertsService",
            "uiGridConstants",
        ];

        constructor(
            private $confirm: IConfirmFactory,
            private $q: ng.IQService,
            private $state: ng.ui.IStateService,
            private $window: ng.IWindowService,
            private profileState,
            private roleEnum: RoleEnum,
            private securityService: SecuritySvc,
            private securityTypeEnum,
            private uiAlertsService: IUiAlertsService,
            private uiGridConstants: uiGrid.IUiGridConstants,
        ) {
            this.roleId = this.profileState.storage.roleId;

            // TODO call currentContext.set without setTimeout?
            setTimeout(function () { currentContext.set("SETTINGS.SECURITIES.LIST"); }, 10);

            // Data load
            this.datasourcePromise = this.securityService.getAllSecuritiesList(this.roleId);

            this.columnDefs = this.getColumnDefs();
            this.actionList = this.getActionList();
        }

        public deleteSecurities() {
            var securityCount = this.selectedItems.length > 1 ? "securities" : "security";

            this.$confirm({
                text: `Deleting the selected ${securityCount} cannot be reversed. Continue?`
            }, { size: "sm" }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.spinnerStatus.active = true;

                var alert = {
                    type: "info",
                    message: `Deleting ${this.selectedItems.length} ${securityCount} ...`
                } as IAlert;
                this.uiAlertsService.addNewAlert(alert);

                var promises = [];
                this.selectedItems.forEach(security => {
                    promises.push(this.securityService.deleteSecurity(security.id));
                });

                this.$q.all(promises).then(results => {
                    var successfulCount = results.filter(result => result.successful).length;
                    if (successfulCount === promises.length) {
                        alert.type = "success";
                        alert.message = `Deleted ${successfulCount} ${securityCount}`;
                    } else {
                        alert.type = "warning";
                        alert.message = `Unable to delete all ${securityCount}`;
                    }
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert(alert);

                    this.refreshAfterDelDirFn();
                }).catch((error) => {
                    if (error && error.data && error.data.errors && error.data.errors.length) {
                        this.uiAlertsService.clearAndErrors(securityCount, error.data.errors);
                    } else {
                        this.uiAlertsService.clearAndError(securityCount, "Unknown error");
                    }
                }).finally(() => {
                    this.spinnerStatus.active = false;
                });
            });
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

        private getActionList(): uic.types.ICallbackAction[] {
            var actionList = [] as uic.types.ICallbackAction[];

            var newSecurity = {
                action: () => this.newSecurity(),
                displayName: "NEW SECURITY",
                safeForReadOnly: false,
                disabled: false,
            };

            var newProposedSecurity = {
                action: () => this.newProposedSecurity(),
                displayName: "NEW PROPOSED SECURITY",
                safeForReadOnly: false,
                disabled: false,
            };

            var deleteSecurity = {
                action: () => this.deleteSecurities(),
                disabled: () => !this.selectedItems.length,
                displayName: "DELETE SELECTED",
                safeForReadOnly: false
            };

            // New Security should not be available for role ESPP Plan Admin
            if (this.roleId !== this.roleEnum.ESPP_Plan_Admin) {
                actionList.push(newSecurity);

                // New Proposed Security should only be available when the feature is on
                if (this.securityService.capTableAnalyticsEnabled) {
                    actionList.push(newProposedSecurity);
                }
            }

            if (this.roleId === this.roleEnum.Implementation_Admin) {
                actionList.push(deleteSecurity);
            }

            return actionList;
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
                        filter: { type: "select" }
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