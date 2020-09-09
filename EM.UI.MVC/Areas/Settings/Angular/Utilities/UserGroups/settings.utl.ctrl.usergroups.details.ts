namespace settings.utilities.usergroups {
    import ICallbackAction = uic.types.ICallbackAction;
    import IListPageViewModel = uic.types.IListPageViewModel;
    import IEquityHolderDto = company.dtos.IEquityHolderDto;
    import ISort = uic.types.ISort;

    type ListViewProps = 'datapager' | 'columndefs' | 'selectedrows' | 'callingDataPager' | 'hideheader' | 'spinnerstatus';


    @Component('settings.util', {
        selector: 'settingsUtilitiesUserGroupsDetail',
        templateUrl: '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.details.html',
        binding: {
            
        }
    })
    @Inject('utilitiesMainSvc', 'settingsUtilitiesUserGroupsService', 'uiAlertsService', '$confirm', '$q', '$scope', '$state', '$stateParams')
    export class SettingsUtilitiesUserGroupsDetail {

        pageName: string;
        equityHolderGroupId: number;
        isNewUserGroup: boolean;
        actionList: ICallbackAction[];
        userGroup: IEquityHolderGroupDto;
        listName: string;
        participantListView: Pick<IListPageViewModel<IEquityHolderDto>, ListViewProps>;
        callBackForReload: () => void;
        trackUserIds: number[];
        previouslySelectedIndex: number;
        currentAvailableMembers: IEquityHolderGroupMemberDto[];

        constructor(
            private mainUtilitiesSvc: IMainUtilitiesService,
            private userGroupSvc: ISettingsUtilitiesUserGroupsService,
            private uiAlertsService: IUiAlertsService,
            private $confirm: IConfirmFactory,
            private $q: ng.IQService,
            private $scope: ISettingsUtilitiesUserGroupListScope,
            private $state: ng.ui.IStateService,
            private $stateParams: IUserGroupDetailsParams) {

            this.pageName = 'User Groups';
            this.equityHolderGroupId = Number(this.$stateParams.id);
            this.isNewUserGroup = this.equityHolderGroupId === 0;
            this.listName = "Participants Selection";
            
            this.trackUserIds = [];
            this.currentAvailableMembers = [];
            this.previouslySelectedIndex = -1;

            this.actionList = [
                { displayName: "Save", action: this.saveChanges, disabled: false, safeForReadOnly: false },
                { displayName: "Save & Exit", action: this.saveChangesAndExit, disabled: false, safeForReadOnly: false },
                { displayName: "Exit Without Saving", action: this.exitWithoutSaving, disabled: false }
            ];

            if (this.equityHolderGroupId > 0) {
                this.userGroupSvc.getEquityHolderGroup(this.equityHolderGroupId).then(result => {
                    this.userGroup = result;
                    this.trackUserIds.push(this.userGroup.headEquityHolderId);
                    this.userGroup.groupMembers.forEach(item => {
                        this.trackUserIds.push(item.equityHolderId);
                    });
                    this.mainUtilitiesSvc.isInitialized.intialized = true;
                });
            }

            this.participantListView = {
                columndefs: [
                    { displayName: 'NAME', field: nameof<IEquityHolderDto>('displayName'), visible: true },
                    { displayName: 'PARTICIPANT ID', field: nameof<IEquityHolderDto>('equityHolderCode'), visible: true },
                    { displayName: 'RELATIONSHIP', field: nameOfChain<IEquityHolderDto>().prop('equityHolderCompanyInfo').chain('relationship').name, visible: true, filter: { type: 'select' } },
                    { displayName: 'STATUS', field: nameOfChain<IEquityHolderDto>().prop('equityHolderCompanyInfo').chain('status').name, visible: true, filter: { type: 'select' } }
                ],
                selectedrows: [],
                datapager: this.dataPager.bind(this),
                callingDataPager: this.reloadParticipantList.bind(this),
                spinnerstatus: { active: false },
                hideheader: true
            };

            this.callBackForReload = null;

            console.log(this.currentAvailableMembers);
        }

        dataPager = (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort): ng.IHttpPromise<IEquityHolderDto[]> => {
            this.participantListView.spinnerstatus.active = true;
            const promise = this.userGroupSvc.getParticipantList(pageSize, pageNum, asOfDate, filters, sort);
            promise.then(result => {
                if (!this.isNewUserGroup) {
                    let copyOfResult = angular.copy(result.data);
                    this.trackUserIds.forEach(id => {
                        copyOfResult = copyOfResult.filter(item => item.id !== id);
                    });
                    result.data = copyOfResult;
                }
            }).finally(() => {
                this.participantListView.spinnerstatus.active = false;
            });
            return promise;
        }

        reloadParticipantList = (fn: () => void): void => {
            this.callBackForReload = fn;
        }

        setDefaultGroupHead = (): void => {
            console.log(`track id before - ${this.trackUserIds}`);
            if (this.participantListView.selectedrows.length === 1) {

                const headEquityHolder = this.participantListView.selectedrows[0] as IEquityHolderDto;

                const removalIndex = this.trackUserIds.indexOf(this.userGroup.headEquityHolderId);
                if (removalIndex > -1) this.trackUserIds.splice(removalIndex, 1);

                this.userGroup.headEquityHolderId = headEquityHolder.id;
                this.userGroup.headEquityHolder = headEquityHolder;

                if (this.trackUserIds.indexOf(headEquityHolder.id) < 0)
                    this.trackUserIds.push(headEquityHolder.id);
            }
            console.log(`track id after - ${this.trackUserIds}`);
            this.callBackForReload();
        }

        selectAvailableGroupMembers = (member: IEquityHolderGroupMemberDto, $event: KeyboardEvent): void => {
            let membersToAdd: IEquityHolderGroupMemberDto[] = [];
            if ($event.shiftKey && this.previouslySelectedIndex !== -1) {
                let firstIndex = this.previouslySelectedIndex;
                let secondIndex = this.userGroup.groupMembers.findIndex(a => a.equityHolderId === member.equityHolderId);
                if (secondIndex < this.previouslySelectedIndex) {
                    let temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                membersToAdd = this.userGroup.groupMembers.slice(firstIndex, secondIndex + 1);
            } else {
                if (!$event.ctrlKey) {
                    this.currentAvailableMembers = [];
                }
                membersToAdd.push(member);
            }
            this.previouslySelectedIndex = this.userGroup.groupMembers.findIndex(a => a.equityHolderId === member.equityHolderId);
            membersToAdd.forEach(m => {
                const index = this.currentAvailableMembers.findIndex(a => a.equityHolderId === m.equityHolderId);
                if (index > -1) {
                    if (!$event.shiftKey) this.currentAvailableMembers.splice(index, 1);
                } else {
                    this.currentAvailableMembers.push(m);
                }
            });
        }

        currentAvailableMemberIndex = (member: IEquityHolderGroupMemberDto): number => {
            return this.currentAvailableMembers.findIndex(a => a.equityHolderId === member.equityHolderId);
        }

        removeSelectedGroupMembers = (): void => {
            if (this.currentAvailableMembers.length > 0) {
                this.currentAvailableMembers.forEach(member => {
                    let removalIndex = this.userGroup.groupMembers.findIndex(a => a.equityHolderId === member.equityHolderId);
                    if (removalIndex > -1) this.userGroup.groupMembers.splice(removalIndex, 1);
                    removalIndex = this.trackUserIds.indexOf(member.equityHolderId);
                    if (removalIndex > -1) this.trackUserIds.splice(removalIndex, 1);
                });
                this.currentAvailableMembers = [];
            }
            this.previouslySelectedIndex = -1;
            this.callBackForReload();
        }

        addSelectedGroupMembers = (): void => {
            if (this.participantListView.selectedrows.length > 0) {
                this.participantListView.selectedrows.forEach(equityHolder => {
                    const member = {
                        equityHolderGroupId: this.userGroup.id,
                        equityHolderId: equityHolder.id,
                        equityHolder: equityHolder
                    } as IEquityHolderGroupMemberDto;
                    this.userGroup.groupMembers.push(member);
                    if (this.trackUserIds.indexOf(member.equityHolderId) < 0)
                        this.trackUserIds.push(member.equityHolderId);
                });
            }
            this.previouslySelectedIndex = -1;
            this.callBackForReload();
        }

        saveChanges = (): void => {
            this.persistUserGroups(false);
            console.log('save changes');
        }

        saveChangesAndExit = (): void => {
            this.persistUserGroups(true);
            console.log('save & exit changes');
        }

        persistUserGroups = (shouldExit: boolean): void => {

        }

        exitWithoutSaving = (): void => {
            console.log('exit without changes');
        }

       
    }

    //const options: ng.IComponentOptions = {} as ng.IComponentOptions;
    //options.templateUrl = '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.details.html';
    //options.bindings = {};
    //options.controller = ['utilitiesMainSvc', 'settingsUtilitiesUserGroupsService', 'uiAlertsService', '$confirm', '$q', '$scope', '$state', '$stateParams', SettingsUtilitiesUserGroupsDetail] as any[];
    
    //angular.module('settings.util').component('settingsUtilitiesUserGroupsDetail', options);

}