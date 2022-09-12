(function () {
    'use strict';

    angular.module('admin.comms').service('notificationGatewayService', ogcSvcFn);

    ogcSvcFn.$inject = ["gatewaySvc"];
    function ogcSvcFn(gatewaySvc) {
        var me = this;

        me.getEventsForNotifications = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/options');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getAllNotifications = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/notifications');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getAllNotificationsById = function (id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notifications/:id', { id: id });
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.createNotification = function (notificationDTO) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification');
            var postPromise = apiResource.set(notificationDTO).$promise;
            return postPromise;
        }

        me.updateNotification = function (notificationDTO, notificationId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification/:notificationId', { notificationId: notificationId });
            var putPromise = apiResource.update(notificationDTO).$promise;
            return putPromise;
        }

        me.deleteNotification = function (notificationListId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification/:notificationListId', { notificationListId: notificationListId });
            var deletePromise = apiResource.delete().$promise;
            return deletePromise;
        }

        me.getPreferences = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/preference');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.updatePreferences = function (preferenceDTO) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/preference');
            var putPromise = apiResource.update(preferenceDTO).$promise;
            return putPromise;
        }

        me.addPreferences = function (preferenceDTO) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/preference');
            var postPromise = apiResource.set(preferenceDTO).$promise;
            return postPromise;
        }

        me.getActivationNoticeOptions = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/activationnoticeoptions');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getIsFeatureEnabled = function (featureCode) {
            var apiResource = gatewaySvc.createResourceWithParams(
                '/em/api/featureflags/isfeatureenabled', { featureCode: featureCode }, false);
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.getNotificationLog = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/notificationstatus');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.retryNotifications = function (ids) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/retrynotifications');
            var promise = apiResource.update(ids).$promise;
            return promise;
        }

        me.getActivationNoticeRecipients = function (typeTemplateId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/activationnoticerecipients', { typeTemplateId: typeTemplateId }, false);
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.queueNotifications = function (typeTemplateId, equityHolderIds) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/notifications/queuenotifications', { typeTemplateId: typeTemplateId });
            return apiResource.set(angular.toJson(equityHolderIds)).$promise;
        }

        me.getNotificationConfiguration = function () {
            var apiResource = gatewaySvc.createResource('/em/api/communication/notificationcenter/notificationconfiguration');
            var getPromise = apiResource.query().$promise;
            return getPromise;
        }

        me.updatenotificationConfiguration = function (notificationConfigurationDto) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notificationconfiguration');
            var putPromise = apiResource.update(notificationConfigurationDto).$promise;
            return putPromise;
        }

        me.getHistoryPromise = function (pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/history/list', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var promise = resource.query().$promise;
            return promise;
        }

        me.getNotificationTemplates = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/templates');
            var promise = resource.query().$promise;
            return promise;
        }

        me.updateNotificationTemplate = function (notificationTemplate) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/template');
            var promise = resource.update(notificationTemplate).$promise;
            return promise;
        }

        me.getNotificationTemplateTags = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/template/tags');
            var promise = resource.query().$promise;
            return promise;
        }
    }

})();
