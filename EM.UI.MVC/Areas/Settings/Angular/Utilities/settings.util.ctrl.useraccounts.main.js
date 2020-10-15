"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        (function () {
            "use strict";
            angular.module("settings.util").controller("settingsUserAccountDetailsListController", SettingsUserAccountDetailsListController);
        })();
        var SettingsUserAccountDetailsListController = /** @class */ (function () {
            function SettingsUserAccountDetailsListController(utilitiesMainService, userAccountService, uiAlertsService, $uibModal, $scope, $timeout, $q, $state, $localStorage) {
                var _this = this;
                this.utilitiesMainService = utilitiesMainService;
                this.userAccountService = userAccountService;
                this.uiAlertsService = uiAlertsService;
                this.$uibModal = $uibModal;
                this.$scope = $scope;
                this.$timeout = $timeout;
                this.$q = $q;
                this.$state = $state;
                this.$localStorage = $localStorage;
                this.pageName = "User Accounts";
                this.spinnerStatus = { active: true };
                this.selectedItems = [];
                this.columnDefs = [
                    {
                        field: nameof("name"),
                        displayName: 'NAME',
                        visible: true
                    },
                    {
                        field: nameof("equityholderCode"),
                        displayName: 'EQUITYHOLDER CODE',
                        visible: true
                    },
                    {
                        field: nameof("displayLoginId"),
                        displayName: 'LOGINID',
                        visible: true
                    },
                    {
                        field: nameof("password"),
                        displayName: 'PASSWORD',
                        visible: true
                    },
                    {
                        field: nameof("roleName"),
                        displayName: 'ROLE',
                        visible: true
                    },
                    {
                        field: nameof("securityLevel"),
                        displayName: 'SECURITY LEVEL',
                        visible: true
                    },
                    {
                        field: nameof("status"),
                        displayName: 'STATUS',
                        visible: true,
                        filter: { type: 'select' }
                    },
                    {
                        field: nameof("lastLogin"),
                        displayName: 'LAST LOGIN',
                        visible: true,
                        cellFilter: "date:'MM/dd/yyyy'",
                        filterCellFiltered: true,
                        type: 'date',
                        cellClass: 'grid-align-center',
                        headerCellClass: 'grid-align-center'
                    },
                    {
                        field: nameof("ssoEnabled"),
                        displayName: 'SSO ENABLED',
                        visible: true,
                        filter: { type: 'select' }
                    },
                    {
                        field: nameof("passwordMustChange"),
                        displayName: 'PASSWORD MUST CHANGE',
                        visible: true,
                        filter: { type: 'select' }
                    },
                    {
                        field: nameof("accountDisabled"),
                        displayName: 'ACCOUNT DISABLED',
                        visible: true,
                        filter: { type: 'select' }
                    }
                ];
                this.actionList = [
                    {
                        displayName: 'Unlock Accounts',
                        action: function () { return _this.toggleLockAccount(false); },
                        disabled: true,
                        safeForReadOnly: false
                    },
                    {
                        displayName: 'Lock Accounts',
                        action: function () { return _this.toggleLockAccount(true); },
                        disabled: true,
                        safeForReadOnly: false
                    },
                    {
                        displayName: 'Enable Accounts',
                        action: function () { return _this.toggleDisableAccounts(false); },
                        disabled: true,
                        safeForReadOnly: false
                    },
                    {
                        displayName: 'Disable Accounts',
                        action: function () { return _this.toggleDisableAccounts(true); },
                        disabled: true,
                        safeForReadOnly: false
                    },
                    {
                        displayName: 'Reset Passwords',
                        action: function () { return _this.resetAccounts(); },
                        disabled: true,
                        safeForReadOnly: false
                    },
                    {
                        displayName: 'Revert SSO to Standard Login',
                        action: function () { return _this.revertSSO(); },
                        disabled: true,
                        safeForReadOnly: false
                    },
                    {
                        displayName: 'Send Notification',
                        action: function () { return _this.sendNotification(); },
                        safeForReadOnly: false,
                        disabled: false,
                    },
                    {
                        displayName: 'REVEAL PASSWORDS',
                        action: function () { return _this.revealPasswords(); },
                        safeForReadOnly: true,
                        disabled: false
                    }
                ];
                this.closeAlert = function (index) { return _this.uiAlertsService.closeAlert(index); };
                // functions MUST appear above the action list due to hoisting issues
                //function to lock/unlock accounts
                this.toggleLockAccount = function (toggle) {
                    _this.selectedItems.forEach(function (user) { return user.accountDisabled = toggle ? "Yes" : "No"; });
                    _this.updateUserAccounts();
                };
                //function to disable/enable accounts
                this.toggleDisableAccounts = function (toggle) {
                    _this.selectedItems.forEach(function (user) { return user.accountPermanentDisabled = toggle ? "Yes" : "No"; });
                    _this.updateUserAccounts();
                };
                //function to reset passwords
                this.resetAccounts = function () {
                    _this.selectedItems.forEach(function (user) { return user.accountDisabled = 'Yes'; });
                    _this.updateUserAccounts();
                };
                //function to revert sso to standard login
                this.revertSSO = function () {
                    _this.selectedItems.forEach(function (user) {
                        user.passwordMustChange = 'Yes';
                        user.ssoEnabled = 'No';
                    });
                    _this.updateUserAccounts();
                };
                this.uiAlertsService.clearAlerts();
                if (this.$localStorage["userProfileLocal"] == null) {
                    this.$localStorage.set("userProfileLocal", {});
                }
                this.localStorage = $localStorage["userProfileLocal"];
                this.userAccountService.loadDefaults()
                    .then(function (result) {
                    //assign the notification drop down target
                    _this.userAccountService.options.notificationTarget = _this.userAccountService.propToArray(result.notificationTarget);
                    _this.utilitiesMainService.isInitialized.intialized = true;
                    _this.userAccountService.isInitialized.initialized = true;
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
                $scope.$watch('selectedItems', function () {
                    if (_this.selectedItems.length) {
                        for (var i = 0; i < _this.actionList.length - 2; i++) {
                            _this.actionList[i].disabled = false;
                        }
                    }
                    else {
                        for (var i = 0; i < _this.actionList.length - 2; i++) {
                            _this.actionList[i].disabled = true;
                        }
                    }
                });
            }
            SettingsUserAccountDetailsListController.prototype.updateUserAccounts = function () {
                var _this = this;
                this.spinnerStatus.active = true;
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                //update user accounts
                var userAccountsPromise = this.userAccountService.updateUserAccounts(this.selectedItems);
                userAccountsPromise.then(function (response) {
                    if (!response.successful) {
                        _this.uiAlertsService.createErrorAlert(response.errors[0]);
                        return;
                    }
                    _this.$state.go("UserAccounts", null, { reload: true });
                    _this.uiAlertsService.clearAlerts();
                    _this.uiAlertsService.createSavedAlert();
                });
                userAccountsPromise.catch(function (err) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                userAccountsPromise.finally(function () {
                    this.spinnerStatus.active = false;
                });
            };
            ;
            //function to send notification
            SettingsUserAccountDetailsListController.prototype.sendNotification = function () {
                var _this = this;
                var modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Settings/Angular/Utilities/settings.util.modal.sendnotification.html',
                    controller: 'settingsUserAccountSendNotificationController',
                    controllerAs: 'ctrl',
                    size: 'send-notificaton'
                });
                modalInstance.result.then(function (results) {
                    _this.spinnerStatus.active = true;
                    _this.uiAlertsService.clearAlerts();
                    var notificationDto = {
                        userIds: _this.selectedItems.map(function (_) { return _.id; }),
                        fromEmailAddress: results.fromEmailAddress,
                        subject: results.subject,
                        emailBody: results.body,
                        targetGroup: results.targetGroup
                    };
                    if (results.targetGroup === "S" && !_this.selectedItems.length) {
                        //set send notification alert
                        var alert_1 = {
                            type: "danger",
                            message: "No users selected for sending notification ..."
                        };
                        _this.uiAlertsService.addNewAlert(alert_1);
                        _this.spinnerStatus.active = false;
                        return;
                    }
                    //set send notification alert
                    var alert = {
                        type: "info",
                        message: "Sending notification ..."
                    };
                    _this.uiAlertsService.addNewAlert(alert);
                    //send notification to the target group
                    var sendNotificationPromise = _this.userAccountService.sendNotification(notificationDto);
                    sendNotificationPromise.then(function (response) {
                        if (!response.successful) {
                            _this.uiAlertsService.createErrorAlert(response.errors[0]);
                            return;
                        }
                        _this.$state.go("UserAccounts", null, { reload: true });
                        //success alert
                        var alert = {
                            type: "success",
                            message: "Notification sent successfully"
                        };
                        _this.uiAlertsService.addNewAlert(alert);
                    });
                    sendNotificationPromise.catch(function (err) { return _this.uiAlertsService.createErrorAlert(err); });
                    sendNotificationPromise.finally(function () {
                        for (var i = 0; i < _this.uiAlertsService.alerts.length; i += 1) {
                            if (_this.uiAlertsService.alerts[i].message === "Sending notification ...") {
                                _this.uiAlertsService.closeAlert(i);
                            }
                        }
                        ;
                        _this.spinnerStatus.active = false;
                    });
                });
            };
            ;
            SettingsUserAccountDetailsListController.prototype.revealPasswords = function () {
                this.selectedItems.forEach(function (user) {
                    if (user.passwordMustChange === "Yes" && user.actualPassword) {
                        user.password = user.actualPassword;
                    }
                });
            };
            //set the data source
            SettingsUserAccountDetailsListController.prototype.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
                if (angular.isUndefined(filters)) {
                    filters = {};
                }
                return this.userAccountService.getuserAccountDetailList(pageSize, pageNum, filters, sort);
            };
            SettingsUserAccountDetailsListController.prototype.datatransformer = function (users) {
                users.forEach(function (user) {
                    if (user.passwordMustChange === "Yes") {
                        var password = user.password;
                        user.password = "********";
                        user.actualPassword = password;
                    }
                    if (user.accountPermanentDisabled == "YES")
                        user.accountDisabled = "YES";
                });
                return users;
            };
            SettingsUserAccountDetailsListController.$inject = [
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
            return SettingsUserAccountDetailsListController;
        }());
        angular.module('settings.util').service('utilitiesMainSvc', utilities.MainUtilitiesService);
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.util.ctrl.useraccounts.main.js.map