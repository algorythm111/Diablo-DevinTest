(function () {
    'use strict';

    angular.module('admin.comms').controller('notificationDashboardController', dirFn);

    dirFn.$inject = ["notificationService", "commsMainSvc", "uiAlertsService", "$localStorage"];

    function dirFn(notificationService, commsMainSvc, uiAlertsService, $localStorage) {

        commsMainSvc.isInitialized.initialized = true;
        var vm = this;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.notificationService = notificationService;
        notificationService.initPreferences();

        vm.saveDashboardSetting = function () {

            var alert = {
                type: 'info',
                message: 'Saving dashboard settings...'
            }
            var promise = null;

            notificationService.isLoadingPreferences = true;
            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert(alert);

            vm.notificationService.preferenceDTO
                .activateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow
                .value = vm.notificationService.preferenceObj.masterCheck.value;

            vm.notificationService.preferenceObj.preferences.forEach(function (preference) {

                for (var key in vm.notificationService.preferenceDTO) {
                    if (vm.notificationService.preferenceDTO[key].label === preference.label) {
                        vm.notificationService.preferenceDTO[key].value = preference.value;
                    }
                }
            });

            if (vm.notificationService.preferenceObj.id === 0) {
                promise = notificationService.addPreferences(vm.notificationService.preferenceDTO);
            } else {
                promise = notificationService.updatePreferences(vm.notificationService.preferenceDTO);
            }
            promise.then(function (result) {
                alert.type = 'success';
                alert.message = 'Saved.';
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
            });
            promise.catch(function(err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function() {
                notificationService.isLoadingPreferences = false;

            });
        }
    }


})();