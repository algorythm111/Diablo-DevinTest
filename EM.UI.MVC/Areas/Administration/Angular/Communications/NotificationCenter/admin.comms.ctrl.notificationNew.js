(function () {
    'use strict';

    angular.module('admin.comms').controller('notificationNewController', dirFn);

    dirFn.$inject = ["notificationService", "gatewaySvc", "$uibModalInstance", "action", "detail", "$scope", "validationService", "$localStorage"];

    function dirFn(notificationService, gatewaySvc, $uibModalInstance, action, detail, $scope, validationService, $localStorage) {
        var vm = this;
        var roleKeyValues = {};
        var eventCodeTypeLookup = {};

        vm.notificationEvents = [];
        vm.notificationRoles = [];
        vm.notificationDTO = {};
        vm.action = action;
        vm.isLoading = false;
        vm.isValidSendNotification = true;
        vm.alerts = [];
        vm.showDaysInput = false;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.shouldShowDaysInput = function () {

            vm.showDaysInput = eventCodeTypeLookup[vm.notificationDTO.workflowItem.id] === 2;
        }

        vm.modalHeader = null;
        vm.notificationDTO = {
            id: null,
            roleId: null,
            roleName: "",
            notificationEmailAddress: "",
            notificationMessageId: null,
            fromAddress: "",
            subject: "",
            message: "",
            workflowItem: {
                id: "",
                codeDescription: "",
                itemCodeTypeId: "",
                systemMessageHandler: ""
            },
            disableDaysBeforeEvent: true,
            daysBeforeEvent: "",
            enableNotification: true
        }

        initNotificationEvents();

        vm.saveOrUpdate = function() {
            
            vm.alerts = [];

            //validation work
            var activeForm = $scope.notificationDetailForm;
            var alert = {};
            vm.notificationDTO.roleSelection = vm.notificationDTO.roleSelection + "";
            if (activeForm.$invalid) {
                alert.type = "danger";
                vm.isValidSendNotification = vm.notificationDTO.roleSelection === '0' || vm.notificationDTO.roleSelection === '2' || vm.notificationDTO.roleSelection === 'roleSelected';
                alert.message = "There are a missing fields or fields that should be entered in a correct format before saving.";
                if (vm.notificationDTO.roleSelection === 'roleSelected' && !vm.notificationDTO.roleId) {
                    vm.isValidSendNotification = false;
                }
                vm.alerts.push(alert);
                validationService.setFormDirty($scope.notificationDetailForm);
            }
            else if (vm.notificationDTO.message && vm.notificationDTO.message.length > 2000) {
                alert.type = "danger";
                alert.message = "Message cannot exceed 2000 characters.";
                vm.alerts.push(alert);
            }
            else if (vm.notificationDTO.roleSelection !== '0' &&
                vm.notificationDTO.roleSelection !== '2' &&
                vm.notificationDTO.roleSelection !== 'roleSelected') {
                alert.type = "danger";
                vm.isValidSendNotification = false;
                alert.message = "Please select one of the options to send notification to.";
                vm.alerts.push(alert);
            } else if (vm.notificationDTO.roleSelection === '0' && (!vm.notificationDTO.notificationEmailAddress || vm.notificationDTO.notificationEmailAddress && 
                vm.notificationDTO.notificationEmailAddress.length > 250)) {
                alert.type = "danger";
                vm.isValidSendNotification = false;
                alert.message = "Email address(es) is required and cannot exceed 250 characters.";
                vm.alerts.push(alert);
            } else if (vm.notificationDTO.roleSelection === 'roleSelected' && (vm.notificationDTO.roleId == null || vm.notificationDTO.roleId === 0 || vm.notificationDTO.roleId === 2)) {
                alert.type = "danger";
                vm.isValidSendNotification = false;
                alert.message = "Please select a role.";
                vm.alerts.push(alert);
            }
            else {
                //convert roleId and roleName
                if (vm.notificationDTO.roleSelection === 'roleSelected') {
                    vm.notificationDTO.roleName = roleKeyValues[vm.notificationDTO.roleId]; //roleId here must be a number
                    vm.notificationDTO.notificationEmailAddress = "";
                } else {
                    vm.notificationDTO.roleId = Number(vm.notificationDTO.roleSelection); //roleId here must be a string due to ratio button
                }

                alert.type = "info";
                alert.message = "Saving...";
                vm.alerts.push(alert);

                //save or update
                var promise = null;
                vm.isLoading = true;
                if (vm.action === 'new' || vm.action === 'clone') {
                    vm.notificationDTO.id = 0;
                    promise = notificationService.createNotification(vm.notificationDTO);
                }
                else { //update
                    promise = notificationService.updateNotification(vm.notificationDTO, vm.notificationDTO.id);
                }
                promise.then(function (result) {

                    alert.type = 'success';
                    alert.message = 'The notification has been saved successfully.';
                    $uibModalInstance.close(alert);
                });
                promise.catch(function (err) {
                    vm.alerts = [];
                    alert.type = "danger";
                    var errors = err.data.errors;
                    errors.forEach(function (err) {
                        alert.message = err;
                        vm.alerts.push(alert);
                    });

                });
                promise.finally(function () {
                    vm.isLoading = false;
                });
            }
        }

        vm.cancel = function() {
            $uibModalInstance.dismiss();
        }

        function initNotificationEvents() {

            vm.modalHeader = "New Custom Notification";
            if (vm.action === 'clone') {
                vm.modalHeader = "New Custom Notification (Cloned)";
                vm.notificationDTO = detail;
            } else if (vm.action === 'update') {
                vm.modalHeader = "View/Update Notfication";
                vm.notificationDTO = detail;
            }

            vm.isLoading = true;
            vm.alerts = [];
            var alert = {};

            var getPromise = notificationService.getEventsForNotifications();
            getPromise.then(function (result) {
                vm.notificationEvents = result.workflowItems;
                vm.notificationEvents.forEach(function (event) {
                    eventCodeTypeLookup[event.id] = event.itemCodeTypeId;
                });

                // move the 180 days to follow 90 days
                var day180Index = _.findIndex(vm.notificationEvents,
                    function(notificationEvent) {
                        return notificationEvent.codeDescription === "Option expiration in 180 Days";
                    });

                // here to make sure day 180 and day 90 index exist
                if (day180Index !== -1) {
                    var day180Event = vm.notificationEvents.splice(day180Index, 1)[0];
                    var day90Index = _.findIndex(vm.notificationEvents,
                        function (notificationEvent) {
                            return notificationEvent.codeDescription === "Option expiration in 90 Days";
                        });
                    vm.notificationEvents.splice(day90Index + 1, 0, day180Event);
                }

                roleKeyValues = result.roles;
                var roles = gatewaySvc.propToArray(result.roles);
                roles.forEach(function (role) {
                    role.id = Number(role.id);
                    vm.notificationRoles.push(role);
                });

                vm.notificationDTO.roleSelection = vm.notificationDTO.roleId;
                if (vm.notificationDTO.roleSelection && vm.notificationDTO.roleSelection !== 0 && vm.notificationDTO.roleSelection !== 2) {
                    vm.notificationDTO.roleSelection = 'roleSelected';
                }
            });
            getPromise.catch(function (err) {
                vm.alerts = [];
                alert.type = "danger";
                alert.message = err;

                vm.alerts.push(alert);
            });
            getPromise.finally(function () {
                vm.isLoading = false;
            });
        }

        $scope.$watch(function() {
                return vm.notificationDTO.roleSelection;
            },
            function (newValue) {
                if (angular.isDefined(newValue) && newValue !== null) {
                    vm.isValidSendNotification = angular.isNumber(newValue) || newValue === '0' || newValue === '2' || newValue === 'roleSelected';
                }
            });

        $scope.$watch(function() {
                return vm.notificationDTO.roleId;
            },
            function(newValue, oldValue) {
                if (newValue !== oldValue) {
                    vm.isValidSendNotification = angular.isNumber(newValue);
                }
            });

        $scope.$watch(function() {
                return vm.notificationDTO.notificationEmailAddress;
            },
            function (newValue, oldValue) {
                if (newValue !== oldValue) {

                    if (vm.notificationDTO.roleSelection !== '0') {
                        return;
                    }

                    vm.isValidSendNotification = 
                        vm.notificationDTO.notificationEmailAddress &&
                        vm.notificationDTO.notificationEmailAddress.length > 0 && vm.notificationDTO.notificationEmailAddress.length <= 250;
                }
            });

    }


})();