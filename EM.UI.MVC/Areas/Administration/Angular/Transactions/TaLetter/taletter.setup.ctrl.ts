(() => {
    interface IScope extends ng.IScope {
        [key: string]: any;
        dropHandler: (ev: DragEvent) => void,
        dragOverHandler: (ev: MouseEvent) => void,
    }

    class AdminTransactionsTaLetterSetupController implements ng.IController {

        public readonly templatesForm: IFormController;
        public readonly actionList = [
            {
                displayName: 'Save',
                action: () => this.save(),
                safeForReadOnly: false,
                disabled: () => !this.templates?.length || this.isLoading,
            },
            {
                displayName: 'Save & Exit',
                action: () => this.save(true),
                safeForReadOnly: false,
                disabled: () => !this.templates?.length || this.isLoading,
            },
            {
                displayName: 'Exit Without Saving',
                action: () => this.exit(),
                safeForReadOnly: true,
            },
        ] as uic.types.ICallbackAction[];

        public templates = [] as TaLetterTemplate[];
        public isLoading = false;

        private loginId: string;
        private readonly maxFileCount = 10;
        private readonly maxFileSize = 20971520; // = 20 * 1024 * 1024;
        private readonly acceptContentType = [
            'application/vnd.openxmlformats-officedocument.wordprocessingml.document', // .docx
            'application/vnd.openxmlformats-officedocument.wordprocessingml.template', // .dotx
            'application/msword', // .doc, .dot
        ];
        public readonly acceptAttr = this.acceptContentType.join();

        public readonly scheduleOptions = [
            { id: 'N', label: 'None' },
            { id: 'T17', label: '5 p.m. EST' }, // per Briant, display Eastern Time regardless of the user's local time zone.
            { id: 'T19', label: '7 p.m. EST' },
            { id: 'T22', label: '10 p.m. EST' },
        ]

        private mergeFields = [
            // Company
            { field: 'CompanyCUSIP', category: 'Company' },
            { field: 'Image:CompanyLogo', category: 'Company' },

            // Plan
            { field: 'PlanName', category: 'Plan' },
            { field: 'EsppPlanName', category: 'Plan' },

            // ESPP
            { field: 'SharesPurchased', category: 'ESPP' },

            // Options
            { field: 'SettlementDate', category: 'Stock Option Transaction' },
            { field: 'SharesExercised', category: 'Stock Option Transaction' },
            { field: 'NetSharesIssued', category: 'Stock Option Transaction' },
            { field: 'SharesForTaxesOptions', category: 'Stock Option Transaction' },

            // Releases
            { field: 'ReleaseDate', category: 'Restricted Stock Transaction' },
            { field: 'TradeDate', category: 'Restricted Stock Transaction' },
            { field: 'SharesReleased', category: 'Restricted Stock Transaction' },
            { field: 'SharesTaxed', category: 'Restricted Stock Transaction' },
            { field: 'NetShares', category: 'Restricted Stock Transaction' },
            { field: 'SharesForTaxesRelease', category: 'Restricted Stock Transaction' },

            // Letter: Generic
            { field: 'ControlNumber', category: 'Letter' },
            { field: 'Date', category: 'Letter' },

            // Letter: Grouping
            { field: 'TableStart:Plan', category: 'Letter' },
            { field: 'TableEnd:Plan', category: 'Letter' },
            { field: 'BeginGroup:Plan', category: 'Letter' },
            { field: 'EndGroup:Plan', category: 'Letter' },
            { field: 'TableStart:EsppPlan', category: 'Letter' },
            { field: 'TableEnd:EsppPlan', category: 'Letter' },
            { field: 'BeginGroup:EsppPlan', category: 'Letter' },
            { field: 'EndGroup:EsppPlan', category: 'Letter' },
        ] as MergeFieldModel[];

        static readonly $inject = [
            '$confirm',
            '$window',
            '$state',
            '$scope',
            '$uibModal',
            'downloadFileSvc',
            'profileState',
            'taLetterService',
            'gatewaySvc',
            'uiAlertsService',
        ];

        constructor(
            private readonly $confirm: IConfirmFactory,
            private readonly $window: ng.IWindowService,
            private readonly $state: ng.ui.IStateService,
            private readonly $scope: IScope,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly downloadFileSvc: util.interfaces.IDownloadService,
            private readonly profileState: ProfileState,
            private readonly taLetterService: TaLetterService,
            private readonly gatewaySvc: GatewayService,
            private readonly uiAlertsService: uic.UiAlertsService,
        ) {
            this.$scope.dropHandler = this.dropHandler.bind(this);
            this.$scope.dragOverHandler = this.dragOverHandler.bind(this);
            this.$scope.$on('fileUploaded', this.fileUploaded);

            window.addEventListener('message', this.receiveMessage);
            this.$scope.$on("$destroy", _ => {
                window.removeEventListener('message', this.receiveMessage);
                this.uiAlertsService.clearAlerts();
            });

            this.isLoading = true;
            this.uiAlertsService.clearAlerts();
            Promise.all([
                this.taLetterService.getTaLetters(),
                this.profileState.getUserSession(),
                this.taLetterService.hasTransactionImport(),
            ]).then(x => {
                this.templates = x[0].data || [];
                this.loginId = x[1].loginId;

                const hasTransactionImport = !!x[2].value;
                if (hasTransactionImport && !this.scheduleOptions.some(o => o.id === 'F')) {
                    // only show the 'Transact File' option when a Transaction import 
                    // configured for the NextGen broker using the BDBI connector interface.
                    this.scheduleOptions.push({ id: 'F', label: 'Transact File' });
                }
                this.isLoading = false;
            }).catch(e => {
                this.serverErrorHandler(e);
                this.isLoading = true; // let it spin
            }).finally(() => {
                this.$scope.$apply();
            });
        }

        public get maxFiles() {
            return this.templates.length >= this.maxFileCount;
        }

        fileUploaded = (event, files: FileList) => {
            if (!files) return;

            let originalLen = this.templates.length;
            let newLen = originalLen;
            for (let i = 0, len = files.length; i < len; i++) {
                if (this.maxFiles) break;
                const file = files[i];
                if (file.size > this.maxFileSize) continue;
                if (this.acceptContentType.indexOf(file.type) < 0) continue;
                const name = file.name.substring(0, file.name.lastIndexOf('.')) || file.name;
                const template = this.createNewTemplate(name, file);
                newLen = this.templates.push(template);
            }
            const numAdded = newLen - originalLen;
            if (numAdded === files.length) {
                this.uiAlertsService.success(`You've added ${numAdded} template(s). Click on "Actions > Save" to confirm uploading.`);
            } else if (numAdded) {
                this.uiAlertsService.warning(`You've added ${numAdded} template(s). Click on "Actions > Save" to confirm uploading. Some files were skipped. Only .docx, .dotx, .doc, or .dot files are accepted (up to ${this.maxFileCount} files, 20 MB each).`);
            } else {
                this.uiAlertsService.danger(`You haven't added any templates. Only .docx, .dotx, .doc, or .dot files are accepted (up to ${this.maxFileCount} files, 20 MB each).`);
            }
            this.$scope.$apply();
        };

        run = (template: TaLetterTemplate, event: MouseEvent) => {
            if (event.shiftKey) {
                this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Transactions/TaLetter/runOptions.modal.tmpl.html',
                    controller: 'adminTransactionsRunOptionsModalController',
                    controllerAs: 'ctrl',
                    backdrop: 'static',
                    size: 'md',
                    resolve: { template: template }
                }).result.then((date: Date) => {
                    this.runTaLetter(template, date);
                });
            } else {
                this.runTaLetter(template);
            }
        };

        private runTaLetter = (template: TaLetterTemplate, date?: Date) => {
            template.isRunning = true;
            this.taLetterService.runTaLetter(template.id, date).finally(() => delete template.isRunning);
        };

        downloadTemplate = (template: TaLetterTemplate) => {
            if (template.id) {
                this.isLoading = true;
                this.taLetterService.downloadTemplate(template.id)
                    .catch(e => {
                        if (e.status === 400) this.uiAlertsService.danger('TA letter not found. Please refresh this page or contact support for assistance.');
                        else this.serverErrorHandler(e);
                    })
                    .finally(() => this.isLoading = false);
            } else {
                this.downloadFileSvc.downloadFile(template.$$file, template.$$file.name, template.$$file.type);
            }
        };

        createTemplate = () => {
            this.openDocumentEditorWindow();
        };

        openMergeFieldHelp = () => {
            this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Transactions/TaLetter/mergeFieldHelp.modal.tmpl.html',
                controller: 'adminTransactionsMergeFieldHelpModalController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                size: 'md',
                resolve: { mergeFields: () => this.mergeFields },
            })
        };

        editTemplate = (template: TaLetterTemplate) => {
            if (template.editorWindow?.closed === false) {
                template.editorWindow.focus();
            } else if (template.id) {
                this.isLoading = true;
                this.uiAlertsService.clearAlerts();
                this.taLetterService.getTemplateAsSfdt(template.id)
                    .then(response => {
                        const sfdtJson = angular.toJson(response);
                        template.editorWindow = this.openDocumentEditorWindow(sfdtJson, template.letterName, template.id);
                    })
                    .catch(this.serverErrorHandler)
                    .finally(() => this.isLoading = false);
            } else if (template.$$sfdt) {
                template.editorWindow = this.openDocumentEditorWindow(template.$$sfdt, template.letterName, template.$$hashKey);
            }
        };

        deleteTemplate = (index: number) => {
            if (index < 0 || index >= this.templates.length) return;

            const template = this.templates[index];

            if (template.editorWindow?.closed === false) {
                const message = "The editor is currently open for this template. Please close it before deleting to avoid losing any unsaved changes.";
                this.$confirm({ text: message, ok: 'Focus Editor', title: 'Caution' }, { size: "sm" }).then(() => {
                    if (template.editorWindow?.closed === false) {
                        template.editorWindow.focus();
                    }
                })
                return;
            }

            const message = 'Deleting this Transfer Agent Letter template cannot be undone. Continue?';
            this.$confirm({ text: message, ok: 'Delete Template' }, { size: "sm" }).then(() => {
                if (template.id) {
                    this.isLoading = true;
                    const letterName = template.letterName || `#${index + 1}`;
                    this.uiAlertsService.info(`Deleting letter "${letterName}"\u2026`); // Unicode Character 'HORIZONTAL ELLIPSIS' (U+2026)
                    this.taLetterService.deleteTaLetter(template.id)
                        .then(() => {
                            this.templates.splice(index, 1);
                            this.uiAlertsService.success(`The "${letterName}" letter has been deleted.`);
                        })
                        .catch(this.serverErrorHandler)
                        .finally(() => this.isLoading = false);
                } else {
                    this.templates.splice(index, 1);
                }
            });
        };

        editControlNumber = (template: TaLetterTemplate) => {
            if (!template?.id) return;

            this.isLoading = true;
            this.uiAlertsService.clearAlerts();
            this.taLetterService.getTaLetters()
                .then(x => {
                    const t1 = this.templates.find(t => t.id === template.id);
                    const t2 = x.data.find(t => t.id === template.id);
                    if (!t1 || !t2) {
                        this.uiAlertsService.danger('TA letter not found. Please refresh this page or contact support for assistance.');
                        return;
                    }
                    t1.controlNumber = t2.controlNumber;
                    t1.controlNumberPrefix = t2.controlNumberPrefix;
                    this.$uibModal.open({
                        templateUrl: '/em/Areas/Administration/Angular/Transactions/TaLetter/editControlNumber.modal.tmpl.html',
                        controller: 'adminTransactionsEditControlNumberController',
                        controllerAs: 'ctrl',
                        backdrop: 'static',
                        size: 'md',
                        resolve: { template: t1 },
                    }).result.then((result: TaLetterTemplate) => {
                        const index = this.templates.findIndex(x => x.id == result.id);
                        if (index >= 0) {
                            this.templates[index] = result;
                            const letterName = result.letterName || `#${index + 1}`;
                            this.uiAlertsService.success(`Control number for letter "${letterName}" has been successfully saved.`);
                        }
                    });
                })
                .catch(this.serverErrorHandler)
                .finally(() => this.isLoading = false);
        };

        private dropHandler = (ev: DragEvent) => {
            ev.preventDefault();
            if (!this.isLoading) this.fileUploaded(ev, ev.dataTransfer.files);
        };

        private dragOverHandler = (ev: MouseEvent) => {
            ev.preventDefault();
        };

        private openDocumentEditorWindow = (data?: string, documentName?: string, documentId?, errors?: string[]) => {
            const uid = crypto.randomUUID();
            if (!this.$window.constructObjs || typeof this.$window.constructObjs !== 'object') {
                this.$window.constructObjs = {};
            }
            this.$window.constructObjs[uid] = {
                loginId: this.loginId,
                isReadOnly: this.profileState.isReadOnly,
                mergeFields: this.mergeFields,
                headers: [this.gatewaySvc.defaultCsrfAuth()],
                data: data,
                documentName: documentName,
                documentId: documentId,
                errors: errors,
            } as EditDocumentConstructObj;

            const url = `/em/Edit/Document?h=${uid}`;
            const specs = [
                'left=20',
                'top=20',
                `width=${screen.availWidth - 20}`,
                `height=${screen.availHeight - 100}`,
                'resizable',
                'scrollbars',
                'menubar',
                'location=no',
                'status=no',
                'toolbar=no',
            ];

            const wnd = this.$window.open(url, '_blank', specs.join());

            if (wnd) {
                wnd.focus();
            } else {
                // This is needed for Firefox v128.
                const msg = 'Pop-ups are blocked. To view this content, please enable pop-ups for our website.';
                this.$confirm({ title: 'Pop-ups blocked', text: msg, ok: 'Edit Template', }, { size: 'sm' })
                    .then(() => {
                        const wnd = this.$window.open(url, '_blank', specs.join());
                        if (wnd) wnd.focus();
                        else this.uiAlertsService.warning(msg);
                    });
            }

            return wnd;
        };

        private receiveMessage = (event: MessageEvent<EditDocumentMessage>): any => {
            if (event.origin !== this.$window.location.origin || !event.data?.blob || !event.data.sfdt) return;

            let template = this.templates.find(x => event.data.documentId
                && (x.id === event.data.documentId || x.$$hashKey === event.data.documentId));
            if (template) {
                template.letterName = event.data.documentName;
                template.$$file = new File([event.data.blob], template.letterName, { type: event.data.contentType });
                template.$$sfdt = event.data.sfdt;
                template.isDirty = true;
            } else {
                let fileName = event.data.documentName;
                if (!fileName.toLowerCase().endsWith('.docx')) fileName += '.docx';
                const file = new File([event.data.blob], fileName, { type: event.data.contentType });
                template = this.createNewTemplate(event.data.documentName, file, event.data.sfdt);
                this.templates.push(template);
                this.$scope.$apply();
            }

            this.isLoading = true;
            this.uiAlertsService.clearAndSaving();
            this.taLetterService.createOrUpdateTaLetterWithFile(template)
                .then(saveResult => {
                    const id = saveResult.data.createdIds[0] || template.id;
                    template.id = id;
                    this.uiAlertsService.success(`Template "${template.letterName}" saved successfully.`)
                    this.taLetterService.getTaLetters()
                        .then(response => {
                            const idx = this.templates.findIndex(w => w.id === id);
                            if (idx > -1) this.templates[idx] = response.data.find(q => q.id === id);
                        })
                        .catch(this.serverErrorHandler)
                        .finally(() => this.isLoading = false);
                }).catch(e => {
                    if (!+template.id) this.templates.pop();

                    if (e.status === 400 && e.data.errors?.length) {
                        this.openDocumentEditorWindow(event.data.sfdt, event.data.documentName, event.data.documentId, e.data.errors);
                        this.isLoading = false;
                        this.uiAlertsService.clearAlerts();
                    } else {
                        // download file in case of error to prevent data loss
                        this.downloadFileSvc.downloadFile(event.data.blob, event.data.documentName, event.data.contentType);
                        this.serverErrorHandler(e);
                    }
                });
        };

        private save = (exit?: boolean) => {
            if (this.templatesForm.$invalid) {
                this.templatesForm.$setDirty();
                return;
            }

            const promises = this.templates.map(x => {
                // save dirty and new items only, but ignore pristine items.
                if (+x.id && x.isDirty) return this.taLetterService.updateTaLetter(x);
                if (!+x.id) return this.taLetterService.createOrUpdateTaLetterWithFile(x);
            });

            this.isLoading = true;
            this.uiAlertsService.clearAndSaving();
            Promise.all<ng.IHttpPromise<ISaveResult>>(promises.map(x => x?.catch(e => e)))
                .then((results) => {
                    this.uiAlertsService.clearAlerts();
                    const fulfilled = results.filter(x => x?.data?.successful);
                    const rejected = results.filter(x => x?.data?.successful === false);

                    if (fulfilled.length && !rejected.length) {
                        this.uiAlertsService.success(`Saved ${fulfilled.length} template(s).`);
                    } else if (fulfilled.length && rejected.length) {
                        this.uiAlertsService.warning(`Saved ${fulfilled.length} template(s), but ${rejected.length} template(s) failed.`);
                    }

                    const errors = rejected.reduce((a, v) => a.concat(v.data.errors), [] as string[]);
                    errors.forEach(e => this.uiAlertsService.addDanger(e));

                    if (exit) {
                        this.exit().then(_ => this.uiAlertsService.clearAlerts());
                        return;
                    }

                    this.taLetterService.getTaLetters()
                        .then(x => this.templates = x.data)
                        .catch(this.serverErrorHandler)
                        .finally(() => this.isLoading = false);
                })
                .catch(this.serverErrorHandler);
        };

        private exit = () => {
            return this.$state.go('Transactions.TaLetter');
        };

        private createNewTemplate = (name: string, file: File, sfdt?: string) => {
            return {
                id: void 0,
                letterName: name,
                schedule: 'N',
                $$file: file,
                $$sfdt: sfdt,
                controlNumber: 1,
                isDirty: true,
                isRunning: false,
            } as TaLetterTemplate;
        };

        private serverErrorHandler = e => {
            this.isLoading = false;
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createErrorAlert(e);
            this.$scope.$apply();
        }
    }

    angular.module('admin.transactions')
        .controller('adminTransactionsTaLetterSetupController', AdminTransactionsTaLetterSetupController);

})();