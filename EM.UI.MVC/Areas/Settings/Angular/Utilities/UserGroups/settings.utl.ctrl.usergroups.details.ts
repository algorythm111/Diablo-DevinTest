namespace settings.utilities.usergroups {
    import ICallbackAction = uic.types.ICallbackAction;
    import IListPageViewModel = uic.types.IListPageViewModel;
    import IListPageServerFilter = uic.types.IListPageServerFilter;
    import IEquityHolderDto = company.dtos.IEquityHolderDto;
    import ISort = uic.types.ISort;

    type ListViewProps = 'name' | 'datapager' | 'columndefs' | 'selectedrows' | 'callingDataPager' | 'serverfilterpromise';


    @Component('settings.util',
        {
            selector: 'settingsUtilitiesUserGroupsDetail',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/UserGroups/settings.util.tmpl.usergroups.details.html',
            bindings: {}
        })
    @Inject('settingsUtilitiesUserGroupsService', 'uiAlertsService', '$q', '$scope', '$state', '$stateParams', '$confirm', 'validationService')
    export class SettingsUtilitiesUserGroupsDetail {

        pageName: string;
        equityHolderGroupId: number;
        isNewUserGroup: boolean;
        actionList: ICallbackAction[];
        userGroup: IEquityHolderGroupDto;
        participantListView: Pick<IListPageViewModel<IEquityHolderDto>, ListViewProps>;
        callBackForReload: () => void;
        trackUserIds: number[];
        previouslySelectedIndex: number;
        currentAvailableMembers: IEquityHolderGroupMemberDto[];
        validationContext: IUserGroupDetailsValidationContext;

        constructor(
            private userGroupSvc: ISettingsUtilitiesUserGroupsService,
            private uiAlertsService: IUiAlertsService,
            private $q: ng.IQService,
            private $scope: ISettingsUtilitiesUserGroupDetailsScope,
            private $state: ng.ui.IStateService,
            private $stateParams: IUserGroupDetailsParams,
            private $confirm: IConfirmFactory,
            private validationService: any) {

            this.pageName = 'User Groups';
            this.equityHolderGroupId = Number(this.$stateParams.id);
            this.isNewUserGroup = this.equityHolderGroupId === 0;
            
            this.trackUserIds = [];
            this.currentAvailableMembers = [];
            this.previouslySelectedIndex = -1;

            this.validationContext = {
                userGroupDetailFrom: true,
                isValid: () => this.validationContext.userGroupDetailFrom
            };

            this.actionList = [
                { displayName: "Save", action: this.saveChanges, disabled: false, safeForReadOnly: false },
                { displayName: "Save & Exit", action: this.saveChangesAndExit, disabled: false, safeForReadOnly: false },
                { displayName: "Exit Without Saving", action: this.exitWithoutSaving, disabled: false }
            ];

            this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
            this.loadUserGroupDetails();

            const defer = this.$q.defer();
            const filterOption =
            [
                { id: 'equityHolderCompanyInfo.relationship', value: ['Employee', 'Non-Employee'] },
                { id: 'equityHolderCompanyInfo.status', value: ['Active', 'Terminated'] }
            ] as IListPageServerFilter[];

            defer.resolve(filterOption);

            this.participantListView = {
                name: 'Participant Selection',
                columndefs: [
                    { displayName: 'NAME', field: nameof<IEquityHolderDto>('displayName'), visible: true },
                    { displayName: 'PARTICIPANT ID', field: nameof<IEquityHolderDto>('equityHolderCode'), visible: true },
                    { displayName: 'RELATIONSHIP', field: nameOfChain<IEquityHolderDto>().prop('equityHolderCompanyInfo').chain('relationship').name, visible: true, filter: { type: 'select' } },
                    { displayName: 'STATUS', field: nameOfChain<IEquityHolderDto>().prop('equityHolderCompanyInfo').chain('status').name, visible: true, filter: { type: 'select' } },
                    { displayName: 'TITLE', field: nameOfChain<IEquityHolderDto>().prop('equityHolderCompanyInfo').chain('title').name, visible: true }
                ],
                selectedrows: [],
                datapager: this.dataPager.bind(this),
                callingDataPager: this.reloadParticipantList.bind(this),
                serverfilterpromise: defer.promise as ng.IPromise<IListPageServerFilter[]>
            };

            this.callBackForReload = null;

            this.$scope.$watch(() => {
                if (this.$scope && this.$scope.userGroupDetailFrom) return this.$scope.userGroupDetailFrom.$valid;
                return null;
            },
                (value: boolean) => {
                    if (!angular.isUndefined(value))
                        this.validationContext.userGroupDetailFrom = value;
                });

            this.$scope.$on('manualValidation',
                () => { this.validationService.setFormDirty(this.$scope.userGroupDetailFrom) });
        }

        loadUserGroupDetails = (): void => {
            if (this.equityHolderGroupId > 0) {
                this.userGroupSvc.getEquityHolderGroup(this.equityHolderGroupId).then(result => {
                    this.userGroup = result;
                    this.trackUserIds = [];
                    this.trackUserIds.push(this.userGroup.headEquityHolderId);
                    this.userGroup.groupMembers.forEach(item => {
                        this.trackUserIds.push(item.equityHolderId);
                    });
                    if (!angular.isUndefined(this.callBackForReload) && this.callBackForReload !== null)
                        this.callBackForReload();
                });
            }
        }

        dataPager = (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: ISort): ng.IHttpPromise<IEquityHolderDto[]> => {
            const promise = this.userGroupSvc.getParticipantList(pageSize, pageNum, asOfDate, filters, sort);
            promise.then(result => {
                let copyOfResult = angular.copy(result.data);
                this.trackUserIds.forEach(id => {
                    copyOfResult = copyOfResult.filter(item => item.id !== id);
                });
                result.data = copyOfResult;
            }).finally(() => {
                this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = true;
            });
            return promise;
        }

        reloadParticipantList = (fn: () => void): void => {
            this.callBackForReload = fn;
        }

        setDefaultGroupHead = (): void => {
            if (this.participantListView.selectedrows.length === 1) {

                const headEquityHolder = this.participantListView.selectedrows[0] as IEquityHolderDto;

                if (angular.isUndefined(this.userGroup)) {
                    this.userGroup = {
                        id: this.equityHolderGroupId,
                        headEquityHolderId: headEquityHolder.id,
                        headEquityHolder: headEquityHolder,
                        groupMembers: [],
                        groupMemberManagementEnabled: false
                };
                } else {
                    const removalIndex = this.trackUserIds.indexOf(this.userGroup.headEquityHolderId);
                    if (removalIndex > -1) this.trackUserIds.splice(removalIndex, 1);

                    this.userGroup.headEquityHolderId = headEquityHolder.id;
                    this.userGroup.headEquityHolder = headEquityHolder;
                }

                if (this.trackUserIds.indexOf(headEquityHolder.id) < 0)
                    this.trackUserIds.push(headEquityHolder.id);

                this.userGroup.groupMemberManagementEnabled = false;
            }
            this.callBackForReload();
        }

        selectAvailableGroupMembers = (member: IEquityHolderGroupMemberDto, $event: KeyboardEvent): void => {
            let membersToAdd: IEquityHolderGroupMemberDto[] = [];
            if ($event.shiftKey && this.previouslySelectedIndex !== -1) {
                let firstIndex = this.previouslySelectedIndex;
                let secondIndex = this.userGroup.groupMembers.findIndex(a => a.equityHolderId === member.equityHolderId);
                if (secondIndex < this.previouslySelectedIndex) {
                    const temp = firstIndex;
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
            this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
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
            this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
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

        onChangeGroupMemberManagement = (): void => {
            if (this.userGroup.groupMemberManagementEnabled) {
                const groupMemberManagementEnabledVerbiage =
                    'By enabling this feature, the Group Head will be able to act on behalf of all Group Members within the participant portal. ' +
                        'Therefore, the Group Head will be able to exercise awards, sell shares, update payment information and accept grants if applicable on behalf of any Group Member. ' +
                        'Do you hereby confirm the Group Head may legally act on behalf of all Group Members ?';
                this.$confirm({ title: 'Disclaimer', text: groupMemberManagementEnabledVerbiage, ok: 'Confirm' }, { size: 'sm' }).catch(() => {
                    this.userGroup.groupMemberManagementEnabled = !this.userGroup.groupMemberManagementEnabled;
                });
            }
        }

        saveChanges = (): void => {
            if (this.validate()) {
                this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
                this.persistUserGroups(false);
            }
        }

        saveChangesAndExit = (): void => {
            if (this.validate()) {
                this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = false;
                this.persistUserGroups(true);
            }
        }

        validate = (): boolean => {
            const eventItem = 'User group';
            const isValid = this.validationContext.isValid();
            if (!isValid) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.clearAndError(eventItem,
                    'There are fields missing required for save. See the field(s) indicated below.');
                this.$scope.$broadcast("manualValidation", true);
                return isValid;
            } else {

                if (this.userGroup.groupMembers.length === 0) {
                    this.uiAlertsService.clearAndError(eventItem, 'Group Members cannot be empty. Please add at least 1 participant to group members.');
                    this.$scope.$broadcast("manualValidation", true);
                    return false;
                }
                return isValid;
            }
        }

        persistUserGroups = (shouldExit: boolean): void => {
            const eventItem = 'User group';
            this.uiAlertsService.clearAndSaving();
            const promise = this.userGroupSvc.saveEquityHolderGroup(this.userGroup);
            promise.then((result) => {

                if (!result.successful) {
                    if (result.errors.length > 0) {
                        this.uiAlertsService.clearAndErrors(eventItem, result.errors);
                        return;
                    }
                }

                if (!result.successfulWithWarnings) {
                    if (result.warnings.length > 0) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createWarningAlerts(result.warnings);
                        return;
                    }
                }

                if (this.userGroup.id === 0) {
                    this.userGroup.id = result.createdIds[0];
                }
                this.uiAlertsService.clearAndSuccess(eventItem);

            }).catch(error => {
                shouldExit = false;
                if (error && error.data) {
                    this.uiAlertsService.clearAndError(eventItem, 'Error saving user group.');
                }
            }).finally(() => {
                this.userGroupSvc.mainUtilitiesSvc.isInitialized.intialized = true;
                if (shouldExit) {
                    this.$state.go("UserGroups.List");
                } else if (this.userGroup.id > 0) {
                    this.equityHolderGroupId = this.userGroup.id;
                    this.loadUserGroupDetails();
                }
            });
        }

        exitWithoutSaving = (): void => {
            this.$state.go("UserGroups.List");
        }
    }
}