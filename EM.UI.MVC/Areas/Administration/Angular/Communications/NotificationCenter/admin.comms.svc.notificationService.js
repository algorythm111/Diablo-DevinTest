(function () {
    "use strict";

    angular.module("admin.comms").service("notificationService", ctrlFn);

    ctrlFn.$inject = ["notificationGatewayService"];

    function ctrlFn(notificationGatewayService) {
        var me = this;

        me.isLoading = false;
        me.isLoadingPreferences = false;
        me.preferenceDTO = {};
        me.preferenceObj = {};

        me.isLoadingNotificationConfiguration = false;
        me.notificationConfigurationDto = {};
        me.notificationConfiguration = { preferences: [] };

        me.getEventsForNotifications = function () {
            var getPromise = notificationGatewayService.getEventsForNotifications();
            return getPromise;
        }

        me.getAllNotifications = function () {
            var getPromise = notificationGatewayService.getAllNotifications();
            return getPromise;
        }

        me.getAllNotificationsById = function (id) {
            var getPromise = notificationGatewayService.getAllNotificationsById(id);
            return getPromise;
        }

        me.createNotification = function (notificationDTO) {
            var postPromise = notificationGatewayService.createNotification(notificationDTO);
            return postPromise;
        }

        me.updateNotification = function (notificationDTO, notificationId) {
            var putPromise = notificationGatewayService.updateNotification(notificationDTO, notificationId);
            return putPromise;
        }

        me.deleteNotification = function (notificationListId) {
            var deletePromise = notificationGatewayService.deleteNotification(notificationListId);
            return deletePromise;
        }

        me.getPreferences = function() {
            var getPromise = notificationGatewayService.getPreferences();
            return getPromise;
        }

        me.updatePreferences = function (preferenceDTO) {
            var putPromise = notificationGatewayService.updatePreferences(preferenceDTO);
            return putPromise;
        }

        me.addPreferences = function (preferenceDTO) {
            var postPromise = notificationGatewayService.addPreferences(preferenceDTO);
            return postPromise;
        }

        me.initPreferences = function () {
            me.isLoadingPreferences = true;
            var getPromise = notificationGatewayService.getPreferences();
            getPromise.then(function (result) {

                me.preferenceDTO = result;
                var preferenceObj = JSON.parse(angular.toJson(result));
                me.preferenceObj.id = preferenceObj.id;
                me.preferenceObj.masterCheck = preferenceObj.activateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow;
                me.preferenceObj.preferences = [];
                for (var key in preferenceObj) {
                    if (key !== "id" && key !== "activateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow" && preferenceObj.hasOwnProperty(key) && angular.isObject(preferenceObj[key]) && preferenceObj[key].show) {
                        me.preferenceObj.preferences.push(preferenceObj[key]);
                    }
                }
            });
            getPromise.finally(function() {
                me.isLoadingPreferences = false;
            });
        }

        me.getActivationNoticeOptions = function () {
            var getPromise = notificationGatewayService.getActivationNoticeOptions();
            return getPromise;
        }

        me.getActivationNoticeRecipients = function (typeTemplateId) {
            var getPromise = notificationGatewayService.getActivationNoticeRecipients(typeTemplateId);
            return getPromise;
        }

        me.getIsFeatureEnabled = function(featureCode) {
            var getPromise = notificationGatewayService.getIsFeatureEnabled(featureCode);
            return getPromise;
        }

        me.getNotificationLog = function () {
            var getPromise = notificationGatewayService.getNotificationLog();
            return getPromise;
        }

        me.retryNotifications = function (ids) {
            var promise = notificationGatewayService.retryNotifications(ids);
            return promise;
        }

        me.queueNotifications = function (typeTemplateId, equityHolderIds) {
            var postPromise = notificationGatewayService.queueNotifications(typeTemplateId, equityHolderIds);
            return postPromise;
        }

        me.initNotificationConfiguration = function () {
            me.isLoadingNotificationConfiguration = true;
            return notificationGatewayService.getNotificationConfiguration()
                .then(function(result) {
                    me.notificationConfigurationDto = result;
                    me.notificationConfiguration.preferences = result.data.onboardingNotifications;
                }).finally(function() {
                    me.isLoadingNotificationConfiguration = false;
                });
        }

        me.updatenotificationConfiguration = function (notificationConfigurationDto) {
            var putPromise = notificationGatewayService.updatenotificationConfiguration(notificationConfigurationDto);
            return putPromise;
        }

        me.getHistory = function (pageSize, pageNum, filters, sort) {
            var historyPromise = notificationGatewayService.getHistoryPromise(pageSize, pageNum, filters, sort);
            return historyPromise;
        }

        me.getNotificationTemplates = function () {
            var promise = notificationGatewayService.getNotificationTemplates();
            return promise;
        }

        me.updateNotificationTemplate = function (notificationTemplate) {
            var promise = notificationGatewayService.updateNotificationTemplate(notificationTemplate);
            return promise;
        }

        me.getNotificationTemplateTags = function () {
            var promise = notificationGatewayService.getNotificationTemplateTags();
            return promise;
        }
    }

})();
