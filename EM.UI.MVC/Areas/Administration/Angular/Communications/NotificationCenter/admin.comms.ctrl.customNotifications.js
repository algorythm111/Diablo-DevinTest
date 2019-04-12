(function () {
    'use strict';

    angular.module('admin.comms').controller('customNotificationsController', dirFn);

    dirFn.$inject = ["notificationService", "$uibModal", "uiAlertsService", "commsMainSvc", "$scope", "$q", "$confirm", "$state"];

    function dirFn(notificationService, $uibModal, uiAlertsService, commsMainSvc, $scope, $q, $confirm, $state) {

        var vm = this;
        commsMainSvc.isInitialized.initialized = true;
        vm.pageName = "Notification Center";

        vm.notificationService = notificationService;
        vm.dataSourcePromise = notificationService.getAllNotifications();

        // list-page variables
        vm.selectedNotifications = [];
        vm.spinnerStatus = { active: false };
        vm.columnDefs = [
            { field: "workflowItem.codeDescription", displayName: "NOTIFICATION EVENT", visible: true, enableColumnMenu: false },
            { field: "fromAddress", displayName: "FROM", visible: true, enableColumnMenu: false },
            { field: "subject", displayName: "SUBJECT", visible: true, enableColumnMenu: false },
            { field: "message", displayName: "MESSAGE", visible: true, enableColumnMenu: false },
            { field: "lastUpdated", displayName: "LAST UPDATED", visible: true, enableColumnMenu: false }
        ];

        // row on click to notification detail 
        vm.clickToViewNotification = function (rowEntity) {
            uiAlertsService.clearAlerts();
            
            // new custom notification pop up
            var uibModalInsance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.modal.notificationNew.html',
                controller: 'notificationNewController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'medium',
                resolve: {
                    action: function () {
                        return 'update';
                    },
                    detail: function() {
                        return angular.copy(rowEntity);
                    }
                }
            });

            uibModalInsance.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        }

        
        vm.addNewNotifications = function () {

            uiAlertsService.clearAlerts();

            // new custom notification pop up
            var uibModalInsance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.modal.notificationNew.html',
                controller: 'notificationNewController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'medium',
                resolve: {
                    action: function () {
                        return 'new';
                    },
                    detail: function () {
                        return null;
                    }
                }
            });

            uibModalInsance.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        }

        vm.cloneSelectedNotification = function () {

            uiAlertsService.clearAlerts();

            if (vm.selectedNotifications.length === 1) {

                // cloned notification pop up
                var uibModalInsance = $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.modal.notificationNew.html',
                    controller: 'notificationNewController',
                    controllerAs: 'ctrl',
                    backdrop: 'static',
                    keyboard: false,
                    size: 'medium',
                    resolve: {
                        action: function () {
                            return 'clone';
                        },
                        detail: function () {
                            return angular.copy(vm.selectedNotifications[0]);
                        }
                    }
                });

                uibModalInsance.result.then(function (result) {
                    uiAlertsService.addNewAlert(result);
                    $state.reload();

                });
            }
        }

        vm.deleteSelectedNotifications = function () {

            $confirm({ text: 'Deleting the selected notification(s) cannot be reversed. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + vm.selectedNotifications.length + ' notificationi(s).'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                vm.selectedNotifications.forEach(function (notification) {

                    promises.push(notificationService.deleteNotification(notification.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) {
                             successfulCount++;
                        }
                    });

                    if (successfulCount === vm.selectedNotifications.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' notification(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all notification(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    vm.refreshAfterDelDirFn();

                    vm.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    vm.spinnerStatus.active = false;

                });
            });
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        vm.actionList = [
            {
                displayName: 'NEW CUSTOM NOTIFICATION',
                action: vm.addNewNotifications,
                disabled: false,
                safeForReadOnly: false
            },
            {
                displayName: 'CLONE SELECTED',
                action: vm.cloneSelectedNotification,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: vm.deleteSelectedNotifications,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        $scope.$watch(function () {
            return vm.selectedNotifications;
            },
            function() {
                // index_1: clone selected
                vm.actionList[1].disabled = !(vm.selectedNotifications.length === 1);
                // index_2: delete selected
                vm.actionList[2].disabled = vm.selectedNotifications.length === 0;
            });
    }


})();