namespace settings.restrictions {
    class ApplyRestrictionsController {
        RestrictionType = RestrictionType;
        filterKeyword: string = '';
        isBulkMode: boolean = false;
        selectAll: boolean = false;

        users: IUserRestriction[] = [];
        filteringEntities: IFilteringEntity[] = [];
        maskingEntities: IMaskingEntity[] = [];
        reportRestrictionEntities: IReportRestrictionEntity[] = [];

        selectedUserId: number = -1;
        selectedMaskId: number = null;
        selectedFilterId: number = null;
        selectedReportRestrictionId: number = null;

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "BULK EDIT MODE",
                action: () => {
                    this.isBulkMode = !this.isBulkMode;
                    this.actionList[0].displayName = (!this.isBulkMode ? "BULK EDIT MODE" : "SINGLE EDIT MODE");
                    this.selectedUserId = -1;
                    this.selectedMaskId = (this.isBulkMode ? -1 : null);
                    this.selectedFilterId = (this.isBulkMode ? -1 : null);
                    this.selectedReportRestrictionId = (this.isBulkMode ? -1 : null);
                    this.selectAll = false;
                    this.users.forEach(user => user.selected = false);
                },
                disabled: false,
            }
        ];

        static readonly $inject = [
            "restrictionSvc",
            "maskingSvc",
            "filteringSvc",
            "reportRestrictionSvc",
            '$localStorage',
            'uiAlertsService',
            '$confirm'
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private maskingSvc: MaskingService,
            private filteringSvc: FilteringService,
            private reportRestrictionSvc: ReportRestrictionService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $confirm) {
            this.getUsers();
            this.getMaskingEntities();
            this.getFilteringEntities();
            this.getReportRestrictions();
        }

        stopClickEvent(event) {
            this.resetRestricitons();
            event.stopPropagation();
        }

        selectAllUsers(event) {
            this.resetRestricitons();
            this.users.forEach(x => x.selected = this.selectAll);
        }

        resetRestricitons() {
            this.selectedMaskId = -1;
            this.selectedFilterId = -1;
            this.selectedReportRestrictionId = -1;
        }

        userSelected(user: IUserRestriction, ind: number) {
            this.uiAlertsService.clearAlerts();
            if (this.isBulkMode) return;
            this.selectedUserId = user.userId;
            this.selectedMaskId = user.maskId;
            this.selectedFilterId = user.filterId;
            this.selectedReportRestrictionId = user.reportRestrictionId;
        }

        restrictionChange(id: number, type: RestrictionType) {
            if (id == -1) { return; }

            this.uiAlertsService.clearAlerts();
            this.restrictionSvc.isLoading = true;

            let userIds: number[] = [];
            if (this.isBulkMode) {
                this.users.filter(u => u.selected).forEach(u => userIds.push(u.userId));
            }
            else {
                userIds.push(this.selectedUserId);
            }

            this.restrictionSvc.saveRestriction(userIds, id, type).then((res) => {
                if (res.successful) {
                    userIds.forEach(selectedUserId => {
                        let user = this.users.find(x => x.userId == selectedUserId);
                        console.log(id);
                        switch (type) {
                            case RestrictionType.Masking:
                                user.maskId = id;
                                break;
                            case RestrictionType.Filtering:
                                user.filterId = id;
                                break;
                            case RestrictionType.ReportRestriction:
                                user.reportRestrictionId = id;
                                break;
                        }
                    });
                    this.uiAlertsService.clearAndSuccess('Save Successful');
                } else {
                    this.uiAlertsService.clearAndError('danger', 'Error while saving');
                }
            }).catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }

        hasRestrictions(user: IUserRestriction) {
            return user.maskId || user.filterId || user.reportRestrictionId;
        }

        selectedUserCount() {
            return this.users.filter(u => u.selected === true).length;
        }

        getToolTip(user: IUserRestriction) {
            if (!this.hasRestrictions(user)) { return null; }

            return [
                'Masking: ',
                this.maskingEntities.find(e => e.id === user.maskId)?.name,
                '\nFiltering: ',
                this.filteringEntities.find(e => e.id === user.filterId)?.name,
                '\nReport:    ',
                this.reportRestrictionEntities.find(e => e.id === user.reportRestrictionId)?.name
            ].join('');
        }

        private getUsers() {
            this.restrictionSvc.isLoading = true;
            this.restrictionSvc.getUserRestrictions().then((entities: [IUserRestriction]) => {
                this.users = entities;
            }).catch((err) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }

        private getMaskingEntities() {
            this.restrictionSvc.isLoading = true;
            this.maskingSvc.getMaskingEntities().then((entities: any) => {
                this.maskingEntities = entities.map(e => {
                    return {
                        id: e.maskId,
                        name: e.maskName,
                        selected: false
                    }
                });
            }).catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }

        private getFilteringEntities() {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilteringEntities().then((entities: any) => {
                this.filteringEntities = entities.filters.map(e => {
                    return {
                        id: e.filterId,
                        name: e.filterName,
                        selected: false
                    }
                });
            }).catch((err) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }

        private getReportRestrictions() {
            this.restrictionSvc.isLoading = true;
            this.reportRestrictionSvc.getReportRestrictions().then((entities: any) => {
                this.reportRestrictionEntities = entities.map(e => {
                    return {
                        id: e.restrictionId,
                        name: e.restrictionName,
                        selected: false,
                        isDeleted: "N"
                    }
                }).sort((a, b) => a.name.toLowerCase().localeCompare(b.name.toLowerCase()));
            }).catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .controller('applyRestrictionsController', ApplyRestrictionsController);
    })();
}