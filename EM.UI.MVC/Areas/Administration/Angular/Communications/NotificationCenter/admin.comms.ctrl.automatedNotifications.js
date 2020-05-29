(function () {
    "use strict";

    function automatedNotificationsController(notificationService, $uibModal, uiAlertsService) {
        this.notificationService = notificationService;
        var vm = this;

        /**
         * Updates the DTO copy of the specified notification preference (if necessary) making any changes
         * made by the user prior to sending back to the server.
         * @param {object} preference The notification preference model object to update the associated DTO with.
         */
        function updateNotificationPreferenceDto(preference) {
            var notificationPreferenceDto = notificationService.notificationConfigurationDto.data.onboardingNotifications.find(function(dto) {
                return dto.typeId === preference.typeId;
            });

            if (typeof notificationPreferenceDto !== "undefined" && notificationPreferenceDto !== null) {
                notificationPreferenceDto.value = preference.value;
            }
        }

        /**
         * Handles the "Save" button click event posting/putting any changes back to the server for persisting.
         */
        this.saveAutomatedNotificationConfiguration = function() {
            notificationService.isLoadingNotificationConfiguration = true;

            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert({
                message: "Saving notification setup...",
                type: "info"
            });

            notificationService.notificationConfiguration.preferences.forEach(function(preference) {
                updateNotificationPreferenceDto(preference);
            });

            return notificationService.updatenotificationConfiguration(notificationService.notificationConfigurationDto.data)
                .then(function() {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        message: "Saved.",
                        type: "success"
                    });
                }).catch(function(error) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(error);
                }).finally(function() {
                    vm.notificationService.isLoadingNotificationConfiguration = false;
                });
        };

        notificationService.initNotificationConfiguration();
    }

    automatedNotificationsController.$inject = ["notificationService", "$uibModal", "uiAlertsService"];

    angular.module("admin.comms").controller("automatedNotificationsController", automatedNotificationsController);
})();
