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
            this.notificationService.getNotificationTemplates()
                .then((results) => {
                    this.notificationTemplates = results.data;

                    this.templates = _.groupBy(results.data, x => x.groups.join(", "));
                }).finally(() => {
                    this.initialized = true;
                });

            this.notificationService.getNotificationTemplateTags(0)
                .then((results: DataResponse<MergeTagInfo[]>) => {
                    this.tags = _.groupBy(results.data, x => x.group);
                });
        }

        public saveTemplate() {
            // TODO
        }

        public selectTemplate(template: NotificationTemplate) {
            this.template = this.notificationTemplates.find(x => x.id === template.id);
        }

        public get isEnabledCheckboxVisible() {
            return this.template?.groups?.indexOf(NotificationGroup.DocumentManagementFeature) < 0;
        }

        public isActive(template: NotificationTemplate) {
            return this.template && this.template.id === template.id;
        }

        public isTagGroupVisible(group: TagGroup) {
            const data = NotificationTemplateSetupController.filterData[this.template?.templateCode];
            return !data || data.indexOf(group) > -1;
        }

        private static filterData = {
            "DocMgmtSignerPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.DocumentPackage],
            "DocMgmtSignerExternal": [TagGroup.Company, TagGroup.DocumentPackage],
            "DocMgmtViewerPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.DocumentPackage],
            "DocMgmtViewerExternal": [TagGroup.Company, TagGroup.DocumentPackage],
            "DocMgmtEnvelopeCompletedPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.DocumentPackage],
            "DocMgmtEnvelopeCompletedExternal": [TagGroup.Company, TagGroup.DocumentPackage],
            "DocMgmtGrantAcceptSignerPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.Award, TagGroup.DocumentPackage],
            "DocMgmtSeedCapAcceptSignerPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.SeedCapital, TagGroup.DocumentPackage],
            "DocMgmtEnvelopeDeclinedPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.DocumentPackage],
            "DocMgmtEnvelopeDeclinedExternal": [TagGroup.Company, TagGroup.DocumentPackage],
            "DocMgmtEnvelopeVoidedPortal": [TagGroup.Company, TagGroup.EquityHolder, TagGroup.DocumentPackage],
            "DocMgmtEnvelopeVoidedExternal": [TagGroup.Company, TagGroup.DocumentPackage],
        };
    }

    angular.module("admin.comms").controller("notificationTemplateSetupController", NotificationTemplateSetupController);
}