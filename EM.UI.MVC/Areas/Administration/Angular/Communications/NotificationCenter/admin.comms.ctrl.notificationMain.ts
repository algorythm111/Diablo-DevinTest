namespace admin.comms {

    class NotificationMainController {

        public static $inject = ["$localStorage"];

        constructor(private $localStorage: LocalStorageService) {

        }

        public get isActivationNotificationEnabled() {
            return this.$localStorage.userProfileLocal.accessibleMenus
                .indexOf('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.ACTIVATIONNOTIFICATIONS') > -1;
        }

        public get isNotificationStatusEnabled() {
            return this.$localStorage.userProfileLocal.accessibleMenus
                .indexOf('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.NOTIFICATIONSTATUS') > -1;
        }

        public get isNotificationTemplateEnabled() {
            return this.$localStorage.userProfileLocal.accessibleMenus
                .indexOf('ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.AUTOMATEDNOTIFICATIONS') > -1;
        }

    }

    (function () {
        angular.module('admin.comms').controller('notificationMainController', NotificationMainController);
    })();

}