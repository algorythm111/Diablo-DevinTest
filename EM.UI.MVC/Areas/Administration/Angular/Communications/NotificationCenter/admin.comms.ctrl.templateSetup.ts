namespace admin.comms {

    class NotificationTemplateSetupController implements ng.IController {

        public initialized: boolean;
        public template: NotificationTemplate;
        public templates: _.Dictionary<NotificationTemplate[]>;
        public tags: _.Dictionary<MergeTagInfo[]>;

        private tagCollapseToggle: boolean;
        private templateCollapseToggle: boolean = true;

        private parser = new DOMParser();
        private serializer = new XMLSerializer();

        /** An instance of TinyMCE Editor. */
        private editor: any; // TODO find out how to use types from Content/node_modules/tinymce/tinymce.d.ts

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
        }

        public get isSaveButtonVisible() {
            return this.template && (this.template.isDisableable || this.template.isEditable);
        }

        public isChanged(form: ng.IFormController) {
            return form.$dirty || this.editor?.isDirty();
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

        public selectTemplate(form: ng.IFormController, template: NotificationTemplate, event: ng.IAngularEvent) {
            if (this.isChanged(form)) {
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
                    this.saveTemplate(form).then(() => {
                        this.openTemplate(template, form);
                    });
                }).catch((reason: string) => {
                    if (reason !== "cancel") {
                        event.preventDefault();
                    } else {
                        this.openTemplate(template, form);
                    }
                });
            } else {
                this.openTemplate(template, form);
            }
        }

        public insertTag(tag: MergeTagInfo) {
            //insert tag into tiny mce editor
            this.editor.execCommand('mceInsertContent', false, "[[" + tag.keys[0] + "]]");
        }

        public saveTemplate(form: ng.IFormController): IPromise<ISaveResult> {
            if (this.editor) {
                this.template.body = this.editor.getContent();
            }

            if (!this.template.body || !this.template.subject) {
                this.uiAlertsService.createErrorAlert("Notification Subject and Body cannot be empty");
            }
            else {
                this.initialized = false;
                this.uiAlertsService.clearAndSaving();
                return this.notificationService.updateNotificationTemplate(this.template).then(() => {
                    this.uiAlertsService.clearAndSuccess("Notification template");
                    this.updateTemplate(this.template);
                    form?.$setPristine();
                    this.editor?.setDirty(false);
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
         * @param template The new template the cache will be updated with.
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

        private openTemplate(template: NotificationTemplate, form: ng.IFormController) {
            //remove any potentially open tinymceeditor
            this.editor?.remove();
            this.editor = null;
            form?.$setPristine();

            if (template.isEditable) {
                this.$timeout(this.initTinyMce.bind(this));
            }

            this.template = { ...template };
        }

        /** Initialize TinyMCE Editor. */
        private initTinyMce() {
            const options = {
                selector: '#tinymcetextarea',
                plugins: 'code fullscreen autoresize fullpage hr image imagetools link advlist lists charmap print preview searchreplace visualblocks table paste',
                toolbar: 'undo redo | styleselect | bold italic | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image | mergetags',
                skin_url: '../../Content/node_modules/tinymce/skins/ui/oxide',
                content_css: '../../Content/node_modules/tinymce/skins/ui/oxide/content.min.css',
                allow_conditional_comments: true,
                branding: false,
                init_instance_callback: editor => {
                    editor.setContent(this.template.body);
                },
                setup: editor => {
                    editor.on("change", () => {
                        this.$timeout(() => {
                            this.$scope.$digest();
                        });
                    });

                    // add the Insert Tag tool-bar button
                    editor.ui.registry.addMenuButton("mergetags", {
                        text: "Insert tag",
                        fetch: callback => {
                            const tags = NotificationTemplateSetupController.Tags;
                            const items = Object.keys(tags)
                                .filter(x => this.isTagGroupVisible(x as TagGroup))
                                .map(g => {
                                    return {
                                        type: 'nestedmenuitem',
                                        text: g,
                                        tooltip: "Insert a merge tag",
                                        getSubmenuItems: () => {
                                            return (tags[g] as string[]).map(x => {
                                                return {
                                                    type: 'menuitem',
                                                    text: x,
                                                    onAction: () => editor.insertContent(`[[${x}]]`),
                                                };
                                            });
                                        }
                                    };
                                });

                            callback(items);
                        }
                    });
                }
            }

            tinymce.init(options).then(editors => {
                // save created instance for future use
                this.editor = editors[0];
            });
        }

        /** Load the Notification Templates from the server. */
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
                    const group = Object.keys(this.templates)[0];
                    if (group) {
                        const template = this.templates[group][0];
                        if (template) {
                            this.openTemplate(template, null);
                        }
                    }
                }).catch(response => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(response);
                }
                ).finally(() => {
                    this.initialized = true;
                });
        }

        /**
         * Sanitizes an HTML string by stripping scripts and forces all links to open in a new window.
         * @param str An HTML string to process.
         */
        private sanitize(str: string) {
            // workaround for legacy browses that do not support forEach for NodeList
            const forEach = <TNode extends Node>(nodes: NodeListOf<TNode>, fn: (value: TNode, key: number, parent: NodeListOf<TNode>) => void) => {
                for (let i = 0, len = nodes.length; i < len; i++) {
                    fn(nodes[i], i, nodes);
                }
            }

            var document = this.parser.parseFromString(str, "text/html");
            forEach(document.querySelectorAll("a"), a => a.target = "_blank");
            forEach(document.querySelectorAll("script"), (x => x.remove()));
            forEach(document.querySelectorAll("*"), (x => {
                for (let i = 0, len = x.attributes.length; i < len; i++) {
                    let attr = x.attributes[i];
                    if (attr.name.startsWith("on") || attr.value.trim().toLowerCase().startsWith("javascript:")) {
                        attr.value = "";
                    }
                }
            }));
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
                "CompanyName"
            ],

            [TagGroup.EquityHolder]: [
                "EquityHolderCode",
                "FirstName",
                "LastName",
                "MiddleName",
                "NickName",
                "OwnerName",
                "HireDate",
                "RetirementEligibilityDate",
                "ReferenceField",
                "UserCode1",
                "UserCode2",
                "UserCode3",
                "UserCode4",
                "UserCode5",
                "UserCode6",
                "UserCode7",
                "UserCode8",
                "UserCode9",
                "UserCode10",
                "UserCode11",
                "UserCode12",
            ],

            [TagGroup.CompanyContact]: [
                "FirstName",
                "LastName",
                "EmailAddress",
                "Phone",
            ],

            [TagGroup.Award]: [
                "GrantNumber",
                "GrantDate",
                "GrantDatewords",
                "GrantExpirationDate",
                "GrantPrice",
                "GrantType",
                "MarketPriceAtAwardWords",
                "SharesGranted",
                "SharesGrantedWords",
                "StockOptionPlanName",
                "VestingStartDate",
                "GrantActionSetup",
                "GrantCode1",
                "GrantCode2",
                "GrantCode3",
                "GrantCode4",
                "GrantCode5",
                "GrantCode6",
                "GrantCode7",
                "GrantCode8",
                "GrantCode9",
                "GrantCode10",
            ],

            [TagGroup.SeedCapital]: [
                "PrincipalIssued",
                "SeedCapitalIdNumber",
                "SeedIssueDate",
            ],

            [TagGroup.DocumentManagement]: [
                "PackageName",
                "PackageDescription",
                "EnvelopeCode",
                "RecipientRole",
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

                const isLegacy = !("srcdoc" in document.createElement("iframe"));
                if (isLegacy) {
                    attrs.$observe("srcdoc", x => {
                        var doc = element[0].contentWindow || element[0].contentDocument.document || element[0].contentDocument;
                        doc.document.open();
                        doc.document.write(x);
                        doc.document.close()
                    });
                }
            }
        }
    }]);
}