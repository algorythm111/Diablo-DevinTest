class NotificationGatewayService {

    public static readonly $inject = ["gatewaySvc"];

    constructor(private readonly gatewaySvc: GatewayService) {

    }

    public getEventsForNotifications() {
        var apiResource = this.gatewaySvc.createResource('/em/api/communication/notificationcenter/options');
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getAllNotifications() {
        var apiResource = this.gatewaySvc.createResource('/em/api/communication/notificationcenter/notifications');
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getAllNotificationsById(id) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notifications/:id', { id: id });
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public createNotification(notificationDTO) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification', void 0);
        var postPromise = apiResource.set(notificationDTO).$promise;
        return postPromise;
    }

    public updateNotification(notificationDTO, notificationId) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification/:notificationId', { notificationId: notificationId });
        var putPromise = apiResource.update(notificationDTO).$promise;
        return putPromise;
    }

    public deleteNotification(notificationListId) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notification/:notificationListId', { notificationListId: notificationListId });
        var deletePromise = apiResource.delete().$promise;
        return deletePromise;
    }

    public getPreferences() {
        var apiResource = this.gatewaySvc.createResource('/em/api/communication/notificationcenter/preference');
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public updatePreferences(preferenceDTO) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/preference', void 0);
        var putPromise = apiResource.update(preferenceDTO).$promise;
        return putPromise;
    }

    public addPreferences(preferenceDTO) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/preference', void 0);
        var postPromise = apiResource.set(preferenceDTO).$promise;
        return postPromise;
    }

    public getActivationNoticeOptions() {
        var apiResource = this.gatewaySvc.createResource('/em/api/communication/notificationcenter/activationnoticeoptions');
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getIsFeatureEnabled(featureCode) {
        var apiResource = this.gatewaySvc.createResourceWithParams(
            '/em/api/featureflags/isfeatureenabled', { featureCode: featureCode }, false);
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public getNotificationLog(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort): ng.IPromise<DataResponse<any[]>> {
        const params = { page: pageNum, pageSize: pageSize, filters: filters, sort: sort };
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notificationstatus', params);
        const promise = resource.query().$promise;
        return promise;
    }

    public retryNotifications(ids: number[]) {
        const resource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/retrynotifications', void 0);
        const promise = resource.update(ids).$promise;
        return promise;
    }

    public getActivationNoticeRecipients(typeTemplateId) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/activationnoticerecipients', { typeTemplateId: typeTemplateId }, false);
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public queueNotifications(typeTemplateId, equityHolderIds) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/notifications/queuenotifications', { typeTemplateId: typeTemplateId });
        return apiResource.set(angular.toJson(equityHolderIds)).$promise;
    }

    public getNotificationConfiguration() {
        var apiResource = this.gatewaySvc.createResource('/em/api/communication/notificationcenter/notificationconfiguration');
        var getPromise = apiResource.query().$promise;
        return getPromise;
    }

    public updatenotificationConfiguration(notificationConfigurationDto) {
        var apiResource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/notificationconfiguration', void 0);
        var putPromise = apiResource.update(notificationConfigurationDto).$promise;
        return putPromise;
    }

    public getHistoryPromise(pageSize, pageNum, filters, sort) {
        var resource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/history/list', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
        var promise = resource.query().$promise;
        return promise;
    }

    public getNotificationTemplates() {
        var resource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/templates', void 0);
        var promise = resource.query().$promise;
        return promise;
    }

    public updateNotificationTemplate = function (notificationTemplate) {
        var resource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/template');
        var promise = resource.update(notificationTemplate).$promise;
        return promise;
    }

    public getNotificationTemplateTags() {
        var resource = this.gatewaySvc.createResourceWithParams('/em/api/communication/notificationcenter/template/tags', void 0);
        var promise = resource.query().$promise;
        return promise;
    }
}
(function () {
    angular.module('admin.comms').service('notificationGatewayService', NotificationGatewayService);
})();
