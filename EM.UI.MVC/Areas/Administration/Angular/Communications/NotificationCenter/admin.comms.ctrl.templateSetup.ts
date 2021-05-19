namespace admin.comms {

    class NotificationTemplateSetupController implements ng.IController {

        public initialized: boolean;
        public template: NotificationTemplate;
        public templates: _.Dictionary<NotificationTemplate[]>;
        public tags: _.Dictionary<MergeTagInfo[]>;

        private savedTemplate: string;
        private tagCollapseToggle: boolean;
        private templateCollapseToggle: boolean = true;

        private parser = new DOMParser();
        private serializer = new XMLSerializer();

        /** Inject notation needed for proper minification. */
        public static readonly $inject = [
            "$sce",
            "$confirm",
            "notificationService",
            "uiAlertsService",
            "$scope",
        ];

        constructor(
            private $sce: ng.ISCEService,
            private $confirm: IConfirmFactory,
            private notificationService,
            private uiAlertsService: IUiAlertsService,
            private $scope
        ) {
            this.getNotificationTemplates();
            this.getTags();

            this.$scope.viewRawHtml = !("srcdoc" in document.createElement("iframe"))
        }

        public get isSaveButtonVisible() {
            return this.template && (this.template.isDisableable || this.template.isEditable);
        }

        public get hasUnsavedChanges() {
            return this.savedTemplate !== angular.toJson(this.template);
        }

        public get body() {
            var document = this.parser.parseFromString(this.template.body, "text/html");
            document.querySelectorAll("a").forEach(a => a.target = "_blank");
            var html = this.serializer.serializeToString(document);
            return this.$sce.trustAsHtml(html);
        }

        public isActive(template: NotificationTemplate) {
            return this.template && this.template.id === template.id;
        }

        public isTagGroupVisible(group: TagGroup) {
            const data = NotificationTemplateSetupController.filterData[this.template?.templateCode];
            return !data || data.indexOf(group) > -1;
        }

        public getGlyphIconClass(template: NotificationTemplate) {
            return template.isSystem ? "glyphicon glyphicon-flash" : template.isEnabled
                ? "glyphicon-check" : "glyphicon-unchecked";
        }

        public getGlyphIconTitle(template: NotificationTemplate) {
            return template.isSystem ? "System" : template.isEnabled
                ? "Enabled" : "Disabled";
        }

        public onMergeTagsClick() {
            ($('.tags-collapse') as any).collapse((this.tagCollapseToggle = !this.tagCollapseToggle) ? 'show' : 'hide');
        }

        public onTemplateTitleClick() {
            ($('.templates-collapse') as any).collapse((this.templateCollapseToggle = !this.templateCollapseToggle) ? 'show' : 'hide');
        }

        public selectTemplate(template: NotificationTemplate, event: ng.IAngularEvent) {
            if (this.hasUnsavedChanges) {
                const data = {
                    text: "This notification template has unsaved changes. Your changes will be lost if you do not save them.",
                    ok: "SAVE",
                    cancel: "DON'T SAVE",
                } as IConfirmFactoryData;

                const settings = {
                    size: "sm",
                    templateUrl: "/em/Areas/Administration/Angular/Communications/NotificationCenter/admin.comms.tmpl.modal.saveConfirmation.html",
                } as ng.ui.bootstrap.IModalSettings;

                this.$confirm(data, settings).then(() => {
                    this.saveTemplate().then(() => {
                        this.openTemplate(template);
                    });
                }).catch((reason: string) => {
                    if (reason !== "cancel") {
                        event.preventDefault();
                    } else {
                        this.openTemplate(template);
                    }
                });
            } else {
                this.openTemplate(template);
            }
        }

        public insertTag(tag: MergeTagInfo) {
            console.log('Inserting tag', tag);
        }

        private saveTemplate(): IPromise<ISaveResult> {
            this.initialized = false;
            this.uiAlertsService.clearAndSaving();
            return this.notificationService.updateNotificationTemplate(this.template).then(() => {
                this.uiAlertsService.clearAndSuccess("Notification template");
                this.updateTemplate(this.template);
                this.trackChanges();
            }).catch(e => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(e);
            }).finally(() => {
                this.initialized = true;
            });
        }

        /**
         * Update cached template.
         * @param template
         */
        private updateTemplate(template: NotificationTemplate) {
            for (let group of Object.keys(this.templates)) {
                let array = this.templates[group];
                for (let i = 0, len = array.length; i < len; i++) {
                    if (array[i].id === template.id) {
                        array[i] = template;
                        return;
                    }
                }
            }
        }

        private trackChanges() {
            this.savedTemplate = angular.toJson(this.template);
        }

        private openTemplate(template: NotificationTemplate) {
            this.template = { ...template };
            this.trackChanges();
        }

        private getNotificationTemplates(): IPromise<DataResponse<NotificationTemplate[]>> {
            this.initialized = false;
            return this.notificationService.getNotificationTemplates()
                .then((results: DataResponse<NotificationTemplate[]>) => {
                    this.templates = _.groupBy(results.data, x => x.groups.length ? x.groups[0] : "Uncategorized");

                    if (results.data.length) {
                        this.openTemplate(results.data[0]);
                    }

                }).finally(() => {
                    this.initialized = true;
                });
        }

        private getTags(): IPromise<DataResponse<MergeTagInfo[]>> {
            return this.notificationService.getNotificationTemplateTags()
                .then((results: DataResponse<MergeTagInfo[]>) => {
                    this.tags = _.groupBy(results.data, x => x.group);
                });
        }

        private static filterData = {
            "TdaOnBoardingTwoFactor":/*           */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
            "TdaOnBoardingIntro":/*               */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],

            "DocMgmtSignerPortal":/*              */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtSignerExternal":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement],
            "DocMgmtViewerPortal":/*              */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtViewerExternal":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement],
            "DocMgmtEnvelopeCompletedPortal":/*   */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtEnvelopeCompletedExternal":/* */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement],
            "DocMgmtGrantAcceptSignerPortal":/*   */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder, TagGroup.Award],
            "DocMgmtSeedCapAcceptSignerPortal":/* */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder, TagGroup.SeedCapital],
            "DocMgmtEnvelopeDeclinedPortal":/*    */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtEnvelopeDeclinedExternal":/*  */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement],
            "DocMgmtEnvelopeVoidedPortal":/*      */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtEnvelopeVoidedExternal":/*    */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement],

            "PreclearanceSubmitted":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
            "PreclearanceProcessed":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
            "PreclearanceRequested":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
        };
    }

    angular.module("admin.comms").controller("notificationTemplateSetupController", NotificationTemplateSetupController);

    angular.module("admin.comms").directive('iframeAutoheight', [function () {
        return {
            restrict: 'A',
            link: function (scope, element: any, attrs) {
                element.on('load', function () {
                    var height = element[0].contentWindow.document.body.scrollHeight + 35;
                    element.css('height', height + 'px');
                });
            }
        }
    }]);
}