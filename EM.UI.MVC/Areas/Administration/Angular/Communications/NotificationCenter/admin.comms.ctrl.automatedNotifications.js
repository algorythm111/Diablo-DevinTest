(function () {
    'use strict';

    angular.module('admin.comms').controller('automatedNotificationsController', dirFn);

    dirFn.$inject = ["notificationService", "$uibModal", "uiAlertsService", "commsMainSvc", "$scope", "$q", "$confirm", "$state"];

    function dirFn(notificationService, $uibModal, uiAlertsService, commsMainSvc, $scope, $q, $confirm, $state) {

        var vm = this;

        vm.notificationService = notificationService;
        notificationService.initNotificationConfiguration();

        vm.saveAutomatedNotificationConfiguration = function () {

            var alert = {
                type: 'info',
                message: 'Saving notification setup...'
            }
            var promise = null;

            notificationService.isLoadingNotificationConfiguration = true;
            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert(alert);

            vm.notificationService.notificationConfigurationObj.preferences.forEach(function (preference) {

                for (var key in vm.notificationService.notificationConfigurationDTO.data) {
                    if (vm.notificationService.notificationConfigurationDTO.data[key].label === preference.label) {
                        vm.notificationService.notificationConfigurationDTO.data[key].value = preference.value;
                    }
                }
            });

            promise = notificationService.updatenotificationConfiguration(vm.notificationService.notificationConfigurationDTO.data);

            promise.then(function (result) {
                alert.type = 'success';
                alert.message = 'Saved.';
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
            });
            promise.catch(function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                notificationService.isLoadingNotificationConfiguration = false;

            });
        }
    }

})();