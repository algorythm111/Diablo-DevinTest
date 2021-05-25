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
            "$timeout"
        ];

        constructor(
            private $sce: ng.ISCEService,
            private $confirm: IConfirmFactory,
            private notificationService,
            private uiAlertsService: IUiAlertsService,
            private $scope,
            private $timeout
        ) {
            this.getNotificationTemplates();

            // As per PO request, using the hard-coded list of tags.
            // To get the full list of tag, use getTags() method.
            // this.getTags();
            this.getStaticKeys();

            // In IE, default to text view
            this.$scope.viewRawHtml = !("srcdoc" in document.createElement("iframe"))
        }

        public get isSaveButtonVisible() {
            return this.template && (this.template.isDisableable || this.template.isEditable);
        }

        public get hasUnsavedChanges() {
            //if any active tinymce editor is present
            if (tinymce.editors[0]) {
                this.template.body = tinymce.get(tinymce.editors[0].id).getContent();
            }
            return this.savedTemplate !== angular.toJson(this.template);
        }

        public get body() {
            var html = this.sanitize(this.template.body);
            return this.$sce.trustAsHtml(html);
        }

        public isActive(template: NotificationTemplate) {
            return this.template && this.template.id === template.id;
        }

        public isTagGroupVisible(group: TagGroup) {
            const data = NotificationTemplateSetupController.filterData[this.template?.typeCode];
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
            //insert tag into tiny mce editor
            tinymce.get(tinymce.editors[0].id).execCommand('mceInsertContent', false,"[["+tag.keys[0] + "]]");
        }

        private saveTemplate(): IPromise<ISaveResult> {
            if (!this.template.body || !this.template.subject) {
                this.uiAlertsService.createErrorAlert("Notification Subject and Body cannot be empty");
            }
            else {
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
            //remove any potentially open tinymceeditor
            tinymce.remove("#tinymcetextarea");
            //if template is editable then load tinymce editor
            if (template.isEditable) {
                this.$timeout(() => {
                    tinymce.init({
                        selector: '#tinymcetextarea',
                        plugins: 'code fullscreen autoresize fullpage',
                        skin_url: '../../Content/node_modules/tinymce/skins/ui/oxide',
                        content_css: '../../Content/node_modules/tinymce/skins/ui/oxide/content.min.css',
                        allow_conditional_comments: true,
                        branding: false,
                        init_instance_callback: function (editor) {
                            editor.setContent(template.body);
                        }
                    });
                }, 0);
            }
            this.template = { ...template };
            this.trackChanges();
        }

        private getNotificationTemplates(): IPromise<DataResponse<NotificationTemplate[]>> {
            this.initialized = false;
            return this.notificationService.getNotificationTemplates()
                .then((results: DataResponse<NotificationTemplate[]>) => {
                    // Group templates
                    this.templates = _.groupBy(results.data, x => x.groups.length ? x.groups[0] : "Uncategorized");

                    // Sort templates within each group by typeCode, but system notifications are on top
                    for (let group of Object.keys(this.templates)) {
                        this.templates[group] = this.templates[group]
                            .sort((a, b) => a.typeCode.localeCompare(b.typeCode, void 0, { numeric: true }))
                            .sort((a, b) => a.isSystem ? -1 : 1);
                    }

                    // Open the first template
                    if (results.data.length) {
                        this.openTemplate(results.data[0]);
                    }

                }).finally(() => {
                    this.initialized = true;
                });
        }

        private sanitize(str: string) {
            var document = this.parser.parseFromString(str, "text/html");
            document.querySelectorAll("a").forEach(a => a.target = "_blank");
            document.querySelectorAll("script").forEach(x => x.remove());
            document.querySelectorAll("*").forEach(x => {
                for (let i = 0, len = x.attributes.length; i < len; i++) {
                    let attr = x.attributes[i];
                    if (attr.name.startsWith("on") || attr.value.trim().toLowerCase().startsWith("javascript:")) {
                        attr.value = "";
                    }
                }
            });
            var result = this.serializer.serializeToString(document);
            return result;
        }

        /** Get the full list of tags from back-end. */
        private getTags(): IPromise<DataResponse<MergeTagInfo[]>> {
            return this.notificationService.getNotificationTemplateTags()
                .then((results: DataResponse<MergeTagInfo[]>) => {
                    this.tags = _.groupBy(results.data, x => x.group);
                });
        }

        /** Get a hard-coded subset of tags. */
        private getStaticKeys() {
            this.tags = this.tags || {};
            for (let group of Object.keys(NotificationTemplateSetupController.Tags)) {
                let array = NotificationTemplateSetupController.Tags[group] as string[];
                this.tags[group] = array.map(x => { return { keys: [x], group: group } });
            }
        }

        private static filterData = {
            "TdaOnBoardingTwoFactor":/*           */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
            "TdaOnBoardingIntro":/*               */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],

            "DocMgmtSignerPortal":/*              */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtSignerExternal":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.CompanyContact],
            "DocMgmtViewerPortal":/*              */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtViewerExternal":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.CompanyContact],
            "DocMgmtEnvelopeCompletedPortal":/*   */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtEnvelopeCompletedExternal":/* */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.CompanyContact],
            "DocMgmtGrantAcceptSignerPortal":/*   */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder, TagGroup.Award],
            "DocMgmtSeedCapAcceptSignerPortal":/* */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder, TagGroup.SeedCapital],
            "DocMgmtEnvelopeDeclinedPortal":/*    */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtEnvelopeDeclinedExternal":/*  */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.CompanyContact],
            "DocMgmtEnvelopeVoidedPortal":/*      */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.EquityHolder],
            "DocMgmtEnvelopeVoidedExternal":/*    */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.DocumentManagement, TagGroup.CompanyContact],

            "PreclearanceSubmitted":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
            "PreclearanceProcessed":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
            "PreclearanceRequested":/*            */[TagGroup.Partner, TagGroup.Miscellaneous, TagGroup.Company, TagGroup.EquityHolder],
        };

        private static Tags = {
            [TagGroup.Company]: [
                "COMPANYNAME"
            ],

            [TagGroup.EquityHolder]: [
                "EQUITYHOLDERCODE",
                "FIRSTNAME",
                "LASTNAME",
                "MIDDLENAME",
                "NICKNAME",
                "OWNERNAME",
                "HIREDATE",
                "RETIREMENTELIGIBILITYDATE",
                "REFERENCEFIELD",
                "USERCODE1",
                "USERCODE2",
                "USERCODE3",
                "USERCODE4",
                "USERCODE5",
                "USERCODE6",
                "USERCODE7",
                "USERCODE8",
                "USERCODE9",
                "USERCODE10",
                "USERCODE11",
                "USERCODE12",
            ],

            [TagGroup.CompanyContact]: [
                "FIRSTNAME",
                "LASTNAME",
                "EMAILADDRESS",
                "PHONE",
            ],

            [TagGroup.Award]: [
                "GRANTNUMBER",
                "GRANTDATE",
                "GRANTDATEWORDS",
                "GRANTEXPIRATIONDATE",
                "GRANTPRICE",
                "GRANTTYPE",
                "MARKETPRICEATAWARDWORDS",
                "SHARESGRANTED",
                "SHARESGRANTEDWORDS",
                "STOCKOPTIONPLANNAME",
                "VESTINGSTARTDATE",
                "GRANTACTIONSETUP",
                "GRANTCODE1",
                "GRANTCODE2",
                "GRANTCODE3",
                "GRANTCODE4",
                "GRANTCODE5",
                "GRANTCODE6",
                "GRANTCODE7",
                "GRANTCODE8",
                "GRANTCODE9",
                "GRANTCODE10",
            ],

            [TagGroup.SeedCapital]: [
                "PRINCIPALISSUED",
                "SEEDCAPITALIDNUMBER",
                "SEEDISSUEDATE",
            ],

            [TagGroup.DocumentManagement]: [
                "PACKAGENAME",
                "PACKAGEDESCRIPTION",
                "ENVELOPECODE",
                "RECIPIENTROLE",
            ],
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