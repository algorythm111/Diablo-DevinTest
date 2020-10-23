namespace settings.utilities.usergroups {
    import ISaveResult = util.interfaces.ISaveResult;
    import IListPageViewModel = uic.types.IListPageViewModel;

    type ListViewProps = 'datasourcepromise' | 'actionlist' | 'columndefs' | 'selectedrows' | 'refreshAfterDelFn' | 'onclickfunc';

    @Component('settings.util',
        {
            selector: 'settingsUtilitiesUserGroupsList',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.list.html',
            bindings: {}
        })
    @Inject('settingsUtilitiesUserGroupsService', 'uiAlertsService', '$confirm', '$q', '$scope', '$state')
    export class SettingsUtilitiesUserGroupsList {

        pageName: string;
        userGroupListView: Pick<IListPageViewModel<IEquityHolderGroupDto>, ListViewProps>;
        callBackAfterDelete: () => void;

        constructor(
            private userGroupSvc: ISettingsUtilitiesUserGroupsService,
            private uiAlertsService: IUiAlertsService,
            private $confirm: IConfirmFactory,
            private $q: ng.IQService,
            private $scope: ISettingsUtilitiesUserGroupListScope,
            private $state: ng.ui.IStateService) {

            this.pageName = 'User Groups';

            this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
            const userGroupsPromise = this.userGroupSvc.getEquityHolderGroups().then(result => {
                result.data.forEach(d => {
                    let dt = new Date(d.creationDateTime);
                    d.creationDateTime = new Date(dt.getFullYear(), dt.getMonth(), dt.getDate());

                    dt = new Date(d.lastModDateTime);
                    d.lastModDateTime = new Date(dt.getFullYear(), dt.getMonth(), dt.getDate());
                });
                return result.data;
            }).finally(() => {
                this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = true;
            });

            this.userGroupListView = {
                actionlist: [
                    { displayName: 'NEW USER GROUP', action: this.createNewUserGroup, disabled: false, safeForReadOnly: false },
                    { displayName: 'DELETE SELECTED', action: this.deleteSelectedUserGroups, disabled: true, safeForReadOnly: false }
                ],
                columndefs: [
                    { displayName: 'GROUP HEAD', field: nameOfChain<IEquityHolderGroupDto>().prop('headEquityHolder').chain('displayName').name, visible: true },
                    { displayName: 'PARTICIPANT ID', field: nameOfChain<IEquityHolderGroupDto>().prop('headEquityHolder').chain('equityHolderCode').name, visible: true },
                    {
                        displayName: 'GROUP MEMBER MANAGEMENT', field: nameof<IEquityHolderGroupDto>('groupMemberManagementEnabled'), visible: true,
                        cellTemplate:
                            '<div class="checkbox checkbox-primary">' +
                                '<input id="{{row.uid}}-groupMemberManagementEnabled" type="checkbox" ng-model="row.entity.groupMemberManagementEnabled" ng-click="grid.appScope.toggleRowSelection(row, $event)">' +
                                '<label for="{{row.uid}}-groupMemberManagementEnabled">' +
                                '</label>' +
                            '</div>',
                        cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                    },
                    { displayName: 'GROUP CREATION DATE', field: nameof<IEquityHolderGroupDto>('creationDateTime'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    { displayName: 'CREATED BY (SOA)', field: nameOfChain<IEquityHolderGroupDto>().prop('createdBy').chain('loginId').name, visible: true },
                    { displayName: 'GROUP LAST MODIFIED', field: nameof<IEquityHolderGroupDto>('lastModDateTime'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                ],
                selectedrows: [],
                refreshAfterDelFn: this.callRefreshAfterDelFn,
                datasourcepromise: userGroupsPromise,
                onclickfunc: e => this.goToUserGroupDetail(e.id)
            };

            this.callBackAfterDelete = null;

            this.$scope.$watch(() => this.userGroupListView.selectedrows.length, (newVal: number, oldVal: number) => {
                if (newVal !== oldVal) {
                    if (this.userGroupListView.actionlist.some(a => a.displayName === 'DELETE SELECTED')) {
                        const action = this.userGroupListView.actionlist.find(a => a.displayName === 'DELETE SELECTED');
                        action.disabled = newVal === 0;
                    }
                }
            });
        }

        createNewUserGroup = (): void => {
            this.$state.go('UserGroups.List.Detail', {id: 0});
        }

        goToUserGroupDetail = (equityHolderGroupId: number): void => {
            this.$state.go('UserGroups.List.Detail', { id: equityHolderGroupId });
        }

        deleteSelectedUserGroups = (): void => {
            const userGroup = this.userGroupListView.selectedrows.length === 1 ? "User Group" : "User Groups";
            this.uiAlertsService.clearAlerts();
            this.$confirm({ text: `Deleting selected ${userGroup}. This will delete all the group members associated with this group. Continue?` }, { size: "sm" }).then(() => {
                this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
                const promises =
                    this.userGroupListView.selectedrows.map(
                        row => this.userGroupSvc.deleteEquityHolderGroup(row.id));

                this.$q.all(promises).then(results => {
                    this.handleDeletes(results, this.userGroupListView.selectedrows.length, this.callBackAfterDelete);
                }).catch(() => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.clearAndError(`Delete ${userGroup}.`, `Error deleting ${userGroup}`);
                }).finally(() => {
                    this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = true;
                });
            });
        }

        callRefreshAfterDelFn = (fn: () => void): void => {
            this.callBackAfterDelete = fn;
        }

        private handleDeletes(results: ISaveResult[], numberOfRowsSelected: number, fn: () => void): void {
            const userGroup = numberOfRowsSelected === 1 ? "User Group" : "User Groups";
            let alert: IAlert;
            const successCount = results.filter(r => (r.successful)).length;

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
}