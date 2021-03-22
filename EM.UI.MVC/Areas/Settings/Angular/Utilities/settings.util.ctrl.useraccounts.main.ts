
namespace settings.utilities {
    class SettingsUserAccountDetailsListController implements ng.IController {
        public pageName: string = "User Accounts";

        public spinnerStatus = { active: true };
        public selectedItems = <UserAccount[]>[];
        public usersDataPager = this.dataPager.bind(this);

        public static $inject: string[] = [
            "utilitiesMainSvc",
            "userAccountSvc",
            "uiAlertsService",
            "$uibModal",
            "$scope",
            "$timeout",
            "$q",
            "$state",
            "$localStorage"
        ];

        public columnDefs: uiGrid.IColumnDef[] = [
            {
                field: nameof<UserAccount>("name"),
                displayName: 'NAME',
                visible: true
            },
            {
                field: nameof<UserAccount>("equityholderCode"),
                displayName: 'EQUITYHOLDER CODE',
                visible: true
            },
            {
                field: nameof<UserAccount>("displayLoginId"),
                displayName: 'LOGINID',
                visible: true
            },
            {
                field: nameof<UserAccount>("password"),
                displayName: 'PASSWORD',
                visible: true
            },
            {
                field: nameof<UserAccount>("roleName"),
                displayName: 'ROLE',
                visible: true
            },
            {
                field: nameof<UserAccount>("securityLevel"),
                displayName: 'SECURITY LEVEL',
                visible: true
            },
            {
                field: nameof<UserAccount>("status"),
                displayName: 'STATUS',
                visible: true,
                filter: { type: 'select' }
            },
            {
                field: nameof<UserAccount>("lastLogin"),
                displayName: 'LAST LOGIN',
                visible: true,
                cellFilter: "date:'MM/dd/yyyy'",
                filterCellFiltered: true,
                type: 'date',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: nameof<UserAccount>("ssoEnabled"),
                displayName: 'SSO ENABLED',
                visible: true,
                filter: { type: 'select' }
            },
            {
                field: nameof<UserAccount>("passwordMustChange"),
                displayName: 'PASSWORD MUST CHANGE',
                visible: true,
                filter: { type: 'select' }
            },
            {
                field: nameof<UserAccount>("accountDisabledStatus"),
                displayName: 'ACCOUNT DISABLED',
                visible: true,
                filter: { type: 'select' }
            }
        ];

        public actionList: uic.types.ICallbackAction[] = [
            {
                displayName: 'Unlock Accounts',
                action: () => this.toggleLockAccount(false),
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Lock Accounts',
                action: () => this.toggleLockAccount(true),
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Enable Accounts',
                action: () => this.toggleDisableAccounts(false),
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Disable Accounts',
                action: () => this.toggleDisableAccounts(true),
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Reset Passwords',
                action: () => this.resetAccounts(),
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Revert SSO to Standard Login',
                action: () => this.revertSSO(),
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Send Notification',
                action: () => this.sendNotification(),
                safeForReadOnly: false,
                disabled: false,
            },
            {
                displayName: 'REVEAL PASSWORDS',
                action: () => this.revealPasswords(),
                safeForReadOnly: true,
                disabled: false
            }
        ];

        localStorage: UserProfileLocalStorage;
        serverFilters: IPromise<unknown>;

        constructor(private utilitiesMainService: settings.utilities.MainUtilitiesService,
            private userAccountService: any,
            private uiAlertsService: any,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $scope: ng.IScope,
            private $timeout: ng.ITimeoutService,
            private $q: IQService,
            private $state: ng.ui.IStateService,
            private $localStorage: LocalStorageService) {

            this.uiAlertsService.clearAlerts();

            if (this.$localStorage["userProfileLocal"] == null) {
                this.$localStorage.set("userProfileLocal", {});
            }
            this.localStorage = $localStorage["userProfileLocal"];

            this.userAccountService.loadDefaults()
                .then((result) => {

                    //assign the notification drop down target
                    this.userAccountService.options.notificationTarget = this.userAccountService.propToArray(result.notificationTarget);

                    this.utilitiesMainService.isInitialized.intialized = true;
                    this.userAccountService.isInitialized.initialized = true;
                });


            var fixedSatus = ['Active', 'Locked', 'New', 'Reset', 'Disabled'];
            var fixedSsoEnabled = ['No', 'Yes'];
            var fixedPasswordMustChange = ['No', 'Yes'];
            var fixedAccountDisabled = ['No', 'Yes'];
            var defer = $q.defer();
            var filterOptionsObj = [];
            var filter1 = { id: 'status', value: fixedSatus };
            var filter2 = { id: 'ssoEnabled', value: fixedSsoEnabled };
            var filter3 = { id: 'passwordMustChange', value: fixedPasswordMustChange };
            var filter4 = { id: 'accountDisabled', value: fixedAccountDisabled };
            filterOptionsObj.push(filter1);
            filterOptionsObj.push(filter2);
            filterOptionsObj.push(filter3);
            filterOptionsObj.push(filter4);
            defer.resolve(filterOptionsObj);
            this.serverFilters = defer.promise;

            this.$scope.$watch(() => this.selectedItems.length, () => {
                if (this.selectedItems.length) {
                    for (let i = 0; i < this.actionList.length - 2; i++) {
                        this.actionList[i].disabled = false;
                    }

                } else {
                    for (let i = 0; i < this.actionList.length - 2; i++) {
                        this.actionList[i].disabled = true;
                    }
                }
            });



        }

