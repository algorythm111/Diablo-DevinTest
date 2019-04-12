(function () {
    'use strict';

    angular.module('admin.comms').service('notificationService', ctrlFn);

    ctrlFn.$inject = ['notificationGatewayService', 'gatewaySvc', 'commsMainSvc', 'uiAlertsService', '$q'];

    function ctrlFn(notificationGatewayService, gatewaySvc, commsMainSvc, uiAlertsService, $q) {
        var me = this;

        me.isLoading = false;
        me.isLoadingPreferences = false;
        me.preferenceDTO = {};
        me.preferenceObj = {};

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
                    if (key !== 'id' && key !== 'activateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow' && preferenceObj.hasOwnProperty(key) && angular.isObject(preferenceObj[key]) && preferenceObj[key].show) {
                        me.preferenceObj.preferences.push(preferenceObj[key]);
                    }
                }
            });
            getPromise.finally(function() {
                me.isLoadingPreferences = false;
            });
        }

    }

})();