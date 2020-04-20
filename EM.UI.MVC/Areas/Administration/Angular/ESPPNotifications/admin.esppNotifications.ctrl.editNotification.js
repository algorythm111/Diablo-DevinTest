(function () {
    'use strict';

    angular.module("admin.esppNotifications").controller("editNotificationController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "esppNotificationSvc", "$uibModalInstance", "$q", "$window", "action", "selectedData", "modalAlertService", "gatewaySvc", "validationService"];
    function headerControlFunction($scope, esppNotificationSvc, $uibModalInstance, $q, $window, action, selectedData, modalAlertService, gatewaySvc, validationService) {
        var vm = this;
        vm.initialized = false;
        vm.action = action;
        vm.preferences = {};
        var roleKeyValues = {};
        var eventLookup = {};
        vm.purchaseNotificationId = 0;

        vm.lists = {
            notificationEvents: null,
            notificationRoles: []
        };
        vm.sendToType = {
            PARTICIPANT: {type: "participant", roleName: "Employee", roleId: 2 },
            ROLE: {type: "role", roleName: "", roleId: null },
            EMAIL: {type: "email", roleName: " ", roleId: 0}
        };
        vm.notification = {
            id: 0,
            roleId: null,
            roleName: "",
            notificationEmailAddress: "",
            notificationMessageId: 0,
            fromAddress: "",
            subject: "",
            message: "",
            workflowItem: {
                id: "",
                codeDescription: "",
                itemCodeTypeId: null
            },
            disableDaysBeforeEvent: true,
            daysBeforeEvent: 0,
            sendNotificationType: null,
            purchaseSelected: false,
            enableNotification: true
        };
        
        vm.initModal = function () {
            modalAlertService.clearAlerts();
            var promises = [];
            
            switch (action) {
                case "EDIT":
                    vm.modalPageName = "Edit Notification";
                    break;
                case "CLONE":
                    vm.modalPageName = "New Notification (Cloned)";
                    break;
                case "NEW":
                default:
                    vm.modalPageName = "New Notification";
            };

            // get the options to choose from
            var getOptionsPromise = esppNotificationSvc.getNotificationOptions();
            promises.push(getOptionsPromise);

            getOptionsPromise.then(function (data) {
                if (data) {
                    vm.lists.notificationEvents = data.workflowItems;
                    vm.lists.notificationEvents.forEach(function(event) {
                        eventLookup[event.id] = event;
                    });
                    
                    roleKeyValues = data.roles;
                    var roles = gatewaySvc.propToArray(data.roles);
                    roles.forEach(function(role) {
                        role.id = Number(role.id);
                        vm.lists.notificationRoles.push(role);
                    });
                    
                    // check to see if we passed in any data to use as starting place
                    if (selectedData) {

                        if (action === "CLONE") {
                            vm.notification.id = 0;
                            vm.notification.notificationMessageId = 0;
                        } else {
                            vm.notification.id = selectedData.id;
                            vm.notification.notificationMessageId = selectedData.notificationMessageId;
                        }

                        vm.notification.daysBeforeEvent = selectedData.daysBeforeEvent;
                        vm.notification.disableDaysBeforeEvent = selectedData.disableDaysBeforeEvent;
                        vm.notification.fromAddress = selectedData.fromAddress;
                        vm.notification.message = selectedData.message;
                        vm.notification.notificationEmailAddress = selectedData.notificationEmailAddress;
                        vm.notification.roleId = selectedData.roleId;
                        vm.notification.roleName = selectedData.roleName;
                        vm.notification.subject = selectedData.subject;
                        vm.notification.workflowItem = selectedData.workflowItem;

                        if (selectedData.enableNotification === "Y") {
                            vm.notification.enableNotification = true;
                        } else {
                            vm.notification.enableNotification = false;
                        }

                        if (vm.notification.roleId === 2) {
                            vm.notification.sendNotificationType = vm.sendToType.PARTICIPANT.type;
                        } else if (vm.notification.roleId === 0) {
                            vm.notification.sendNotificationType = vm.sendToType.EMAIL.type;
                        } else {
                            vm.notification.sendNotificationType = vm.sendToType.ROLE.type;
                        }
                    } 
                }
            });

            // get the preference (profile) data
            var getProfileDataPromise = esppNotificationSvc.getProfile();
            promises.push(getProfileDataPromise);
            getProfileDataPromise.then(function (results) {
                if (results) {
                    vm.preferences = results.data;
                    if (action === "NEW") {
                        vm.notification.fromAddress = vm.preferences.defaultFromAddress;
                    }
                }

            });

            // after all promises returned...
            $q.all(promises)
                .then(function () {
                    // if no pre-data, see if we can select a single notification type by default if only 1 type is enabled in preferences
                    if (!selectedData) {
                        if (!vm.preferences.enableSendToRole && !vm.preferences.enableSendToEmail) {
                            vm.notification.sendNotificationType = vm.sendToType.PARTICIPANT.type;
                        } else if (!vm.preferences.enableSendToParticipant && !vm.preferences.enableSendToEmail) {
                            vm.notification.sendNotificationType = vm.sendToType.ROLE.type;
                        } else if (!vm.preferences.enableSendToParticipant && !vm.preferences.enableSendToRole) {
                            vm.notification.sendNotificationType = vm.sendToType.EMAIL.type;
                        }
                    }

                    // watch for change notification type, blank out these values on change
                    $scope.$watch(function () {
                        return vm.notification.sendNotificationType;
                    }, function (newVal, oldVal) {
                        if (newVal !== oldVal) {
                            vm.notification.roleId = null;
                            vm.notification.roleName = "";
                            vm.notification.notificationEmailAddress = "";
                        }

                        // ESPP Purchase Notification should only go to Participants of the transaction
                        //    so check if the notification type is Purchase, & if so, 
                        //    disable the other 2 Send To radio buttons
                        if (action === 'EDIT') {
                            vm.lists.notificationEvents.forEach(function (event) {
                                if (event.codeDescription === 'ESPP participant purchase successful') {
                                    vm.purchaseNotificationId = event.id;
                                }
                            });

                            if (vm.notification.workflowItem.id === vm.purchaseNotificationId) {
                                    vm.notification.purchaseSelected = true;
                                    vm.notification.sendNotificationType = vm.sendToType.PARTICIPANT.type;
                                }
                            else {
                                    vm.notification.purchaseSelected = false;
                                }
                        }

                    });

                    vm.initialized = true;

                });


        }

        // initialize the modal
        vm.initModal();

        vm.save = function () {
            modalAlertService.clearAlerts();
            var alert = { type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };

            // validate the form
            var activeForm = $scope.esppNotificationForm;
            if (activeForm.$invalid) {
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.esppNotificationForm);
                return;
            }

            if (vm.notification.sendNotificationType !== vm.sendToType.PARTICIPANT.type
                && vm.notification.sendNotificationType !== vm.sendToType.EMAIL.type
                && vm.notification.sendNotificationType !== vm.sendToType.ROLE.type) {
                alert.message = "Please select one of the options to send notifications to.";
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.esppNotificationForm);
                return;
            }

            if (vm.notification.message && vm.notification.message.length > 2000) {
                alert.message = "Message cannot exceed 2000 characters.";
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.esppNotificationForm);
                return;
            }

            if (vm.notification.sendNotificationType === vm.sendToType.ROLE.type && !vm.notification.roleId) {
                alert.message = "Role is required.";
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.esppNotificationForm);
                return;
            } 

            if (vm.notification.sendNotificationType === vm.sendToType.EMAIL.type && vm.notification.notificationEmailAddress && vm.notification.notificationEmailAddress.length > 250) {
                alert.message = "Email address(es) cannot exceed 250 characters.";
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.esppNotificationForm);
                return;
            }

            // fill in descriptions on a couple items we already have IDs for
            vm.notification.workflowItem.codeDescription = eventLookup[vm.notification.workflowItem.id].codeDescription;
            vm.notification.workflowItem.itemCodeTypeId = eventLookup[vm.notification.workflowItem.id].itemCodeTypeId;

            if (vm.notification.sendNotificationType === vm.sendToType.PARTICIPANT.type) {
                vm.notification.roleId = vm.sendToType.PARTICIPANT.roleId;
                vm.notification.roleName = vm.sendToType.PARTICIPANT.roleName;
                vm.notification.notificationEmailAddress = "";
            } else if (vm.notification.sendNotificationType === vm.sendToType.ROLE.type) {
                vm.notification.roleName = roleKeyValues[vm.notification.roleId];
                vm.notification.notificationEmailAddress = "";
            } else {
                vm.notification.roleId = vm.sendToType.EMAIL.roleId;
                vm.notification.roleName = vm.sendToType.EMAIL.roleName;

                // strip off an ending semi-colon if there is one - it causes issues later on when sending notifications
                if (vm.notification.notificationEmailAddress &&
                    vm.notification.notificationEmailAddress.endsWith(";")) {
                    vm.notification.notificationEmailAddress = vm.notification.notificationEmailAddress.slice(0, -1);
                }
            }

            if (vm.notification.enableNotification) {
                vm.notification.enableNotification = 'Y';
            } else {
                vm.notification.enableNotification = 'N';
            }

            modalAlertService.clearAlerts();
            alert.type = "info";
            alert.message = "Saving...";
            modalAlertService.addNewAlert(alert);

            //save or update
            var updatePromise = null;
            vm.initialized = false;
            if (vm.action === 'NEW' || vm.action === 'CLONE') {
                vm.notification.id = 0;
                vm.notificationMessageId = 0;
            }

            updatePromise = esppNotificationSvc.updateNotification(vm.notification);
            
            updatePromise.then(function (result) {
                modalAlertService.clearAlerts();
                alert.type = 'success';
                alert.message = 'The notification has been saved successfully.';
                $uibModalInstance.close(alert);
            });
            updatePromise.catch(function (err) {
                modalAlertService.clearAlerts();
                alert.type = "danger";
                alert.message = err.data.message;
                modalAlertService.addNewAlert(alert);
            });
            updatePromise.finally(function () {
                vm.initialized = true;
            });
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        // ESPP Purchase Notification should only go to Participants of the transaction
        //    so check if the notification type is Purchase, & if so, 
        //    disable the other 2 Send To radio buttons
        vm.checkNotificationType = function () {
            if (eventLookup[vm.notification.workflowItem.id].codeDescription === 'ESPP participant purchase successful') {
                vm.notification.purchaseSelected = true;
                vm.notification.sendNotificationType = vm.sendToType.PARTICIPANT.type;
            }
            else {
                vm.notification.purchaseSelected = false;
            }
        }
    }
})();