        public closeAlert = (index): void => this.uiAlertsService.closeAlert(index);


        // functions MUST appear above the action list due to hoisting issues

        //function to lock/unlock accounts
        public toggleLockAccount = (toggle: boolean) => {
            this.selectedItems.forEach((user) => user.accountDisabled = toggle ? "Yes" : "No");
            this.userActionHandler(this.userAccountService.updateUserAccounts);
        };

        //function to disable/enable accounts
        public toggleDisableAccounts = (toggle: boolean): void => {
            this.selectedItems.forEach((user) => user.accountPermanentDisabled = toggle ? "Yes" : "No");
            this.userActionHandler(this.userAccountService.updateUserAccounts);
        };

        //function to reset passwords
        public resetAccounts = () => {
            this.userActionHandler(this.userAccountService.resetUserAccountPassword);
        };

        //function to revert sso to standard login
        public revertSSO = () => {
            this.selectedItems.forEach((user) => {
                user.passwordMustChange = 'Yes';
                user.ssoEnabled = 'No';
            });
            this.userActionHandler(this.userAccountService.updateUserAccounts);
        };


        public userActionHandler(actionMethod: (items: UserAccount[]) => any): void {
            this.spinnerStatus.active = true;
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();

            //update user accounts
            var userAccountsPromise = actionMethod(this.selectedItems);
            userAccountsPromise.then((response) => {
                if (!response.successful) {
                    this.uiAlertsService.createErrorAlert(response.errors[0]);
                    return;
                }

                this.$state.go("UserAccounts", null, { reload: true });
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavedAlert();
            });

            userAccountsPromise.catch(function (err) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            });
            userAccountsPromise.finally(function () {
                this.spinnerStatus.active = false;
            });
        };

        //function to send notification
        public sendNotification(): void {

            var modalInstance = this.$uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Utilities/settings.util.modal.sendnotification.html',
                controller: 'settingsUserAccountSendNotificationController',
                controllerAs: 'ctrl',
                size: 'send-notificaton'
            });

            modalInstance.result.then((results) => {
                this.spinnerStatus.active = true;
                this.uiAlertsService.clearAlerts();
                var notificationDto =
                {
                    userIds: this.selectedItems.map(_ => _.id),
                    fromEmailAddress: results.fromEmailAddress,
                    subject: results.subject,
                    emailBody: results.body,
                    targetGroup: results.targetGroup
                };


                if (results.targetGroup === "S" && !this.selectedItems.length) {
                    //set send notification alert
                    const alert: IAlert = {
                        type: "danger",
                        message: "No users selected for sending notification ..."
                    };

                    this.uiAlertsService.addNewAlert(alert);
                    this.spinnerStatus.active = false;
                    return;
                }

                //set send notification alert
                const alert: IAlert = {
                    type: "info",
                    message: "Sending notification ..."
                };
                this.uiAlertsService.addNewAlert(alert);

                //send notification to the target group
                var sendNotificationPromise = this.userAccountService.sendNotification(notificationDto);
                sendNotificationPromise.then((response) => {
                    if (!response.successful) {
                        this.uiAlertsService.createErrorAlert(response.errors[0]);
                        return;
                    }

                    this.$state.go("UserAccounts", null, { reload: true });

                    //success alert
                    const alert: IAlert = {
                        type: "success",
                        message: "Notification sent successfully"
                    };
                    this.uiAlertsService.addNewAlert(alert);

                });
                sendNotificationPromise.catch((err) => this.uiAlertsService.createErrorAlert(err));
                sendNotificationPromise.finally(() => {

                    for (var i = 0; i < this.uiAlertsService.alerts.length; i += 1) {
                        if (this.uiAlertsService.alerts[i].message === "Sending notification ...") {
                            this.uiAlertsService.closeAlert(i);
                        }
                    };

                    this.spinnerStatus.active = false;
                });
            });

        };

        public revealPasswords() {
            this.selectedItems.forEach((user) => {
                if (user.passwordMustChange === "Yes" && user.actualPassword) {
                    user.password = user.actualPassword;
                }
            });
        }

        //set the data source
        public dataPager(pageSize, pageNum, asOfDate, filters, sort) {
            if (angular.isUndefined(filters)) {
                filters = {}
            }

            return this.userAccountService.getuserAccountDetailList(pageSize, pageNum, filters, sort);
        }


        public datatransformer(users) {
            users.forEach((user) => {
                user.accountDisabledStatus = user.accountDisabled;

                if (user.passwordMustChange === "Yes") {
                    const password = user.password;
                    user.password = "********";
                    user.actualPassword = password;
                }
                if (user.accountPermanentDisabled == "Yes")
                    user.accountDisabledStatus = "Yes";
            });
            return users;
        }
    }

    (() => {     
        "use strict";

        angular.module("settings.util")
            .controller("settingsUserAccountDetailsListController", SettingsUserAccountDetailsListController);
    })();
}




