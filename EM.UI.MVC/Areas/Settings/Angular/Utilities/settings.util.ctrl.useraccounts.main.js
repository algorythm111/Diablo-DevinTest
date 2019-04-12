(function () {
    angular.module("settings.util")
    .controller("settingsUserAccountDetailsListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["utilitiesMainSvc", "userAccountSvc", "uiAlertsService", "$uibModal", "$scope", "$timeout", "$q", "$state", "$localStorage"];
    function ctrlFn(utilitiesMainSvc, userAccountSvc, uiAlertsService, $uibModal, $scope, $timeout, $q, $state, $localStorage) {
        var vm = this;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.userAccountService = userAccountSvc;
        uiAlertsService.clearAlerts();

        vm.spinner = {
            active: true
        };

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];

        if (vm.localStorage.accessibleMenus.indexOf("SETTINGS.UTILITIES.USERACCOUNTS") === -1) {
            $state.go("LookupTables");
        }
        // data to be passed into the list page directive
        vm.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        vm.pageName = "User Accounts";

        // selected participants for bulk edit
        $scope.selectedUsers = { rows: [] };

        //colse alerts
        vm.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        //load defaults
        //call the function to load options
        vm.userAccountService.loadDefaults()
            .then(function (result) {

                //assign the notification drop down target
                vm.userAccountService.options.notificationTarget = vm.userAccountService.propToArray(result.notificationTarget);

                vm.utilitiesMainService.isInitialized.intialized = true;
                vm.userAccountService.isInitialized.initialized = true;
            });

        var fixedSatus = ['Active', 'Locked', 'New', 'Reset'];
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
        vm.serverFilters = defer.promise;

        // column definitions to be passed into the list page directive
        vm.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false },
            { field: 'equityholderCode', displayName: 'EQUITYHOLDER CODE', visible: true, enableColumnMenu: false },
            { field: 'displayLoginId', displayName: 'LOGINID', visible: true, enableColumnMenu: false },
            { field: 'password', displayName: 'PASSWORD', visible: true, enableColumnMenu: false },
            { field: 'roleName', displayName: 'ROLE', visible: true, enableColumnMenu: false },
            { field: 'securityLevel', displayName: 'SECURITY LEVEL', visible: true, enableColumnMenu: false },
            { field: 'status', displayName: 'STATUS', visible: true, enableColumnMenu: false, filter: { type: 'select' } },
            { field: 'lastLogin', displayName: 'LAST LOGIN', visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'ssoEnabled', displayName: 'SSO ENABLED', visible: true, enableColumnMenu: false, filter: { type: 'select' } },
            { field: 'passwordMustChange', displayName: 'PASSWORD MUST CHANGE', visible: true, enableColumnMenu: false, filter: { type: 'select' } },
            { field: 'accountDisabled', displayName: 'ACCOUNT DISABLED', visible: true, enableColumnMenu: false, filter: { type: 'select' } }
        ];



        // functions MUST appear above the action list due to hoisting issues

        //function to unlock accounts
        vm.unlockAccounts = function () {
            vm.spinner.active = true;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            $scope.selectedUsers.rows.forEach(function (user) {
                user.accountDisabled = 'No';
            });

            //update user accounts
            var userAccountsPromise = vm.userAccountService.updateUserAccounts($scope.selectedUsers.rows);
            userAccountsPromise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                $state.go("UserAccounts", null, { reload: true });

                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
            userAccountsPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            userAccountsPromise.finally(function () {
                vm.spinner.active = false;
            });

        };

        //function to lock accounts
        vm.lockAccounts = function () {
            vm.spinner.active = true;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            $scope.selectedUsers.rows.forEach(function (user) {
                user.accountDisabled = 'Yes';
            });

            //update user accounts
            var userAccountsPromise = vm.userAccountService.updateUserAccounts($scope.selectedUsers.rows);
            userAccountsPromise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                $state.go("UserAccounts", null, { reload: true });

                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
            userAccountsPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            userAccountsPromise.finally(function () {
                vm.spinner.active = false;
            });
        };

        //function to reset passwords
        vm.resetAccounts = function () {
            vm.spinner.active = true;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            $scope.selectedUsers.rows.forEach(function (user) {
                user.accountDisabled = 'Yes';
            });

            //reset password
            var userAccountsPromise = vm.userAccountService.resetUserAccountPassword($scope.selectedUsers.rows);
            userAccountsPromise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                $state.go("UserAccounts", null, { reload: true });

                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
            userAccountsPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            userAccountsPromise.finally(function () {
                vm.spinner.active = false;
            });
        };


        //function to revert sso to standard login
        vm.revertSSO = function () {
            vm.spinner.active = true;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            $scope.selectedUsers.rows.forEach(function (user) {
                user.passwordMustChange = 'Yes';
                user.ssoEnabled = 'No';
            });

            //update user accounts
            var userAccountsPromise = vm.userAccountService.updateUserAccounts($scope.selectedUsers.rows);
            userAccountsPromise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                $state.go("UserAccounts", null, { reload: true });

                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
            userAccountsPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            userAccountsPromise.finally(function () {
                vm.spinner.active = false;
            });

        };

        //function to send notification
        vm.sendNotification = function () {

            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Utilities/settings.util.modal.sendnotification.html',
                controller: 'settingsUserAccountSendNotificationController',
                controllerAs: 'ctrl',
                size: 'send-notificaton'
            });

            modalInstance.result.then(function (results) {

                vm.spinner.active = true;
                uiAlertsService.clearAlerts();
                var notificationDto = { userIds: [] };

                $scope.selectedUsers.rows.forEach(function (user) {
                    notificationDto.userIds.push(user.id);
                });

                notificationDto.fromEmailAddress = results.fromEmailAddress;
                notificationDto.subject = results.subject;
                notificationDto.emailBody = results.body;
                notificationDto.targetGroup = results.targetGroup;

                if (results.targetGroup === "S" && $scope.selectedUsers.rows.length === 0) {
                    //set send notification alert
                    alert.type = "danger";
                    alert.message = "No users selected for sending notification ...";
                    uiAlertsService.addNewAlert(alert);
                    vm.spinner.active = false;
                    return;
                }

                //set send notification alert
                alert.type = "info";
                alert.message = "Sending notification ...";
                uiAlertsService.addNewAlert(alert);

                //send notification to the target group
                var sendNotificationPromise = vm.userAccountService.sendNotification(notificationDto);
                sendNotificationPromise.then(function result(resp) {
                    if (!resp.successful) {
                        uiAlertsService.createErrorAlert(resp.errors[0]);
                        return;
                    }

                    $state.go("UserAccounts", null, { reload: true });

                    //success alert
                    var alert = {};
                    alert.type = "success";
                    alert.message = "Notification sent successfully";
                    uiAlertsService.addNewAlert(alert);

                });
                sendNotificationPromise.catch(function (err) {
                    uiAlertsService.createErrorAlert(err);
                });
                sendNotificationPromise.finally(function () {

                    for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                        if (uiAlertsService.alerts[i].message === "Sending notification ...") {
                            uiAlertsService.closeAlert(i);
                        }
                    };

                    vm.spinner.active = false;
                });
            });

        };

        vm.revealPasswords = function() {
            $scope.selectedUsers.rows.forEach(function (row) {
                if (row.passwordMustChange === "Yes" && row.actualPassword) {
                    row.password = row.actualPassword;
                }
            });
        }

        //set up action lists
        vm.actionList = [
            {
                displayName: 'Unlock Accounts',
                action: vm.unlockAccounts,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Lock Accounts',
                action: vm.lockAccounts,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Reset Passwords',
                action: vm.resetAccounts,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Revert SSO to Standard Login',
                action: vm.revertSSO,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Send Notification',
                action: vm.sendNotification,
                safeForReadOnly: false
            },
            {
                displayName: 'REVEAL PASSWORDS',
                action: vm.revealPasswords,
                safeForReadOnly: true
            }
        ];

        //set the data source
        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {

            if (angular.isUndefined(filters)) {
                filters = {}
            }

            var promise = vm.userAccountService.getuserAccountDetailList(pageSize, pageNum, filters, sort);
            return promise;
        }

        vm.datatransformer = function(data) {
            data.forEach(function(row) {
                if (row.passwordMustChange === "Yes") {
                    var password = row.password;
                    row.password = "********";
                    row.actualPassword = password;
                }
            });
            return data;
        }

        //on change of selected uses add / remove action lists with are relevant
        $scope.$watch('selectedUsers.rows', function () {
            var i;
            if ($scope.selectedUsers.rows.length === 0) {
                for (i = 0; i < vm.actionList.length - 2; i++) {
                    vm.actionList[i].disabled = true;
                }
            } else {
                for (i = 0; i < vm.actionList.length - 2; i++) {
                    vm.actionList[i].disabled = false;
                }
            }
        });
    }
})();