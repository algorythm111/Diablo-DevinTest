namespace settings.utilities.usergroups {
    import ISaveResult = util.interfaces.ISaveResult;
    import IListPageViewModel = uic.types.IListPageViewModel;

    type ListViewProps = 'datasourcepromise' | 'actionlist' | 'columndefs' | 'selectedrows' |'refreshAfterDelFn' | 'spinnerstatus';
    export class SettingsUtilitiesUserGroups {

        pageName: string;
        userGroupListView: Pick<IListPageViewModel<IEquityHolderGroupDto>, ListViewProps>;
        callBackAfterDelete: () => void;

        constructor(
            private userGroupSvc: ISettingsUtilitiesUserGroupsService,
            private uiAlertsService: IUiAlertsService,
            private $confirm: IConfirmFactory,
            private $q: ng.IQService) {

            this.pageName = 'User Groups';

            const promise = this.userGroupSvc.getEquityHolderGroups().then(result => result.data);
            this.userGroupListView = {
                actionlist: [
                    { displayName: 'NEW USER GROUP', action: this.createNewUserGroup, disabled: false, safeForReadOnly: false },
                    { displayName: 'DELETE SELECTED', action: this.deleteSelectedUserGroups, disabled: false, safeForReadOnly: false }
                ],
                columndefs: [],
                selectedrows: [],
                refreshAfterDelFn: this.callRefreshAfterDelFn,
                spinnerstatus: { active: false },
                datasourcepromise: promise
            };

            this.callBackAfterDelete = null;

        }

        createNewUserGroup = (): void => {
            const s = "";
        }

        deleteSelectedUserGroups = (): void => {
            const userGroup = this.userGroupListView.selectedrows.length === 1 ? "User Group" : "User Groups";
            this.uiAlertsService.clearAlerts();
            this.$confirm({ text: `Deleting select ${userGroup}. Continue?` }, { size: "sm" }).then(() => {
                this.userGroupListView.spinnerstatus.active = true;

                const promises =
                    this.userGroupListView.selectedrows.map(
                        row => this.userGroupSvc.deleteEquityHolderGroup(row.id));

                return this.$q.all(promises);
            }).then(results => this.handleDeletes(results, this.userGroupListView.selectedrows.length, this.callBackAfterDelete)).catch(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.clearAndError(`Delete ${userGroup}.`, `Error deleting ${userGroup}`);
            }).finally(() => {
                this.userGroupListView.spinnerstatus.active = false;
            });
        }

        callRefreshAfterDelFn = (fn: () => void): void => {
            this.callBackAfterDelete = fn;
        }

        private handleDeletes(results: ISaveResult[], numberOfRowsSelected: number, fn: () => void): void {
            const userGroup = numberOfRowsSelected === 1 ? "User Group" : "User Groups";

            let alert: IAlert;
            const successCount = results.filter(r => r.successful === true).length;

            if (successCount === numberOfRowsSelected) {
                alert = {
                    type: 'success',
                    message: `Deleted ${successCount} ${userGroup}`
                };
            } else {
                alert = {
                    type: 'warning',
                    message: `Unable to delete the selected ${userGroup}`
                };
            }

            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.addNewAlert(alert);

            fn();
        }
    }

    angular.module('settings.util').component('settingsUtilitiesUserGroups',
        {
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.list.html',
            bindings: {

            },
            controller: ['settingsUtilitiesUserGroupsService', 'uiAlertsService', '$confirm', '$q', SettingsUtilitiesUserGroups]
        });
}