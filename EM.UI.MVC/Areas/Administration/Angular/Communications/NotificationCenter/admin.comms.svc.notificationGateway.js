(function () {
    'use strict';

    angular.module('admin.comms').service('notificationGatewayService', ogcSvcFn);

    ogcSvcFn.$inject = ["$resource", "gatewaySvc"];
    function ogcSvcFn($resource, gatewaySvc) {
        var me = this;

        me.getEventsForNotifications = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/options');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getAllNotifications = function() {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/notifications');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getAllNotificationsById = function (id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notifications/:id', {id: id});
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.createNotification = function(notificationDTO) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification');
            var postPromise = apiResource.set(notificationDTO).$promise;
            return postPromise;
        }

        me.updateNotification = function(notificationDTO, notificationId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification/:notificationId', { notificationId: notificationId});
            var putPromise = apiResource.update(notificationDTO).$promise;
            return putPromise;
        }

        me.deleteNotification = function (notificationListId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification/:notificationListId', { notificationListId: notificationListId });
            var deletePromise = apiResource.delete().$promise;
            return deletePromise;
        }

        me.getPreferences = function() {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/preference');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.updatePreferences = function(preferenceDTO) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/preference');
            var putPromise = apiResource.update(preferenceDTO).$promise;
            return putPromise;
        }

        me.addPreferences = function(preferenceDTO) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/preference');
            var postPromise = apiResource.set(preferenceDTO).$promise;
            return postPromise;
        }
    }

})();