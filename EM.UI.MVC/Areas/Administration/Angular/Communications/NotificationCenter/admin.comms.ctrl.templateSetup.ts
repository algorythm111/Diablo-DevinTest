namespace admin.comms {
    class NotificationTemplateSetupController implements ng.IController {

        public notificationTemplates = [];
        public tags: _.Dictionary<MergeTagInfo[]>;

        public template;

        public static readonly $inject = ["notificationService"];

        constructor(private notificationService) {
            this.notificationService.getNotificationTemplates().then((results) => {
                this.notificationTemplates = results.data;
            });

            this.notificationService.getNotificationTemplateTags(0).then((results: DataResponse<MergeTagInfo[]>) => {
                this.tags = _.groupBy(results.data, x => x.tagClass);
            });
        }

        public saveTemplate() {
            // TODO
        }

        public selectTemplate(template) {
            this.template = this.notificationTemplates.find(x => x.id === template.id);
        }
    }

    angular.module("admin.comms").controller("notificationTemplateSetupController", NotificationTemplateSetupController);
}