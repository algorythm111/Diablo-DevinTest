class NotificationService {

    public isLoading = false;
    public isLoadingPreferences = false;
    public preferenceDTO = {};
    public preferenceObj = {} as any;

    public isLoadingNotificationConfiguration = false;
    public notificationConfigurationDto = {};
    public notificationConfiguration = { preferences: [] };

    public static readonly $inject = ["notificationGatewayService"];

    constructor(private readonly notificationGatewayService: NotificationGatewayService) {

    }

    public getEventsForNotifications() {
        var getPromise = this.notificationGatewayService.getEventsForNotifications();
        return getPromise;
    }

    public getAllNotifications() {
        var getPromise = this.notificationGatewayService.getAllNotifications();
        return getPromise;
    }

    public getAllNotificationsById(id) {
        var getPromise = this.notificationGatewayService.getAllNotificationsById(id);
        return getPromise;
    }

    public createNotification(notificationDTO) {
        var postPromise = this.notificationGatewayService.createNotification(notificationDTO);
        return postPromise;
    }

    public updateNotification(notificationDTO, notificationId) {
        var putPromise = this.notificationGatewayService.updateNotification(notificationDTO, notificationId);
        return putPromise;
    }

    public deleteNotification(notificationListId) {
        var deletePromise = this.notificationGatewayService.deleteNotification(notificationListId);
        return deletePromise;
    }

    public getPreferences() {
        var getPromise = this.notificationGatewayService.getPreferences();
        return getPromise;
    }

    public updatePreferences(preferenceDTO) {
        var putPromise = this.notificationGatewayService.updatePreferences(preferenceDTO);
        return putPromise;
    }

    public addPreferences(preferenceDTO) {
        var postPromise = this.notificationGatewayService.addPreferences(preferenceDTO);
        return postPromise;
    }

    public initPreferences() {
        this.isLoadingPreferences = true;
        var getPromise = this.notificationGatewayService.getPreferences();
        getPromise.then((result) => {

            this.preferenceDTO = result;
            var preferenceObj = JSON.parse(angular.toJson(result));
            this.preferenceObj.id = preferenceObj.id;
            this.preferenceObj.masterCheck = preferenceObj.activateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow;
            this.preferenceObj.preferences = [];
            for (var key in preferenceObj) {
                if (key !== "id" && key !== "activateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow" && preferenceObj.hasOwnProperty(key) && angular.isObject(preferenceObj[key]) && preferenceObj[key].show) {
                    this.preferenceObj.preferences.push(preferenceObj[key]);
                }
            }
        });
        getPromise.finally(() => {
            this.isLoadingPreferences = false;
        });
    }

    public getActivationNoticeOptions() {
        var getPromise = this.notificationGatewayService.getActivationNoticeOptions();
        return getPromise;
    }

    public getActivationNoticeRecipients(typeTemplateId) {
        var getPromise = this.notificationGatewayService.getActivationNoticeRecipients(typeTemplateId);
        return getPromise;
    }

    public getIsFeatureEnabled(featureCode) {
        var getPromise = this.notificationGatewayService.getIsFeatureEnabled(featureCode);
        return getPromise;
    }

    public getNotificationLog(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
        var getPromise = this.notificationGatewayService.getNotificationLog(pageSize, pageNum, filters, sort);
        return getPromise;
    }

    public retryNotifications(ids: number[]) {
        var promise = this.notificationGatewayService.retryNotifications(ids);
        return promise;
    }

    public queueNotifications(typeTemplateId, equityHolderIds) {
        var postPromise = this.notificationGatewayService.queueNotifications(typeTemplateId, equityHolderIds);
        return postPromise;
    }

    public initNotificationConfiguration() {
        this.isLoadingNotificationConfiguration = true;
        return this.notificationGatewayService.getNotificationConfiguration()
            .then((result) => {
                this.notificationConfigurationDto = result;
                this.notificationConfiguration.preferences = result.data.onboardingNotifications;
            }).finally(() => {
                this.isLoadingNotificationConfiguration = false;
            });
    }

    public updatenotificationConfiguration(notificationConfigurationDto) {
        var putPromise = this.notificationGatewayService.updatenotificationConfiguration(notificationConfigurationDto);
        return putPromise;
    }

    public getHistory(pageSize, pageNum, filters, sort) {
        var historyPromise = this.notificationGatewayService.getHistoryPromise(pageSize, pageNum, filters, sort);
        return historyPromise;
    }

    public getNotificationTemplates() {
        var promise = this.notificationGatewayService.getNotificationTemplates();
        return promise;
    }

    public updateNotificationTemplate(notificationTemplate) {
        var promise = this.notificationGatewayService.updateNotificationTemplate(notificationTemplate);
        return promise;
    }

    public getNotificationTemplateTags() {
        var promise = this.notificationGatewayService.getNotificationTemplateTags();
        return promise;
    }
}

(function () {
    angular.module("admin.comms").service("notificationService", NotificationService);
})();
