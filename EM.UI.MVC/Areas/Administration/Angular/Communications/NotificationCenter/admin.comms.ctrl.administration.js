(function () {
    'use strict';

    angular.module("admin.comms").controller("notificationAdministrationController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "notificationService", "$uibModal", "$location", "profileState", "uiAlertsService", "$state", "deleteService"];
    function headerControlFunction($scope, notificationService, $uibModal, $location, profileState, uiAlertsService, $state, deleteService) {
        
        var vm = this;
        currentContext.set("ADMINISTRATION_COMMUNICATION_NOTIFICATIONCENTER_ADMINISTRATION");

        // list page directives
        vm.pageName = "Administration";
        vm.datasource = { data: [] };
        vm.selectedItems = [];
        vm.spinner = {
            active: false
        };
        
        vm.columnDefs = [
            { field: 'workflowItem.codeDescription', displayName: 'NOTIFICATION EVENT', type: 'text', filterCellFiltered: true, visible: true, width: '25%' },
            { field: 'enableNotification', displayName: 'ENABLE NOTIFICATION', type: 'text', filterCellFiltered: true, visible: true, width: '10%' },
            { field: 'fromAddress', displayName: 'FROM', type: 'text', filterCellFiltered: true, visible: true, width: '15%' },
            { field: 'subject', displayName: 'SUBJECT', type: 'text', filterCellFiltered: true, visible: true, width: '20%' },
            { field: 'message', displayName: 'MESSAGE', type: 'text', filterCellFiltered: true, visible: true}
        ];

        // Data load
        vm.dataSourcePromise = notificationService.getAllNotifications();

        // transforms the list page data after it has been received by the list page directive
        vm.dataTransformer = function (origData) {
            return origData;
        }

        vm.reloadData = function () {
            $state.reload();
        }

        var protocol = $location.protocol();
        var host = $location.host();
        var editNotificationTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.modal.editNotification.html";
        
        // grid on-click 
        vm.onClickGrid = function (row) {
            uiAlertsService.clearAlerts();
            var editModal = $uibModal.open({
                templateUrl: editNotificationTemplate,
                controller: 'editNotificationController',
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    action: function () {
                        return 'EDIT';
                    },
                    selectedData: function () {
                        return angular.copy(row);
                    }
                }
            });

            editModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        }

        vm.new = function () {
            uiAlertsService.clearAlerts();
            var newModal = $uibModal.open({
                templateUrl: editNotificationTemplate,
                controller: 'editNotificationController',
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    action: function () {
                        return 'NEW';
                    },
                    selectedData: null
                }
            });

            newModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        }

        vm.clone = function() {
            uiAlertsService.clearAlerts();

            // verify exactly 1 row selected
            if (vm.selectedItems.length === 0) {
                uiAlertsService.createErrorAlert("No Notifications Selected.");
                return;
            } else if (vm.selectedItems.length > 1) {
                uiAlertsService.createErrorAlert("Select one Notification to Clone.");
                return;
            }

            var cloneModal = $uibModal.open({
                templateUrl: editNotificationTemplate,
                controller: 'editNotificationController',
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    action: function () {
                        return 'CLONE';
                    },
                    selectedData: function () {
                        return angular.copy(vm.selectedItems[0]);
                    }
                }
            });

            cloneModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                $state.reload();
            });
        }

        vm.delete = function () {
            uiAlertsService.clearAlerts();
            
            // verify at least 1 row selected
            if (vm.selectedItems.length === 0) {
                uiAlertsService.createErrorAlert("No Notifications Selected.");
                return;
            }

            deleteService.confirmAndDelete(
                "Deleting notifications is permanent. Are you sure?",
                "sm",
                vm.selectedItems,
                "Notifications",
                vm,
                vm.spinner.active,
                uiAlertsService,
                vm.deleteNotification
            );
        };

        vm.deleteNotification = function (selectedItemsId) {
            return notificationService.deleteNotification(selectedItemsId);
        };

        // set disable/enable for clone & delete functions
        $scope.$watch(function () {
                return vm.selectedItems;
            },
            function () {
                if (vm.selectedItems.length === 0) {
                    vm.actionList[1].disabled = true;
                    vm.actionList[2].disabled = true;
                } else {
                    vm.actionList[1].disabled = false;
                    vm.actionList[2].disabled = false;
                }
            }
        );

        vm.actionList = [
            {
                displayName: 'New Notification',
                action: vm.new,
                safeForReadOnly: false
            },
            {
                displayName: "Clone Selected",
                action: vm.clone,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Delete Selected",
                action: vm.delete,
                disabled: true,
                safeForReadOnly: false
            }
        ];

    }

})();