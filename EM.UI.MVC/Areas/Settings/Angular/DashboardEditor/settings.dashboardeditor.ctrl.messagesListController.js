(function () {
    'use strict';

    angular.module("settings.dashboardEditor")
        .controller("settingsMessagesListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["dashboardEditorSvc", "$uibModal", "uiAlertsService", "$scope", "$confirm", "$q", "$state"];
    function ctrlFn(dashboardEditorSvc, $uibModal, uiAlertsService, $scope, $confirm, $q, $state) {
        var me = this;
        me.editorService = dashboardEditorSvc;
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.refreshAfterDelDirFn = null;
        me.selectedMessages = [];
 
        setTimeout(function () { currentContext.set("SETTINGS.DASHBOARDEDITOR") }, 10);

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Messages Editor";

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'roleId', displayName: 'ROLE ID', type: 'number', visible: true },
            { field: 'messageTitle', displayName: 'MESSAGE TITLE', visible: true },
            { field: 'message', displayName: 'MESSAGE', visible: true },
            { field: 'widget', displayName: 'WIDGET', visible: true },
            { field: 'firstDisplayDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'FIRST DISPLAY DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'lastDisplayDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'LAST DISPLAY DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.clickToViewNotification = function (rowEntity) {
            uiAlertsService.clearAlerts();

            // new custom notification pop up
            var uibModalInsance = $uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/DashboardEditor/settings.dashboardEditor.modal.messageNew.html',
                controller: 'messageNewController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'medium',
                resolve: {
                    action: function () {
                        return 'update';
                    },
                    detail: function () {
                        return angular.copy(rowEntity);
                    }
                }
            });

            uibModalInsance.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        }

        me.deleteMessage = function () {
            $confirm({ text: 'Deleting the selected messages(s) cannot be reversed. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + me.selectedMessages.length + ' messages(s).'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                me.selectedMessages.forEach(function (message) {
                    promises.push(me.editorService.deleteMessage(message.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) {
                            successfulCount++;
                        }
                    });

                    if (successfulCount === me.selectedMessages.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' message(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all message(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    me.refreshAfterDelDirFn();

                    me.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;

                });
            });
        }

        me.newMessage = function () {
            uiAlertsService.clearAlerts();

            // new custom notification pop up
            var uibModalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/DashboardEditor/settings.dashboardEditor.modal.messageNew.html',
                controller: 'messageNewController',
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

            uibModalInstance.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        };

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'NEW MESSAGE',
                action: me.newMessage,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: me.deleteMessage,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        $scope.$watch("ctrl.selectedMessages", function () {
            me.actionList.forEach(function (item) {
                if (item.displayName === 'DELETE SELECTED') {
                    item.disabled = me.selectedMessages.length === 0;
                }
            });
        });

        // Data load
        me.datasourcePromise = me.editorService.getMessageList();
    }
})();