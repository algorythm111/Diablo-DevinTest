namespace admin.comms {
    class NotificationTemplateSetupController implements ng.IController {
        public initialized: boolean;
        public notificationTemplates = [] as NotificationTemplate[];
        public templates: _.Dictionary<NotificationTemplate[]>;
        public tags: _.Dictionary<MergeTagInfo[]>;
        public template: NotificationTemplate;

        public static readonly $inject = ["notificationService"];

        constructor(private notificationService) {
            this.initialized = false;
            this.notificationService.getNotificationTemplates().then((results) => {
                this.notificationTemplates = results.data;

                this.templates = _.groupBy(results.data, x => x.groups.join(", "));
            }).finally(() => {
                this.initialized = true;
            });

            this.notificationService.getNotificationTemplateTags(0).then((results: DataResponse<MergeTagInfo[]>) => {
                this.tags = _.groupBy(results.data, x => x.tagGroupDescription);
            });
        }

        public saveTemplate() {
            // TODO
        }

        public selectTemplate(template) {
            this.template = this.notificationTemplates.find(x => x.id === template.id);
        }

        public get isEnabledCheckboxVisible() {
            return this.template?.groups?.indexOf(NotificationGroup.DocumentManagementFeature) < 0;
        }
    }

    angular.module("admin.comms").controller("notificationTemplateSetupController", NotificationTemplateSetupController);
}