namespace admin.documentManagement {
    (function () {
        class DocumentPackageDetailTemplateController implements ng.IController {
            existingPlaceholderSigner: recipients.ISigner = null;
            readonly participantSignerFirstName = "PARTICIPANT SIGNER";
            readonly grantParticipantSignerFirstName = "GRANT PARTICIPANT SIGNER";
            readonly exerciseParticipantSignerFirstName = "EXERCISE PARTICIPANT SIGNER";
            readonly transactionParticipantSignerFirstName = "TRANSACTION PARTICIPANT SIGNER";
            vm: {
                acceptedTypes: string[],
                mergeTypes: string[],
                hasSigners: boolean,
                package: documentPackages.IPackageDetailDto,
                detailsSection: { open: boolean, show?: boolean },
                documentsSection: any,
                signatureWorkflowSection: { open: boolean, show: boolean },
                documentLinkingSection: any,
                documentsSortableOptions: any,
                dropindex: number,
                signersSortableOptions: any,
                newSigner: recipients.ISigner, // why is it here? shouldn't it be a local variable?!
                newPlaceHolderSigner: recipients.ISigner,
                newPackageForm: ng.IFormController,
                actionList: uic.types.ICallbackAction[],
                attachmentType: recipients.AttachmentType,
                title: string,
                categoryOptions: any,
                participantListGridOptions: uiGrid.IGridOptionsOf<any>,
                grantListGridOptions: uiGrid.IGridOptionsOf<any>,
                planListGridOptions: uiGrid.IGridOptionsOf<any>,
                grantPackageCodeGridOptions: uiGrid.IGridOptionsOf<any>,
                securityListGridOptions: uiGrid.IGridOptionsOf<any>,
                transactionsListGridOptions: uiGrid.IGridOptionsOf<recipients.ILink>,
                securityIssueListGridOptions: uiGrid.IGridOptionsOf<any>,
                linkDescriptionMessage: string,

                selectedRows: recipients.ILink[],
                loading: boolean,
                isPackageReleased: boolean,
                packageLinkTypes: { [key: string]: IEnumDetail<recipients.AttachmentType>[] }
            }
            selection: {
                packageTypeSelectedOption: documentPackages.PackageType,
            }
            actions: {
                deleteDocument: (file: IDocument) => void,
                deleteSigner: (singer: recipients.ISigner) => void,
                onPackageTypeChanged: (packageTypeSelectedOption: string, packageTypeSelectedOptionOld: string) => void,
                evaluateSigningOrder: (setSigningOrder: boolean) => void,
                assignNewSignerSigningOrder: () => void,
                autoAssignSigningOrder: () => void,
                orderSigners: () => void,
                saveChanges: () => void,
                adjustOrdinalsBeforeSave: () => void,
                cancelChanges: () => void,
                saveAndExit: (isExit: boolean) => void,
                addSignerModal: () => void,
                addEquityHolderDocumentLinkModal: () => void,
                addGrantLinkModal: () => void,
                addPlanLinkModal: () => void,
                addGrantPackageCodeModal: () => void,
                addLinks: () => void,
                returnPlaceHolderSigner: (packageType: documentPackages.PackageType, packageLinkType: recipients.RecipientDynamicType) => recipients.ISigner,
                onHasAttachmentsChanged: () => void,
                deleteSelectedRows: () => void,
                clearLinks: () => void,
                download: (doc: IDocument) => void,
                quickView: (doc: IDocument) => void,
                changeLinkType: (linkType: recipients.AttachmentType) => void;
                linkToDisabled: () => boolean;
                shouldShowLinkDescription: () => boolean;
                shouldShowSignatureDescription: () => boolean;
                getSignatureDescriptionMessage: () => string;
                getPackageRecipients: () => recipients.ISigner[];
            }

            public isLoadingLinks = false;
            public isLoadingRecipients = false;
            public isModalOpening = false;
            public beneficiaries: Array<{ id: number, value: string }>;
            public selectedBeneficiaries: Array<{ id: number, value: string }>;
            public readonly acceptFileTypes: string;
            public readonly documentNameMaxLength = 200;
            public readonly documentNamePattern = "^[A-Za-z0-9 _\\.\\-]+$";
            public readonly documentNameRegExpr = /[^A-Za-z0-9 _\\.\\-]/g;

            private isDirty = false;
            private viewingIds: number[] = [];
            private downloadingIds: number[] = [];

            // Injection notation needed for proper minification
            public static $inject: string[] = [
                "$scope",
                "$state",
                "docMgmtSvc",
                "$confirm",
                "uiAlertsService",
                "validationService",
                "$filter",
                "$uibModal",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                "$window",
                "$localStorage",
                "admin.documentmanagement.documentPackages.enumDetailLookup",
                "setActions",
                "package",
                "$q",
                "admin.documentManagement.documentPackages.documentPackageService",
                "uiGridConstants",
                "$stateParams",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                "downloadFileSvc",
                "quickViewFileSvc",
            ];

            constructor(
                private $scope: IScope,
                private $state: ng.ui.IStateService,
                private docMgmtSvc: DocumentManagementService,
                private $confirm: IConfirmFactory,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: ValidationService,
                private $filter: ng.IFilterService,
                private $uibModal: ng.ui.bootstrap.IModalService,
                private recipientsEnumDetailProvider: recipients.IEnumDetailsProvider,
                private $window: ng.IWindowService,
                private $localStorage: LocalStorageService,
                // docpackagesEnumDetailProvider is used by html
                private docpackagesEnumDetailProvider: documentPackages.IEnumDetailsProvider,
                setActions: (actions: uic.types.ICallbackAction[]) => void,
                private existingPackage: documentPackages.IPackageDto,
                private $q: ng.IQService,
                private documentPackageService: documentPackages.DocumentPackageService,
                uiGridConstants: uiGrid.IUiGridConstants,
                private $stateParams: { packageType: documentPackages.PackageType },
                private documentEnvelopeService: documentEnvelopes.DocumentEnvelopeService,
                private downloadFileSvc: util.interfaces.IDownloadService,
                private quickViewFileSvc: util.interfaces.IQuickViewService
            ) {
                let formatShareNumber = 'formatNumberLocale:' + $localStorage.userProfileLocal.sharePrecision;
                uiAlertsService.clearAlerts();

                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGEDETAILS.DOCUMENTPACKAGEDETAIL.TEMPLATEDETAIL");

                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGEDETAILS.DOCUMENTPACKAGEDETAIL.TEMPLATEDETAIL") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                this.actions = {
                    deleteDocument: this.deleteDocument.bind(this),
                    deleteSigner: this.deleteSigner.bind(this),
                    onPackageTypeChanged: this.onPackageTypeChanged.bind(this),
                    evaluateSigningOrder: this.evaluateSigningOrder.bind(this),
                    assignNewSignerSigningOrder: this.assignNewSignerSigningOrder.bind(this),
                    autoAssignSigningOrder: this.autoAssignSigningOrder.bind(this),
                    orderSigners: this.orderSigners.bind(this),
                    saveChanges: this.saveChanges.bind(this),
                    adjustOrdinalsBeforeSave: this.adjustOrdersAndIndexBeforeSave.bind(this),
                    cancelChanges: this.exit.bind(this),
                    saveAndExit: this.saveAndExit.bind(this),
                    addSignerModal: this.addSignerModal.bind(this),
                    addEquityHolderDocumentLinkModal: this.addEquityHolderDocumentLinkModal.bind(this),
                    addGrantLinkModal: this.addGrantLinkModal.bind(this),
                    addPlanLinkModal: this.addPlanLinkModal.bind(this),
                    addGrantPackageCodeModal: this.addGrantPackageCodeModal.bind(this),
                    addLinks: this.addLinks.bind(this),
                    returnPlaceHolderSigner: this.returnPlaceHolderSigner.bind(this),
                    onHasAttachmentsChanged: this.onHasAttachmentsChanged.bind(this),
                    deleteSelectedRows: this.deleteSelectedRows.bind(this),
                    clearLinks: this.clearLinks.bind(this),
                    download: this.download.bind(this),
                    quickView: this.quickView.bind(this),
                    changeLinkType: this.changeLinkType.bind(this),
                    linkToDisabled: this.linkToDisabled.bind(this),
                    shouldShowLinkDescription: this.shouldShowLinkDescription.bind(this),
                    shouldShowSignatureDescription: this.shouldShowSignatureDescription.bind(this),
                    getSignatureDescriptionMessage: this.getSignatureDescriptionMessage.bind(this),
                    getPackageRecipients: this.getPackageRecipientsView.bind(this)
                };

                this.selection = {
                    packageTypeSelectedOption: $stateParams.packageType ? $stateParams.packageType : documentPackages.PackageType.Distribution,
                };

                this.vm = {
                    linkDescriptionMessage: "Document(s) will visible to all participant portal users",
                    acceptedTypes: ["htm", "html", "doc", "docx", "pdf"],
                    mergeTypes: ["htm", "html", "doc", "docx"],
                    hasSigners: $stateParams.packageType === documentPackages.PackageType.StandAlone,

                    package: this.returnPristinePackage(this.selection.packageTypeSelectedOption, true),
                    detailsSection: { open: true },
                    documentsSection: {},
                    signatureWorkflowSection: { open: false, show: $stateParams?.packageType !== undefined && $stateParams?.packageType !== null && $stateParams?.packageType !== documentPackages.PackageType.Distribution },
                    documentLinkingSection: {},
                    documentsSortableOptions: {
                        handle: '.documentManagement-myHandle',
                        animation: 150, // animation duration (ms), 0 - no animation
                        update: (e, ui) => {
                            if (this.vm.isPackageReleased) {
                                ui.item.sortable.cancel();
                            }
                            this.isDirty = true;
                        },
                    },
                    dropindex: 0,
                    signersSortableOptions: {
                        handle: '.documentManagement-myHandle',
                        animation: 150, // animation duration (ms), 0 - no animation
                        update: (e, ui) => {
                            let dropindex = ui.item.sortable.dropindex;
                            if (this.vm.isPackageReleased) {
                                ui.item.sortable.cancel();
                            }
                            if (this.vm.package.recipients[dropindex].role === admin.documentManagement.recipients.SignerRole.CarbonCopy) {
                                ui.item.sortable.cancel();
                            }
                            this.isDirty = true;
                        },
                        stop: (e, ui) => {
                            let dropindex = ui.item.sortable.dropindex;
                            if (this.vm.isPackageReleased) {
                                return;
                            }
                            if (!this.vm.package.setSigningOrder) {
                                this.vm.package.setSigningOrder = true;
                                this.actions.autoAssignSigningOrder();
                            } else {
                                if (dropindex !== undefined) {
                                    // if dropped in last index
                                    if (this.vm.package.recipients.length === dropindex + 1) {
                                        this.vm.package.recipients[dropindex].signOrder = (this.vm.package.recipients[dropindex - 1].signOrder) + 1;
                                    }
                                    else {
                                        //if item is between 2 items of same signing order, then give it same order
                                        if (dropindex != 0 && this.vm.package.recipients[dropindex + 1].signOrder === this.vm.package.recipients[dropindex - 1].signOrder) {
                                            this.vm.package.recipients[dropindex].signOrder = (this.vm.package.recipients[dropindex + 1].signOrder);
                                        }
                                        else {
                                            this.vm.package.recipients[dropindex].signOrder = (this.vm.package.recipients[dropindex + 1].signOrder) - 1;
                                        }
                                        //first index
                                        if (this.vm.package.recipients[dropindex].signOrder === 0) {
                                            this.vm.package.recipients[dropindex].signOrder = 1;
                                        }
                                    }
                                }
                                this.updateRecipientsIndex();
                                this.isDirty = true;
                            }
                        }
                    },
                    newSigner: null,
                    newPlaceHolderSigner: null,
                    newPackageForm: null,
                    actionList: [
                        {
                            displayName: "SAVE",
                            action: this.saveAndExit.bind(this, false),
                            disabled: () => this.vm.loading || this.isLoadingLinks || this.isLoadingRecipients,
                            hide: () => this.vm.loading || this.isExistingStandAlonePackage,
                        },
                        {
                            displayName: "SAVE & EXIT",
                            action: this.saveAndExit.bind(this, true),
                            disabled: () => this.vm.loading || this.isLoadingLinks || this.isLoadingRecipients,
                            hide: () => this.vm.loading || this.isExistingStandAlonePackage,
                        },
                        {
                            displayName: "EXIT WITHOUT SAVING",
                            action: this.exit.bind(this),
                            disabled: false,
                            hide: () => this.isExistingStandAlonePackage,
                        },
                        {
                            displayName: "NEW DOCUMENT",
                            action: this.newStandAlonePackage.bind(this),
                            disabled: false,
                            hide: () => this.vm.loading || !this.isExistingStandAlonePackage,
                        },
                        {
                            displayName: "DELETE DOCUMENT",
                            action: this.deleteStandAlonePackage.bind(this),
                            disabled: () => this.vm.loading,
                            hide: () => this.vm.loading || !this.isExistingStandAlonePackage,
                        },
                        {
                            displayName: "EXIT",
                            action: this.exit.bind(this),
                            disabled: false,
                            hide: () => !this.isExistingStandAlonePackage,
                        }
                    ],
                    attachmentType: null,
                    title: "New Document Package",
                    categoryOptions: [],
                    participantListGridOptions: {
                        columnDefs: [
                            { field: "equityHolder.displayName", displayName: "NAME", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "equityHolder.equityHolderCode", displayName: "PARTICIPANT ID ", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "equityHolder.equityHolderCompanyInfo.relationship", displayName: "RELATIONSHIP", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "equityHolder.equityHolderCompanyInfo.status", displayName: "STATUS", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "equityHolder.equityHolderCompanyInfo.hireDate", displayName: "HIRE DATE", enableColumnMenu: false, cellEditableCondition: false, type: "date", },
                            { field: "equityHolder.equityHolderCompanyInfo.terminationDate", displayName: "TERMINATION DATE", enableColumnMenu: false, type: "date", },
                        ],
                        data: null
                    },
                    grantListGridOptions: {
                        columnDefs: [
                            { field: "grant.equityHolder.displayName", displayName: "NAME", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "grant.equityHolder.equityHolderCode", displayName: "PARTICIPANT ID ", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "grant.awardNumber", displayName: "GRANT NUMBER", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "grant.awardType", displayName: "GRANT TYPE", enableColumnMenu: false, cellEditableCondition: false },
                            { field: "grant.grantDate", displayName: "GRANT DATE", enableColumnMenu: false, cellEditableCondition: false, type: "date", },
                            { field: "grant.grantStatus", displayName: "GRANT STATUS", enableColumnMenu: false, cellEditableCondition: false, },
                            { field: "grant.planName", displayName: "PLAN", enableColumnMenu: false, cellEditableCondition: false },
                        ],
                        data: null
                    },
                    planListGridOptions: {
                        columnDefs: [
                            { field: 'plan.planName', displayName: 'PLAN NAME', enableColumnMenu: false, cellEditableCondition: false },
                            { field: 'plan.sequenceNumber', displayName: 'ID #', type: 'number', enableColumnMenu: false, cellEditableCondition: false },
                            { field: 'plan.security.securityName', displayName: 'SECURITY NAME', enableColumnMenu: false, cellEditableCondition: false },
                            { field: 'plan.effectiveDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'EFFECTIVE DATE', enableColumnMenu: false, cellEditableCondition: false },
                        ],
                        data: null
                    },
                    grantPackageCodeGridOptions: {
                        columnDefs: [
                            { field: "grantPackageCode.value", displayName: "GRANT PACKAGE CODE", enableColumnMenu: false },
                            { field: "grantPackageCode.description", displayName: "GRANT PACKAGE CODE DESCRIPTION", enableColumnMenu: false }
                        ],
                        data: null
                    },
                    securityListGridOptions: {
                        columnDefs: [
                            { field: "security.sequenceNumber", displayName: "ID NUMBER", enableColumnMenu: false, defaultSort: { direction: uiGridConstants.ASC, priority: 0 }, type: "number" },
                            { field: "security.securityName", displayName: "SECURITY NAME", enableColumnMenu: false },
                            { field: "security.tickerSymbol", displayName: "TICKER SYMBOL", enableColumnMenu: false },
                            { field: "security.dateCreated", displayName: "DATE CREATED", enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", type: "date", cellClass: "grid-align-center", headerCellClass: "grid-align-center" }
                        ],
                        data: null
                    },
                    transactionsListGridOptions: {
                        columnDefs: [
                            { field: "transaction.equityHolder.displayName", displayName: 'NAME', enableColumnMenu: false },
                            { field: "transaction.equityHolder.equityHolderCode", displayName: 'PARTICIPANT ID', enableColumnMenu: false },
                            { field: "transaction.grantNumber", displayName: 'GRANT NUMBER', enableColumnMenu: false },
                            { field: "transaction.awardType", displayName: 'GRANT TYPE', enableColumnMenu: false },
                            {
                                field: "transaction.grantDate", displayName: 'GRANT DATE', type: 'date', cellFilter: 'date:"MM/dd/yyyy"',
                                enableColumnMenu: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                            {
                                field: "transaction.sharesGranted", displayName: 'SHARES GRANTED', cellFilter: formatShareNumber,
                                cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', enableColumnMenu: false
                            },
                            { field: "transaction.transactionType", minWidth: 200, displayName: 'EVENT TYPE', enableColumnMenu: false },
                            { field: "transaction.exerciseStatus", displayName: 'EVENT STATUS', enableColumnMenu: false },
                            {
                                field: "transaction.eventDate", displayName: 'EVENT DATE', cellFilter: 'date:"MM/dd/yyyy"',
                                enableColumnMenu: false, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                            {
                                field: "transaction.eventShares", displayName: 'EVENT SHARES', cellFilter: formatShareNumber,
                                cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', enableColumnMenu: false
                            },
                        ],
                        data: null
                    },
                    securityIssueListGridOptions: {
                        columnDefs: [
                            { field: "securityIssue.registeredOwner.displayName", displayName: "NAME", enableColumnMenu: false },
                            { field: "securityIssue.registeredOwner.equityHolderCode", displayName: "PARTICIPANT ID", enableColumnMenu: false },
                            { field: "securityIssue.certificateNumber", displayName: "CERTIFICATE NUMBER", enableColumnMenu: false },
                            { field: "securityIssue.issueType", displayName: "ISSUE TYPE", enableColumnMenu: false },
                            { field: "securityIssue.issueDate", displayName: "ISSUE DATE", cellFilter: "date:'MM/dd/yyyy'", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', enableColumnMenu: false },
                            { field: "securityIssue.sharePrice", displayName: "ISSUE PRICE", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', enableColumnMenu: false },
                            { field: "securityIssue.sharesIssued", displayName: "SHARES ISSUED", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: formatShareNumber, enableColumnMenu: false },
                            { field: "securityIssue.security.displaySecurityName", displayName: "SECURITY", enableColumnMenu: false },
                            { field: "securityIssue.issueStatus", displayName: "STATUS", enableColumnMenu: false }
                        ],
                        data: null
                    },
                    selectedRows: [],
                    loading: true,
                    isPackageReleased: false,
                    packageLinkTypes: {
                        [documentPackages.PackageType.CertificateRepresentation]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Securities],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.SecurityIssues],
                        ],
                        [documentPackages.PackageType.Distribution]: [
                            { enum: null, description: "" }, // Blank indicates user might not have made up their mind
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.None],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.EquityHolder],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Grants],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Plans],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.PublicToPortalUsers],
                            //recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.SeedCapital],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Transactions],
                        ],
                        [documentPackages.PackageType.ExerciseAgreement]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Plans],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                        ],
                        [documentPackages.PackageType.GrantAcceptance]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                        ],
                        [documentPackages.PackageType.SeedCapitalAcceptance]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                        ],
                        [documentPackages.PackageType.Signature]: [
                            { enum: null, description: "" }, // Blank indicates user might not have made up their mind
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.None],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.EquityHolder],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Grants],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Plans],
                            //recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.SeedCapital],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Transactions],
                        ],
                        [documentPackages.PackageType.StandAlone]: [
                            { enum: null, description: "" }, // Blank indicates user might not have made up their mind
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.None],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.EquityHolder],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Grants],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Transactions],
                        ],
                    },
                }

                this.vm.documentsSection.open = true;
                this.vm.signatureWorkflowSection.open = true;
                this.vm.documentLinkingSection.open = true;

                this.acceptFileTypes = this.vm.acceptedTypes.map(x => `.${x}`).join();

                this.$scope.$on('docsUploaded', (event, files: FileList) => {
                    this.uiAlertsService.clearAlerts();
                    var documentsAggregateSize = 0;
                    var exceededLimitAlert = false;
                    var invalidFileAlert = false;
                    angular.forEach(this.vm.package.documents, (value, key) => {
                        documentsAggregateSize = documentsAggregateSize + value.contentLength;
                    });
                    for (var i = 0; i < files.length; i++) {
                        const file = files[i];
                        const extension = /(?:\.([^.]+))?$/.exec(file.name)[1];
                        if (extension && this.vm.acceptedTypes.indexOf(extension.toLowerCase()) >= 0) {
                            const document: IDocument = {
                                fileName: file.name,
                                name: (file.name.substring(0, file.name.lastIndexOf('.')) || file.name)?.replace(this.documentNameRegExpr, '_')?.slice(0, this.documentNameMaxLength),
                                categoryId: null,
                                fileData: file,
                                useMergeTags: this.vm.mergeTypes.indexOf(extension.toLowerCase()) > -1,
                                documentIndex: 0,
                                contentLength: file.size,
                                contentType: file.type
                            };
                            documentsAggregateSize = documentsAggregateSize + document.contentLength;
                            //restricting to 20MB i.e. 20000000 in KB
                            if (documentsAggregateSize <= 20000000) {
                                this.vm.package.documents.push(document);
                                this.isDirty = true;
                            } else {
                                exceededLimitAlert = true;
                                documentsAggregateSize = documentsAggregateSize - document.contentLength;
                            }
                        }
                        else {
                            invalidFileAlert = true;
                        }
                    }
                    if (exceededLimitAlert) {
                        this.uiAlertsService.addDanger("Total size of all document templates may not exceed 20 megabytes (MB)");
                    }
                    if (invalidFileAlert) {
                        this.uiAlertsService.addWarning("Some files were not accepted. Allowed file types: doc, docx, html, htm, pdf files.");
                    }
                    $scope.$apply();
                });

                this.$scope.$watch(() => this.selectedBeneficiaries, (newValue: Array<any>, oldValue: Array<any>, scope: ng.IScope) => {
                    if (!this.vm.package?.recipients?.length) return;

                    // remove deselected beneficiaries from recipients array
                    for (let i = this.vm.package.recipients.length - 1; i >= 0; i--) {
                        const recipient = this.vm.package.recipients[i];
                        if (recipient.isBeneficiary && !newValue.some(x => x.id === recipient.entityId)) {
                            this.vm.package.recipients.splice(i, 1);
                        }
                    }

                    // add new selected beneficiaries into recipients array, that aren't there yet
                    for (let i = 0, len = newValue.length; i < len; i++) {
                        const beneficiary = newValue[i];

                        // skip already added beneficiary
                        if (this.vm.package.recipients.some(x => x.isBeneficiary && x.entityId === beneficiary.id)) {
                            continue;
                        }

                        this.vm.newSigner = {
                            firstName: this.getBeneficiaryFirstName(this.vm.newPlaceHolderSigner.dynamicType, beneficiary.value),
                            isPlaceHolderSigner: true,
                            role: recipients.SignerRole.Signer,
                            allowDynamicCarbonCopy: this.vm.package.packageType === documentPackages.PackageType.Signature,
                            isBeneficiary: true,
                            authentication: recipients.AuthenticationType.None,
                            type: recipients.SignerSource.Dynamic,
                            dynamicType: recipients.RecipientDynamicType.LinkedBeneficiary,
                            entityId: beneficiary.id,
                            links: [{
                                entityId: beneficiary.id,
                                type: recipients.RecipientLinkType.Beneficiary
                            }]
                        } as recipients.ISigner;

                        this.actions.assignNewSignerSigningOrder();
                        this.vm.package.recipients.push(this.vm.newSigner);
                        this.updateRecipientsIndex();
                    }

                    this.updateRecipientsIndex();
                });

                this.docMgmtSvc.getPackageOptions().then((result) => {
                    this.vm.categoryOptions = result.data.categories;
                    this.beneficiaries = result.data.beneficiaries;
                });

                if (existingPackage === null) {
                    if ($stateParams?.packageType && $stateParams.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone) {
                        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGEDETAILS.DOCUMENTPACKAGEDETAIL.TEMPLATEDETAILSTANDALONE");
                    }
                    this.vm.loading = false;
                }
                else {
                    const packagePromise = docMgmtSvc.getPackageTemplate(existingPackage.id)
                        .then(p => this.vm.package = p.data);

                    const packageSummaryPromise = documentPackageService.getPackageSummary(existingPackage.id)
                        .then(r => this.existingPackage = r.data);

                    this.vm.loading = true;
                    $q.all([packagePromise, packageSummaryPromise])
                        .finally(() => {
                            this.vm.loading = false;
                            this.initiateExistingPackage();
                            this.vm.signatureWorkflowSection.show = this.vm.package.packageType !== admin.documentManagement.documentPackages.PackageType.Distribution;
                            if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone) {
                                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGEDETAILS.DOCUMENTPACKAGEDETAIL.TEMPLATEDETAILSTANDALONE");
                            }
                        });
                }

                setActions(this.vm.actionList);
                this.watchStateChange();
            }

            public get linkDescriptionMessage() {
                switch (this.vm.attachmentType) {
                    case recipients.AttachmentType.None:
                        return "Document(s) will not be visible on the participant portal.";
                    case recipients.AttachmentType.EquityHolder:
                        return "Document(s) will be visible to each linked participant.";
                    case recipients.AttachmentType.GrantAcceptanceCode:
                        return "Document(s) will be visible to participants with grants with the selected Grant Package Code(s).";
                    case recipients.AttachmentType.Grants:
                        return "Document(s) will be visible to the participant of each linked grant.";
                    case recipients.AttachmentType.Plans:
                        return "Document(s) will be visible to participants with a grant in a linked plan(s).";
                    case recipients.AttachmentType.PublicToPortalUsers:
                        return "Document(s) will be visible on all participants' portals.";
                    case recipients.AttachmentType.Transactions:
                        return "Document(s) will be visible to the participant for each linked transaction(s).";
                    default:
                        return "";
                }
            }

            public get allowMultipleFiles() {
                return this.vm.package.packageType !== documentPackages.PackageType.CertificateRepresentation;
            }

            public get isDocumentUploadButtonDisabled() {
                return this.vm.isPackageReleased
                    || (this.vm.package.packageType === documentPackages.PackageType.CertificateRepresentation && this.vm.package.documents.length > 0)
                    || this.existingPackage?.packageType === documentPackages.PackageType.StandAlone;
            }

            public get isLinkTypeRequired() {
                return this.vm.package?.packageType === documentPackages.PackageType.StandAlone
                    || this.existingPackage?.packageType === documentPackages.PackageType.StandAlone;
            }

            public get isAddLinksButtonDisabled() {
                return this.isExistingStandAlonePackage
                    || !this.vm.attachmentType
                    || this.vm.attachmentType === admin.documentManagement.recipients.AttachmentType.None
                    || this.vm.attachmentType === admin.documentManagement.recipients.AttachmentType.PublicToPortalUsers
                    || (this.vm.package?.packageType === documentPackages.PackageType.StandAlone
                        && (this.vm.participantListGridOptions?.data?.length >= 1
                            || this.vm.grantListGridOptions?.data?.length >= 1
                            || this.vm.transactionsListGridOptions?.data?.length >= 1));
            }

            public get isAddSignerButtonDisabled() {
                return !this.vm.hasSigners
                    || this.vm.isPackageReleased
                    || this.vm.package.packageType === documentPackages.PackageType.ExerciseAgreement;
            }

            public get isBeneficiariesSelectVisible() {
                return this.vm.package.packageType !== documentPackages.PackageType.ExerciseAgreement;
            }

            private get isExistingStandAlonePackage() {
                return this.existingPackage && this.vm.package?.packageType === documentPackages.PackageType.StandAlone;
            }

            private get hasUnsavedChanges() {
                return this.vm.newPackageForm.$dirty || this.isDirty;
            }

            private watchStateChange() {
                const confirmData = {
                    text: "This tab has unsaved changes. Your changes will be lost if you do not save them.",
                    ok: "SAVE",
                    cancel: "DON'T SAVE",
                } as IConfirmFactoryData;

                const confirmSettings = {
                    size: "sm",
                    templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/Modals/Templates/admin.documentManagement.modals.templates.saveConfirmation.html",
                } as angular.ui.bootstrap.IModalSettings;

                const removeStateChangeListener = () => {
                    if (angular.isFunction(removeListener)) {
                        removeListener();
                        removeListener = null;
                    }
                }

                this.$scope.$on("$destroy", (event: ng.IAngularEvent) => {
                    removeStateChangeListener();
                });

                var removeListener = this.$scope.$on("$stateChangeStart", (event: ng.IAngularEvent, next: ng.ui.IState) => {
                    if (this.hasUnsavedChanges && !this.vm.loading) {
                        event.preventDefault();
                        this.$confirm(confirmData, confirmSettings)
                            .then(() => {
                                this.vm.loading = true;
                                this.saveChanges().then(() => {
                                    if (removeListener) {
                                        removeStateChangeListener();
                                        this.$state.go(next);
                                    }
                                }).finally(() => this.vm.loading = false);
                            }, (reason: string) => {
                                if (reason === "cancel" && removeListener) {
                                    removeStateChangeListener();
                                    this.$state.go(next);
                                }
                            });
                    }
                });
            }

            private initiateExistingPackage() {
                this.selection.packageTypeSelectedOption = this.vm.package.packageType;
                this.vm.isPackageReleased = this.existingPackage.status === documentPackages.PackageStatus.Released;

                if (this.vm.package.recipients.length > 0) {
                    this.vm.package.setSigningOrder = false;
                    angular.forEach(this.vm.package.recipients, (value, key) => {
                        if (this.vm.package.packageType === documentPackages.PackageType.Signature) {
                            value.isDistributionGroupSigner = false;
                            value.isParticipantContact = false;
                            value.allowDynamicCarbonCopy = true;
                            value.isPlaceHolderSigner = false;
                        }
                        if (value.signOrder !== 1) {
                            this.vm.package.setSigningOrder = true;
                        }
                    });
                }

                if (this.vm.package.packageType === documentPackages.PackageType.Signature) {
                    this.vm.hasSigners = true;
                    if (this.vm.package.recipients.length > 0) {
                        let distributionGroupSigner = this.vm.package.recipients.filter(r => r.type === recipients.SignerSource.Dynamic && r.dynamicType === recipients.RecipientDynamicType.LinkedDistributionGroups)[0];
                        if (distributionGroupSigner) {
                            distributionGroupSigner.isDistributionGroupSigner = true;
                            distributionGroupSigner.isPlaceHolderSigner = false;
                            distributionGroupSigner.isParticipantContact = false;

                            this.docMgmtSvc.getLinkedDistributionGroup(this.vm.package.id)
                                .then(p => (distributionGroupSigner.firstName = p.data.value));
                        }
                        this.vm.package.recipients.forEach(r => {
                            r.isParticipantContact = r.isEquityHolder;
                        });
                    }
                }

                if (this.vm.package.packageType === documentPackages.PackageType.Distribution && this.vm.package.publicToParticipantPortal) {
                    this.vm.attachmentType = recipients.AttachmentType.PublicToPortalUsers;
                }

                if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.GrantAcceptance && this.vm.package.recipients.length > 0) {
                    this.vm.hasSigners = true;
                    this.vm.package.recipients.forEach(r => {
                        r.isParticipantContact = r.isEquityHolder;
                    });
                } else if (this.vm.package.packageType === documentPackages.PackageType.ExerciseAgreement && this.vm.package.recipients.length > 0) {
                    this.vm.hasSigners = true;
                } else if (this.vm.package.packageType === documentPackages.PackageType.CertificateRepresentation) {
                    this.vm.hasSigners = false;
                    this.vm.attachmentType = recipients.AttachmentType.Securities;
                } else if (this.vm.package.packageType === documentPackages.PackageType.SeedCapitalAcceptance) {
                    this.vm.hasSigners = true;
                    this.vm.package.recipients.forEach(r => {
                        r.isParticipantContact = r.isEquityHolder;
                    });
                }

                this.vm.newPlaceHolderSigner = this.vm.package.recipients.find(
                    r => r.type === recipients.SignerSource.Dynamic
                        && r.dynamicType !== recipients.RecipientDynamicType.LinkedDistributionGroups
                        && r.dynamicType !== recipients.RecipientDynamicType.LinkedBeneficiary);
                this.existingPlaceholderSigner = this.vm.package.recipients.find(
                    r => r.type === recipients.SignerSource.Dynamic
                        && r.dynamicType !== recipients.RecipientDynamicType.LinkedBeneficiary);
                let promise = this.$q.resolve(null);
                if (this.vm.newPlaceHolderSigner) {
                    this.vm.newPlaceHolderSigner.isPlaceHolderSigner = true;
                    this.vm.newPlaceHolderSigner.isDistributionGroupSigner = false;
                    this.vm.newPlaceHolderSigner.isParticipantContact = false;
                    this.vm.newPlaceHolderSigner.firstName = this.getDynamicSignerFirstName(this.vm.package.packageType, this.vm.newPlaceHolderSigner.dynamicType);

                    if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedEquityHolders) {
                        this.vm.attachmentType = recipients.AttachmentType.EquityHolder
                        promise = this.docMgmtSvc.getLinkedEquityHolders(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.participantListGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedGrants) {
                        this.vm.attachmentType = recipients.AttachmentType.Grants;
                        promise = this.docMgmtSvc.getLinkedGrants(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.grantListGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedPlans) {
                        this.vm.attachmentType = recipients.AttachmentType.Plans;
                        promise = this.docMgmtSvc.getLinkedPlans(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.planListGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedGrantPackageCodes) {
                        this.vm.attachmentType = recipients.AttachmentType.GrantAcceptanceCode;
                        promise = this.docMgmtSvc.getLinkedGrantPackageCodes(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.grantPackageCodeGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedSecurities) {
                        this.vm.attachmentType = recipients.AttachmentType.Securities;
                        promise = this.docMgmtSvc.getLinkedSecurities(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.securityListGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedTransactions) {
                        this.vm.attachmentType = recipients.AttachmentType.Transactions;
                        promise = this.docMgmtSvc.getLinkedTransactions(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.transactionsListGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedNone) {
                        this.vm.attachmentType = recipients.AttachmentType.None;
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedSecurityIssues) {
                        this.vm.attachmentType = recipients.AttachmentType.SecurityIssues;
                        promise = this.docMgmtSvc.getLinkedSecurityIssues(this.vm.package.id)
                            .then(p => (
                                p.data.forEach(row => {
                                    if (row.securityIssue.issueType === "Purchase") {
                                        row.securityIssue.certificateNumber = "Treasury";
                                    } else if (row.securityIssue.security.certificatePrefix) {
                                        row.securityIssue.certificateNumber = row.securityIssue.security.certificatePrefix + (angular.isDefined(row.securityIssue.certificateNumber) ? row.securityIssue.certificateNumber : "");
                                    }
                                }),
                                this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.securityIssueListGridOptions.data = this.vm.newPlaceHolderSigner.links));
                    }
                }

                this.isLoadingLinks = true;
                promise.finally(() => this.isLoadingLinks = false);

                if (this.vm.package.effectiveDate) {
                    this.vm.package.effectiveDate = new Date(this.vm.package.effectiveDate);
                }

                // init beneficiaries
                let hasBeneficiaries = false;
                let beneficiariesPromise;
                this.vm.package.recipients
                    .filter(x => x.dynamicType === recipients.RecipientDynamicType.LinkedBeneficiary)
                    .forEach(x => {
                        hasBeneficiaries = true;
                        x.isBeneficiary = true;
                        x.isPlaceHolderSigner = true;
                    });

                if (hasBeneficiaries) {
                    this.isLoadingRecipients = true;
                    beneficiariesPromise = this.docMgmtSvc.getLinkedBeneficiaries(this.vm.package.id).then(x => {
                        this.selectedBeneficiaries = x.data.map(r => r.lookupValue);
                        x.data.forEach(r => {
                            this.vm.package.recipients.forEach(p => {
                                if (p.id === r.recipientId) {
                                    p.firstName = this.getBeneficiaryFirstName(this.vm.newPlaceHolderSigner.dynamicType, r.lookupValue.value);
                                    p.entityId = r.lookupValue.id;
                                }
                            });
                        });
                    }).finally(() => this.isLoadingRecipients = false);
                }

                return this.$q.all([promise, beneficiariesPromise]);
            }

            private deleteDocument(file: IDocument) {
                this.$confirm({ text: 'Deleting this document cannot be undone. Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.vm.package.documents.indexOf(file);
                    if (file.id > 0) {
                        this.uiAlertsService.info("Deleting selected document...");
                        this.docMgmtSvc.deleteDocument(file.id)
                            .then(result => {
                                this.uiAlertsService.success("Document deleted successfully");
                                this.vm.package.documents.splice(index, 1);
                            }).catch(err => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.createErrorAlert(err);
                            });
                    }
                    else {
                        this.vm.package.documents.splice(index, 1);
                    }
                });
            }

            private deleteSigner(signer: recipients.ISigner) {
                this.$confirm({ text: 'Deleting this signer cannot be undone. Continue?' }, { size: 'sm' }).then(() => {
                    const index = this.vm.package.recipients.indexOf(signer);
                    const idx = signer.isBeneficiary
                        ? this.selectedBeneficiaries.findIndex(x => x.id === signer.entityId)
                        : -1;
                    if (signer.id > 0) {
                        this.uiAlertsService.info("Deleting selected signer...");
                        this.isLoadingRecipients = true;
                        this.docMgmtSvc.deleteRecipient(signer.id, false)
                            .then((result: ISaveResult) => {
                                if (!result.successful) throw result;
                                this.uiAlertsService.success("Signer deleted successfully.");
                                this.vm.package.recipients.splice(index, 1);
                                if (idx > -1) this.selectedBeneficiaries.splice(idx, 1);
                                this.updateRecipientsIndex();
                            }).catch(err => {
                                this.uiAlertsService.danger("Error deleting signer.");
                            }).finally(() => this.isLoadingRecipients = false);
                    }
                    else {
                        this.vm.package.recipients.splice(index, 1);
                        if (idx > -1) this.selectedBeneficiaries.splice(idx, 1);
                        this.updateRecipientsIndex();
                    }
                });
            }

            private resetDataOnPackageTypeChange(packageTypeSelectedOption) {
                //common actions
                this.uiAlertsService.clearAlerts();
                this.actions.clearLinks();
                this.vm.signatureWorkflowSection.show = packageTypeSelectedOption !== admin.documentManagement.documentPackages.PackageType.Distribution;

                if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.GrantAcceptance) {
                    //set package defaults
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = true;
                    this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode;

                    //set signer defaults
                    this.vm.newPlaceHolderSigner = this.returnPlaceHolderSigner(packageTypeSelectedOption, admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes);
                    this.vm.package.recipients.unshift(this.vm.newPlaceHolderSigner);

                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.ExerciseAgreement) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = true;
                    let dynamicType = null;

                    if (this.$localStorage.userProfileLocal.exerciseAgreementType.replace(/\s/g, '') === admin.documentManagement.recipients.RecipientLinkType.GrantPackageCode) {
                        this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode;
                        dynamicType = recipients.RecipientDynamicType.LinkedGrantPackageCodes;
                    } else {
                        this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.Plans;
                        dynamicType = recipients.RecipientDynamicType.LinkedPlans;
                    }

                    this.vm.newPlaceHolderSigner = this.returnPlaceHolderSigner(packageTypeSelectedOption, dynamicType);
                    this.vm.package.recipients.unshift(this.vm.newPlaceHolderSigner);
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.Signature) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = true;
                    this.changeLinkType(this.vm.attachmentType);
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.Distribution) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = false;
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.CertificateRepresentation) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = false;
                    this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.Securities;
                    this.changeLinkType(this.vm.attachmentType);
                }
                else if (packageTypeSelectedOption === admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = true;
                    this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode;
                    this.vm.newPlaceHolderSigner = this.returnPlaceHolderSigner(packageTypeSelectedOption, admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes);
                    this.vm.package.recipients.unshift(this.vm.newPlaceHolderSigner);
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.StandAlone) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.package.effectiveDate = new Date();
                }

                this.updateRecipientsIndex();
            }

            private onPackageTypeChanged(packageTypeSelectedOption, packageTypeSelectedOptionOld) {
                let changeAccepted = false;

                if (this.packageHasChange()) {
                    var confirmResult = this.$confirm({ text: 'Changing the Package Type will clear all data.  Continue?' }, { size: 'sm' }).then(() => {
                        changeAccepted = true;
                        this.resetDataOnPackageTypeChange(packageTypeSelectedOption);
                    });

                    confirmResult.finally(() => {
                        if (changeAccepted === false) {
                            this.selection.packageTypeSelectedOption = packageTypeSelectedOptionOld;
                        }
                    });
                } else {
                    this.resetDataOnPackageTypeChange(packageTypeSelectedOption);
                }

            }

            private addSignerModal() {
                if (this.isModalOpening) return;
                const packageType = this.vm.package.packageType;
                const allowDynamicCarbonCopy = packageType === documentPackages.PackageType.Signature;
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.modal.addSigners.html',
                    controller: 'adminDocMgmtAddSignersController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        packageType: () => {
                            return packageType;
                        }
                    }
                });

                modalInstance.result.then((result: IAddSignerResult) => {
                    this.uiAlertsService.clearAlerts();
                    if (!angular.isUndefined(result)) {
                        if (result.source === admin.documentManagement.recipients.SignerSource.EquityHolder) {
                            const promises = [];
                            angular.forEach(result.participantSigners, (value, key) => {
                                let addressPromise = this.docMgmtSvc.getParticipantAddress(value.id, new Date(), 'residential');
                                promises.push(addressPromise);
                                addressPromise.then((addressResult) => {
                                    this.vm.newSigner = {
                                        firstName: value.firstName,
                                        lastName: value.lastName,
                                        role: admin.documentManagement.recipients.SignerRole.Signer,
                                        signOrder: null,
                                        isPlaceHolderSigner: false,
                                        isDistributionGroupSigner: false,
                                        isParticipantContact: false,
                                        allowDynamicCarbonCopy: allowDynamicCarbonCopy,
                                        isEquityHolder: false,
                                        authentication: admin.documentManagement.recipients.AuthenticationType.Portal,
                                        phone: addressResult.cellPhone,
                                        email: value.emailAddress,
                                        type: result.source,
                                        entityId: value.id,
                                        dynamicType: null,
                                        links: null,
                                        recipientIndex: 0
                                    } as recipients.ISigner;
                                    this.actions.assignNewSignerSigningOrder();
                                    this.vm.package.recipients.push(this.vm.newSigner);
                                    this.isDirty = true;
                                    this.updateRecipientsIndex();
                                });
                            });

                            this.isLoadingRecipients = true;
                            this.$q.all(promises).finally(() => this.isLoadingRecipients = false);
                        }
                        else if (result.source === admin.documentManagement.recipients.SignerSource.CompanyContact) {
                            angular.forEach(result.contactSigners, (value, key) => {
                                this.vm.newSigner = {
                                    firstName: value.firstName,
                                    lastName: value.lastName,
                                    role: admin.documentManagement.recipients.SignerRole.Signer,
                                    signOrder: null,
                                    isPlaceHolderSigner: false,
                                    isDistributionGroupSigner: false,
                                    isParticipantContact: value.equityHolderId ? true : false,
                                    allowDynamicCarbonCopy: allowDynamicCarbonCopy,
                                    isEquityHolder: value.equityHolderId ? true : false,
                                    authentication: this.recipientsEnumDetailProvider.AuthenticationLookup[value.authType].enum,
                                    phone: value.phone,
                                    email: value.email,
                                    type: result.source,
                                    entityId: value.id,
                                    dynamicType: null,
                                    links: null,
                                    recipientIndex: 0
                                } as recipients.ISigner;
                                this.actions.assignNewSignerSigningOrder();
                                this.vm.package.recipients.push(this.vm.newSigner);
                                this.isDirty = true;
                            });

                        }
                        else if (result.source === admin.documentManagement.recipients.SignerSource.DistributionGroup) {
                            let alreadyHasDistGroup = false;
                            let alreadyHasDynamic = false;
                            for (var i = 0; i < this.vm.package.recipients.length; i++) {
                                if (this.vm.package.recipients[i].type == admin.documentManagement.recipients.SignerSource.Dynamic) {
                                    alreadyHasDynamic = true;
                                    alreadyHasDistGroup = this.vm.package.recipients[i].dynamicType == admin.documentManagement.recipients.RecipientDynamicType.LinkedDistributionGroups;
                                    break;
                                }
                            }

                            if (alreadyHasDistGroup) {
                                this.uiAlertsService.addWarning("Only one distribution group can be in the signature workflow.");
                                return;
                            } else if (alreadyHasDynamic) {
                                this.uiAlertsService.addWarning("Contact Distribution Group may not be used on a Linked package");
                                return;
                            }

                            this.vm.newSigner = {
                                firstName: result.distributionGroup.value,
                                lastName: null,
                                role: admin.documentManagement.recipients.SignerRole.Signer,
                                signOrder: null,
                                isPlaceHolderSigner: false,
                                isDistributionGroupSigner: true,
                                isParticipantContact: false,
                                allowDynamicCarbonCopy: allowDynamicCarbonCopy,
                                isEquityHolder: false,
                                authentication: admin.documentManagement.recipients.AuthenticationType.None,
                                phone: null,
                                email: null,
                                type: admin.documentManagement.recipients.SignerSource.Dynamic,
                                entityId: result.distributionGroup.id,
                                dynamicType: admin.documentManagement.recipients.RecipientDynamicType.LinkedDistributionGroups,
                                links: [
                                    {
                                        entityId: result.distributionGroup.id,
                                        type: admin.documentManagement.recipients.RecipientLinkType.DistributionGroup
                                    }
                                ],
                                recipientIndex: 0
                            } as recipients.ISigner;
                            this.actions.assignNewSignerSigningOrder();
                            this.vm.package.recipients.push(this.vm.newSigner);
                            this.isDirty = true;
                        }
                        else if (result.source === admin.documentManagement.recipients.SignerSource.NewContact) {
                            this.vm.newSigner = {
                                firstName: result.newContact.firstName,
                                lastName: result.newContact.lastName,
                                role: admin.documentManagement.recipients.SignerRole.Signer,
                                signOrder: null,
                                isPlaceHolderSigner: false,
                                isDistributionGroupSigner: false,
                                isParticipantContact: false,
                                allowDynamicCarbonCopy: allowDynamicCarbonCopy,
                                isEquityHolder: false,
                                authentication: this.recipientsEnumDetailProvider.AuthenticationLookup[result.newContact.authType].enum,
                                phone: result.newContact.phone,
                                email: result.newContact.email,
                                type: admin.documentManagement.recipients.SignerSource.CompanyContact,
                                entityId: result.newContact.id,
                                dynamicType: null,
                                links: null,
                                recipientIndex: 0
                            } as recipients.ISigner;
                            this.actions.assignNewSignerSigningOrder();
                            this.vm.package.recipients.push(this.vm.newSigner);
                            this.isDirty = true;
                        }
                        this.updateRecipientsIndex();
                    }
                });

                this.isModalOpening = true;
                modalInstance.opened.finally(() => this.isModalOpening = false);
            }

            private assignNewSignerSigningOrder() {
                if (this.vm.package.setSigningOrder && this.vm.package.recipients.length > 0) {
                    this.vm.newSigner.signOrder = this.vm.package.recipients[this.vm.package.recipients.length - 1].signOrder + 1;
                } else if (this.vm.package.setSigningOrder && this.vm.package.recipients.length === 0) {
                    //if first signer
                    this.vm.newSigner.signOrder = 1;
                }
            }

            private evaluateSigningOrder(setSigningOrder) {
                if (setSigningOrder) {
                    this.actions.autoAssignSigningOrder();
                } else {
                    angular.forEach(this.vm.package.recipients, (value, key) => {
                        value.signOrder = null;
                    });
                }
            };

            private autoAssignSigningOrder() {
                angular.forEach(this.vm.package.recipients, (value, key) => {
                    value.signOrder = key + 1;
                });
            };

            private orderSigners() {
                this.vm.package.recipients = this.$filter('orderBy')(this.vm.package.recipients, 'signOrder');
                this.updateRecipientsIndex();
            };

            private returnPristinePackage(type: documentPackages.PackageType, onInit: boolean): documentPackages.IPackageDetailDto {
                if (!onInit) {
                    this.validationService.setFormPristine(this.vm.newPackageForm);
                }
                return {
                    name: type === documentPackages.PackageType.StandAlone ? "StandAlone" : "",
                    description: "",
                    effectiveDate: null,
                    packageType: type,
                    documents: [],
                    recipients: [],
                    setSigningOrder: false,
                    id: null,
                    lastModDateTime: new Date(),
                    lastModUserId: 0,
                    publicToParticipantPortal: null
                };
            }

            private addEquityHolderDocumentLinkModal(maxCount: number) {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addEquityHolderDocumentLinks.html',
                    controller: 'adminDocMgmtAddEquityHolderLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        maxCount: maxCount
                    }
                });
                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: admin.participants.IEquityHolder, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.equityHolder.id === value.id)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    equityHolder: {
                                        id: value.id,
                                        emailAddress: value.emailAddress,
                                        firstName: value.firstName,
                                        lastName: value.lastName,
                                        displayName: value.displayName,
                                        equityHolderCode: value.equityHolderCode,
                                        equityHolderCompanyInfo: {
                                            hireDate: value.equityHolderCompanyInfo.hireDate,
                                            relationship: value.equityHolderCompanyInfo.relationship,
                                            status: value.equityHolderCompanyInfo.status,
                                            terminationDate: value.equityHolderCompanyInfo.terminationDate
                                        },
                                    },
                                    plan: null,
                                    grant: null,
                                    entityId: value.id,
                                    id: null,
                                    type: recipients.RecipientLinkType.EquityHolder
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.participantListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private addGrantLinkModal(maxCount: number) {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addGrantLinks.html',
                    controller: 'adminDocMgmtAddGrantLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        maxCount: maxCount
                    }
                });

                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: admin.grants.IGrant, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.grant.id === value.id)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    equityHolder: null,
                                    plan: null,
                                    grant: {
                                        awardNumber: value.awardNumber,
                                        awardType: value.awardType,
                                        grantDate: value.grantDate,
                                        grantStatus: value.grantStatus,
                                        id: value.id,
                                        planName: value.planName,
                                        equityHolder: {
                                            displayName: value.equityHolder.displayName,
                                            equityHolderCode: value.equityHolder.equityHolderCode
                                        }
                                    },
                                    entityId: value.id,
                                    id: null,
                                    type: this.getGrantTypeLinkType(value.awardType)
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.grantListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private addPlanLinkModal() {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addPlanLinks.html',
                    controller: 'adminDocMgmtAddPlanLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        packageId: this.vm.package.id,
                        packageType: () => {
                            return this.vm.package.packageType;
                        }
                    }
                });

                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: settings.plans.IPlan, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.plan.id === value.id)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    equityHolder: null,
                                    plan: {
                                        planName: value.planName,
                                        sequenceNumber: value.sequenceNumber,
                                        effectiveDate: value.effectiveDate,
                                        id: value.id,
                                        security: {
                                            securityName: value.security.securityName
                                        }
                                    },
                                    grant: null,
                                    entityId: value.id,
                                    id: null,
                                    type: recipients.RecipientLinkType.Plan
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.planListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private addGrantPackageCodeModal() {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addGrantPackageCodeLinks.html',
                    controller: 'adminDocMgmtAddGrantPackageCodeLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        packageId: this.vm.package.id,
                        packageType: () => {
                            return this.vm.package.packageType
                        }
                    }
                });

                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: settings.utilities.lookups.services.ILookupValueDto, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.grantPackageCode.id === value.id)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    grantPackageCode: {
                                        id: value.id,
                                        value: value.value,
                                        description: value.description
                                    },
                                    entityId: value.id,
                                    id: null,
                                    type: recipients.RecipientLinkType.GrantPackageCode
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.grantPackageCodeGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private addSecurityLinkModal() {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addSecurityLinks.html',
                    controller: 'adminDocMgmtAddSecurityLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        packageId: this.vm.package.id,
                        packageType: () => {
                            return this.vm.package.packageType
                        }
                    }
                });

                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: settings.securities.ISecurity, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.security.id === value.id)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    security: {
                                        id: value.id,
                                        sequenceNumber: value.sequenceNumber,
                                        tickerSymbol: value.tickerSymbol,
                                        dateCreated: value.dateCreated,
                                        displaySecurityName: value.displaySecurityName,
                                        currentAuthorizedShared: value.currentAuthorizedShared,
                                        totalOutstandingShares: value.totalOutstandingShares,
                                        securityName: value.securityName
                                    } as settings.securities.ISecurity,
                                    entityId: value.id,
                                    id: null,
                                    type: recipients.RecipientLinkType.Security
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.securityListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private addSecurityIssueLinkModal() {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addSecurityIssueLinks.html',
                    controller: 'adminDocMgmtAddSecurityIssueLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        packageId: this.vm.package.id,
                        packageType: () => {
                            return this.vm.package.packageType
                        }
                    }
                });

                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: admin.Transactions.ISecurityIssue, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.securityIssue.id === value.id)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    securityIssue: {
                                        id: value.id,
                                        registeredOwner: {
                                            equityHolderCode: value.registeredOwner.equityHolderCode,
                                            displayName: value.registeredOwner.displayName
                                        },
                                        security: {
                                            displaySecurityName: value.security.displaySecurityName
                                        },
                                        certificateNumber: value.certificateNumber,
                                        issueType: value.issueType,
                                        issueDate: value.issueDate,
                                        sharePrice: value.sharePrice,
                                        sharesIssued: value.sharesIssued,
                                        issueStatus: value.issueStatus,
                                        certificateLocation: value.certificateLocation
                                    } as admin.Transactions.ISecurityIssue,
                                    entityId: value.id,
                                    id: null,
                                    type: recipients.RecipientLinkType.SecurityIssue
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.securityIssueListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private addTransactionsLinkModal() {
                const modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/DocumentLinks/admin.documentManagement.modal.addTransactionDocumentLink.html',
                    controller: 'adminDocMgmtAddTransactionLinkController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        maxCount: this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone ? 1 : null
                    }
                });

                modalInstance.result.then((result) => {
                    if (result && result.length > 0) {
                        angular.forEach(result, (value: admin.Transactions.ITransactionEvent, key) => {
                            var existingLink = this.vm.newPlaceHolderSigner.links.filter(e => e.transaction.id === value.id && e.transaction.transactionType === value.transactionType)[0];
                            if (!existingLink) {
                                let link: recipients.ILink = {
                                    equityHolder: null,
                                    transaction: value,
                                    grant: null,
                                    entityId: value.id,
                                    id: null,
                                    type:
                                        value.transactionType == "PIU Repurchase" ? admin.documentManagement.recipients.RecipientLinkType.PIURepurchase :
                                            value.isEvent ? admin.documentManagement.recipients.RecipientLinkType.RsEvent
                                                : admin.documentManagement.recipients.RecipientLinkType.Exercise,
                                };
                                this.vm.newPlaceHolderSigner.links.push(link);
                                this.isDirty = true;
                            }
                        });
                        this.vm.transactionsListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

                return modalInstance;
            }

            private changeLinkType(linkType: recipients.AttachmentType) {
                let existingPlaceHolderSigner = this.vm.package.recipients.filter(
                    x => x.type === recipients.SignerSource.Dynamic
                        && x.dynamicType !== recipients.RecipientDynamicType.LinkedBeneficiary)[0];
                let index = this.vm.package.recipients.indexOf(existingPlaceHolderSigner);
                if (index < 0) index = 0;
                this.vm.package.publicToParticipantPortal = linkType === recipients.AttachmentType.PublicToPortalUsers;

                const rdt = this.attachmentTypeToRecipientDynamicType(linkType);
                if (rdt) {
                    this.vm.newPlaceHolderSigner = this.returnPlaceHolderSigner(this.vm.package.packageType, rdt);
                } else {
                    this.vm.newPlaceHolderSigner = null;
                    this.selectedBeneficiaries = [];
                }

                if (this.vm.newPlaceHolderSigner && existingPlaceHolderSigner) {
                    this.vm.package.recipients[index] = this.vm.newPlaceHolderSigner;
                }
                else if (this.vm.newPlaceHolderSigner) {
                    this.vm.package.recipients.push(this.vm.newPlaceHolderSigner);
                }
                else {
                    this.vm.package.recipients = this.vm.package.recipients.filter(x => x.type !== recipients.SignerSource.Dynamic)
                }

                if (!linkType || linkType === recipients.AttachmentType.None) {
                    this.vm.package.recipients = this.vm.package.recipients
                        .filter(x => x.dynamicType !== recipients.RecipientDynamicType.LinkedBeneficiary);
                }

                this.vm.package.recipients
                    .filter(x => x.dynamicType === recipients.RecipientDynamicType.LinkedBeneficiary)
                    .forEach(x => {
                        const beneficiary = this.beneficiaries.find(b => b.id === x.entityId);
                        x.firstName = this.getBeneficiaryFirstName(rdt, beneficiary.value);
                    });

                this.updateRecipientsIndex();
            }

            private attachmentTypeToRecipientDynamicType(input: recipients.AttachmentType): recipients.RecipientDynamicType {
                switch (input) {
                    case recipients.AttachmentType.EquityHolder:
                        return recipients.RecipientDynamicType.LinkedEquityHolders;
                    case recipients.AttachmentType.GrantAcceptanceCode:
                    case recipients.AttachmentType.SeedCapital:
                        return recipients.RecipientDynamicType.LinkedGrantPackageCodes;
                    case recipients.AttachmentType.Grants:
                        return recipients.RecipientDynamicType.LinkedGrants;
                    case recipients.AttachmentType.Plans:
                        return recipients.RecipientDynamicType.LinkedPlans;
                    case recipients.AttachmentType.Securities:
                        return recipients.RecipientDynamicType.LinkedSecurities;
                    case recipients.AttachmentType.Transactions:
                        return recipients.RecipientDynamicType.LinkedTransactions;
                    case recipients.AttachmentType.None:
                        return recipients.RecipientDynamicType.LinkedNone;
                    default: return null;
                }
            }

            private addLinks() {
                if (this.isModalOpening) return;
                this.uiAlertsService.clearAlerts();
                this.isModalOpening = true;
                this.openAddLinksModal().opened.finally(() => this.isModalOpening = false);
            }

            private openAddLinksModal() {
                const maxCount = this.vm.package.packageType === documentPackages.PackageType.StandAlone ? 1 : null;
                switch (this.vm.attachmentType) {
                    case recipients.AttachmentType.EquityHolder:
                        return this.addEquityHolderDocumentLinkModal(maxCount);
                    case recipients.AttachmentType.Grants:
                        return this.addGrantLinkModal(maxCount);
                    case recipients.AttachmentType.Plans:
                        return this.addPlanLinkModal();
                    case recipients.AttachmentType.GrantAcceptanceCode:
                        return this.addGrantPackageCodeModal();
                    case recipients.AttachmentType.Securities:
                        return this.addSecurityLinkModal();
                    case recipients.AttachmentType.Transactions:
                        return this.addTransactionsLinkModal();
                    case recipients.AttachmentType.SecurityIssues:
                        return this.addSecurityIssueLinkModal();
                }
            }

            private deleteSelectedRows() {
                const alertStr = "Successfully deleted selected document link(s)";
                const deleteIds = [];
                this.$confirm(
                    { text: `${this.vm.selectedRows.length} Document Link(s) will be deleted. Continue?` },
                    { size: "sm" }
                ).then(() => {
                    this.uiAlertsService.info("Deleting selected document link(s)...");
                    for (let i = this.vm.selectedRows.length - 1; i >= 0; i--) {
                        const value = this.vm.selectedRows[i];
                        const index = this.vm.newPlaceHolderSigner.links.indexOf(value);
                        if (index >= 0) {
                            if (value.id > 0) {
                                deleteIds.push(value.id);
                            } else {
                                this.vm.newPlaceHolderSigner.links.splice(index, 1);
                                this.vm.selectedRows.splice(i, 1);
                            }
                        }
                    }

                    if (deleteIds.length > 0) {
                        this.isLoadingLinks = true;
                        this.docMgmtSvc.deleteLinks(deleteIds, false)
                            .then(result => {
                                this.uiAlertsService.success(alertStr);
                                for (let i = this.vm.newPlaceHolderSigner.links.length - 1; i >= 0; i--) {
                                    if (deleteIds.indexOf(this.vm.newPlaceHolderSigner.links[i].id) >= 0) {
                                        this.vm.newPlaceHolderSigner.links.splice(i, 1);
                                    }
                                }
                                for (let i = this.vm.selectedRows.length - 1; i >= 0; i--) {
                                    if (deleteIds.indexOf(this.vm.selectedRows[i].id) >= 0) {
                                        this.vm.selectedRows.splice(i, 1);
                                    }
                                }
                            })
                            .catch(error => {
                                this.uiAlertsService.danger("Error deleting links");
                            })
                            .finally(() => this.isLoadingLinks = false);
                    } else {
                        this.uiAlertsService.success(alertStr);
                    }
                });
            }

            private returnPlaceHolderSigner(packageType: documentPackages.PackageType, recipientLinkType: admin.documentManagement.recipients.RecipientDynamicType) {
                return this.vm.newSigner = {
                    firstName: this.getDynamicSignerFirstName(packageType, recipientLinkType),
                    lastName: null,
                    role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                    signOrder: 1,
                    isPlaceHolderSigner: true,
                    isDistributionGroupSigner: false,
                    isParticipantContact: false,
                    allowDynamicCarbonCopy: packageType === admin.documentManagement.documentPackages.PackageType.Signature,
                    isEquityHolder: false,
                    authentication: admin.documentManagement.recipients.AuthenticationType.Portal,
                    phone: null,
                    email: null,
                    type: admin.documentManagement.recipients.SignerSource.Dynamic,
                    entityId: null,
                    dynamicType: recipientLinkType,
                    links: [],
                    recipientIndex: 0
                } as recipients.ISigner;
            }

            private onHasAttachmentsChanged() {
                this.uiAlertsService.clearAlerts();
                if (this.vm.newPlaceHolderSigner.links && this.vm.newPlaceHolderSigner.links.length > 0) {
                    let changeAccepted = false;
                    var confirmResult = this.$confirm({ text: 'Remove all links?' }, { size: 'sm' }).then(() => {
                        changeAccepted = true;
                        var deleteAll = true;
                        this.uiAlertsService.info("Deleting all attachments");
                        this.docMgmtSvc.deleteLinks([this.vm.package.id], deleteAll)
                            .then(result => {
                                this.clearLinks();
                                this.uiAlertsService.success("Attachments removed successfully");
                            }).catch(err => {
                                this.uiAlertsService.danger("Error removing attachments");
                            });
                    })
                }
            }

            private clearLinks() {
                if (this.vm.newPlaceHolderSigner) {
                    this.vm.newPlaceHolderSigner.links = [];
                    this.vm.participantListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                    this.vm.grantListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                    this.vm.planListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                    this.vm.grantPackageCodeGridOptions.data = this.vm.newPlaceHolderSigner.links;
                    this.vm.securityListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                    this.vm.transactionsListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                    this.vm.securityIssueListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                }
                var placeHolderSigner = this.vm.package.recipients.filter(e => e.isPlaceHolderSigner === true)[0];
                if (placeHolderSigner) {
                    var index = this.vm.package.recipients.indexOf(placeHolderSigner);
                    this.vm.package.recipients.splice(index, 1);
                }
                this.selectedBeneficiaries = [];
            }

            private packageHasChange(): boolean {
                if (
                    !this.selectedBeneficiaries?.length &&
                    this.vm.package.name === "" &&
                    this.vm.package.description === "" &&
                    this.vm.package.effectiveDate === null &&
                    this.vm.package.documents.length === 0 &&
                    this.vm.package.recipients.filter(x => x.type !== recipients.SignerSource.Dynamic).length === 0 &&
                    !this.vm.package.setSigningOrder &&
                    (this.vm.participantListGridOptions.data == null || this.vm.participantListGridOptions.data.length === 0) &&
                    (this.vm.grantListGridOptions.data === null || this.vm.grantListGridOptions.data.length === 0) &&
                    (this.vm.planListGridOptions.data === null || this.vm.planListGridOptions.data.length === 0) &&
                    (this.vm.grantPackageCodeGridOptions.data === null || this.vm.grantPackageCodeGridOptions.data.length === 0) &&
                    (this.vm.securityListGridOptions.data === null || this.vm.securityListGridOptions.data.length === 0) &&
                    (this.vm.transactionsListGridOptions.data === null || this.vm.transactionsListGridOptions.data.length === 0) &&
                    (this.vm.securityIssueListGridOptions.data === null || this.vm.securityIssueListGridOptions.data.length === 0)
                ) {
                    return false;
                } else {
                    return true;
                }
            }

            private adjustOrdersAndIndexBeforeSave() {
                //If set signing order false - then signOrder as 1 for all
                if (this.vm.package.setSigningOrder === false) {
                    angular.forEach(this.vm.package.recipients, (value, key) => {
                        value.signOrder = 1;
                    });
                }

                //give document index for documents
                let number = 1;
                angular.forEach(this.vm.package.documents, (value, key) => {
                    value.documentIndex = number;
                    number = number + 1;
                });
            }

            private updateRecipientsIndex() {
                let indexValue = 1;
                let maxSignOrder = 0;
                this.vm.package.recipients.filter(x => x.role !== recipients.SignerRole.CarbonCopy && x.dynamicType !== recipients.RecipientDynamicType.LinkedNone)
                    .sort((a, b) => { return a.signOrder - b.signOrder; })
                    .forEach(r => {
                        r.recipientIndex = indexValue++;
                        maxSignOrder = r.signOrder;
                    });
                this.vm.package.recipients.filter(x => x.role === recipients.SignerRole.CarbonCopy)
                    .forEach(r => {
                        r.recipientIndex = indexValue++;
                        r.signOrder = ++maxSignOrder;
                    });
                this.vm.package.recipients.filter(x => x.dynamicType === recipients.RecipientDynamicType.LinkedNone)
                    .forEach(r => {
                        r.recipientIndex = indexValue++;
                        r.signOrder = ++maxSignOrder;
                    });
                this.vm.package.recipients = this.vm.package.recipients
                    .sort((a, b) => a.recipientIndex - b.recipientIndex);
            }

            private saveChanges(): ng.IPromise<any> {
                this.actions.adjustOrdinalsBeforeSave();
                var activeForm = this.vm.newPackageForm;
                if (activeForm.$invalid) {
                    this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.");
                    this.validationService.setFormDirty(activeForm);
                    let defer = this.$q.defer<any>();
                    defer.reject();
                    return defer.promise;
                }

                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                this.vm.loading = true;

                if (this.vm.package.id !== null && this.vm.package.id !== 0) {
                    let updatePromise: ng.IPromise<any> = null;
                    if (this.existingPlaceholderSigner && this.existingPlaceholderSigner != this.vm.newPlaceHolderSigner) {
                        updatePromise = this.docMgmtSvc.deleteRecipient(this.existingPlaceholderSigner.id, false)
                            .then(() => {
                                return this.docMgmtSvc.updatePackage(this.existingPackage.id, this.vm.package);
                            });
                    }
                    else {
                        updatePromise = this.docMgmtSvc.updatePackage(this.existingPackage.id, this.vm.package);
                    }
                    updatePromise.then((result: ISaveResult) => {
                        if (result.successful) {
                            this.isDirty = false;
                            activeForm.$setPristine();
                            this.uiAlertsService.clearAlerts();
                            if (angular.isArray(result.warnings) && result.warnings.length) {
                                for (var msg of result.warnings) this.uiAlertsService.addWarning(msg);
                            } else {
                                this.uiAlertsService.success("Package updated successfully.");
                            }

                            const packagePromise = this.docMgmtSvc.getPackageTemplate(result.createdIds[0])
                                .then(p => this.vm.package = p.data);

                            const summaryPromise = this.documentPackageService.getPackageSummary(result.createdIds[0])
                                .then(d => this.existingPackage = d.data);

                            this.vm.loading = true;
                            this.isLoadingRecipients = true;
                            this.$q.all([packagePromise, summaryPromise])
                                .finally(() => {
                                    this.vm.loading = false;
                                    this.initiateExistingPackage()
                                        .finally(() => this.isLoadingRecipients = false);
                                });
                        } else {
                            this.uiAlertsService.clearAlerts();
                            for (var i = 0; i < result.errors.length; i++) {
                                this.uiAlertsService.createErrorAlert(result.errors[i]);
                            }
                            return updatePromise;
                        }
                    });
                    updatePromise.catch((err) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    updatePromise.finally(() => {
                        this.vm.loading = false;
                    });
                    return updatePromise;
                }
                else {
                    var savePromise = this.docMgmtSvc.createPackage(0, this.vm.package);
                    savePromise.then((result: ISaveResult) => {
                        this.uiAlertsService.clearAlerts();
                        if (result.successful) {
                            this.isDirty = false;
                            activeForm.$setPristine();
                            if (angular.isArray(result.warnings) && result.warnings.length) {
                                for (var msg of result.warnings) this.uiAlertsService.addWarning(msg);
                            } else {
                                let message = this.vm.package.packageType === documentPackages.PackageType.StandAlone
                                    ? "Stand-alone document created successfully."
                                    : "Package created successfully.";
                                this.uiAlertsService.success(message);
                            }
                        } else {
                            for (var i = 0; i < result.errors.length; i++) {
                                this.uiAlertsService.createErrorAlert(result.errors[i]);
                            }
                            return savePromise;
                        }
                    });
                    savePromise.catch((err) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    savePromise.finally(() => {
                        this.vm.loading = false;
                    });
                    return savePromise;
                }
            }

            private newStandAlonePackage() {
                // Not using ui.router because this page is under a ui view 
                this.$window.location.href = "/em/Administration/DocumentManagement/DocumentPackageDetails/#/DocumentPackageDetail/TemplateDetail?packageType=" + documentPackages.PackageType.StandAlone;
            }

            private deleteStandAlonePackage() {
                this.vm.loading = true;
                this.documentPackageService.deletePackage(this.vm.package.id)
                    .then(results => {
                        this.uiAlertsService.success("Stand-alone document deleted successfully.");
                    })
                    .catch(err => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    })
                    .finally(() => {
                        this.vm.loading = false;
                        this.$window.location.href = '/em/Administration/DocumentManagement/Index#/DocumentLibrary';
                    })
            }

            private saveAndExit(isExit: boolean) {
                this.saveChanges().then((result) => {
                    if (result.successful) {
                        if (isExit) {
                            this.exit();
                        } else if (this.existingPackage == null && result.createdIds.length > 0) {
                            this.redirect(result.createdIds[0]);
                        }
                    }
                });
            }

            private exit() {
                //go back to list page
                if (this.existingPackage?.packageType == documentPackages.PackageType.StandAlone ||
                    (this.vm.package !== null && this.vm.package.packageType !== null && this.vm.package.packageType === "StandAlone")) {
                    this.$window.location.href = '/em/Administration/DocumentManagement/Index#/DocumentLibrary';
                }
                else {
                    this.$window.location.href = '/em/Administration/DocumentManagement/Index#/DocumentPackages';
                }
            }

            public isDownloading(doc: IDocument) {
                return this.downloadingIds.indexOf(doc.id) > -1;
            }

            public isViewing(doc: IDocument) {
                return this.viewingIds.indexOf(doc.id) > -1;
            }

            private download(doc: IDocument) {
                if (doc.id) {
                    if (!this.isDownloading(doc)) {
                        this.downloadingIds.push(doc.id);
                        this.documentEnvelopeService.getDocumentsContent([doc.id])
                            .then(d => this.downloadFileSvc.downloadFile(d.data, d.headers["content-disposition"].split("=").splice(-1)[0], d.headers["content-type"]))
                            .catch(x => this.uiAlertsService.danger("Error retrieving document."))
                            .finally(() => this.removeItemFromArray(this.downloadingIds, doc.id));
                    }
                } else {
                    this.downloadFileSvc.downloadFile(doc.fileData, doc.fileName, doc.contentType);
                }
            }

            private quickView(doc: IDocument) {
                if (doc.id) {
                    if (!this.viewingIds.length) {
                        this.viewingIds.push(doc.id);
                        this.documentEnvelopeService.getDocumentsContent([doc.id])
                            .then(d => {
                                const fileName = d.headers["content-disposition"].split("=").splice(-1)[0].replace(/['"]+/g, "");
                                const contentType = d.headers["content-type"];
                                this.quickViewFileSvc.quickViewFile(d.data, fileName, false, contentType);
                            })
                            .catch(x => this.uiAlertsService.danger("Error retrieving document."))
                            .finally(() => this.removeItemFromArray(this.viewingIds, doc.id));
                    }
                } else {
                    this.quickViewFileSvc.quickViewFile(doc.fileData, doc.fileName, true);
                }
            }

            private removeItemFromArray(array: number[], item: number) {
                const index = array.indexOf(item, 0);
                if (index > -1) {
                    array.splice(index, 1);
                }
            }

            private redirect(packageId: number) {
                //go to package details page
                this.$window.location.pathname = 'em/Administration/DocumentManagement/DocumentPackageDetails/' + packageId;
            }

            public getRecipientIndex(index: number): number {
                return this.vm.package.recipients[index].recipientIndex;
            }

            private getGrantTypeLinkType(grantType: admin.grants.AwardType) {
                switch (grantType) {
                    case admin.grants.AwardType.CSAR:
                    case admin.grants.AwardType.ISO:
                    case admin.grants.AwardType.ISONQSO:
                    case admin.grants.AwardType.NQSO:
                    case admin.grants.AwardType.PNQ:
                    case admin.grants.AwardType.SSAR:
                        return recipients.RecipientLinkType.StockOption;

                    case admin.grants.AwardType.CPSU:
                    case admin.grants.AwardType.CPSUB:
                    case admin.grants.AwardType.CPSUM:
                    case admin.grants.AwardType.CRSU:
                    case admin.grants.AwardType.DSU:
                    case admin.grants.AwardType.PIU:
                    case admin.grants.AwardType.PSS:
                    case admin.grants.AwardType.PSSB:
                    case admin.grants.AwardType.PSSM:
                    case admin.grants.AwardType.PSU:
                    case admin.grants.AwardType.PSUB:
                    case admin.grants.AwardType.PSUM:
                    case admin.grants.AwardType.RS:
                    case admin.grants.AwardType.RSA:
                    case admin.grants.AwardType.RSU:
                    case admin.grants.AwardType.RSP:
                    case admin.grants.AwardType.UKA:
                    case admin.grants.AwardType.UKU:
                    case admin.grants.AwardType.PSA:
                        return recipients.RecipientLinkType.RsAward;

                    // Not sure what these are, and source AwardType.cs
                    // indicates they might be dead.
                    case admin.grants.AwardType.SEC:
                    case admin.grants.AwardType.SAR:
                    case admin.grants.AwardType.OPTIONSARONLY:
                    default:
                        return null;
                }
            };

            public checkSignerAuth(r: admin.documentManagement.recipients.ISigner) {
                let missingPhone = false;
                this.uiAlertsService.clearAlerts();
                if (r.role !== admin.documentManagement.recipients.SignerRole.CarbonCopy &&
                    r.authentication === "SmsTwoFactor" && (r.phone === null || r.phone === undefined)) {
                    missingPhone = true;
                }

                if (missingPhone) {
                    this.uiAlertsService.warning("SMS Two-Factor requires valid cell phone number.");
                }
            };

            private linkToDisabled(): boolean {
                return this.isLoadingLinks
                    || this.vm.loading
                    || this.vm.newPlaceHolderSigner?.links?.length > 0
                    || this.vm.isPackageReleased
                    || this.existingPackage?.totalEnvelopeCount > 0
                    || this.existingPackage?.packageType === documentPackages.PackageType.StandAlone
                    || (this.vm.package?.packageType !== documentPackages.PackageType.Signature
                        && this.vm.package?.packageType !== documentPackages.PackageType.Distribution
                        && this.vm.package?.packageType !== documentPackages.PackageType.StandAlone
                        && this.vm.package?.packageType !== documentPackages.PackageType.CertificateRepresentation);
            }

            private shouldShowLinkDescription(): boolean {
                return this.vm.package.packageType === documentManagement.documentPackages.PackageType.Distribution;
            }

            private getPackageRecipientsView(): admin.documentManagement.recipients.ISigner[] {
                return this.vm.package?.recipients?.filter(x => x.dynamicType != recipients.RecipientDynamicType.LinkedNone);
            }

            private shouldShowSignatureDescription(): boolean {
                if (this.vm.package.packageType === documentPackages.PackageType.GrantAcceptance ||
                    this.vm.package.packageType === documentPackages.PackageType.SeedCapitalAcceptance) return true;
                if (this.vm.package.packageType === documentPackages.PackageType.Signature) {
                    const placeHolderSigner = this.vm.package.recipients.filter(
                        x => x.type === recipients.SignerSource.Dynamic
                            && x.dynamicType !== recipients.RecipientDynamicType.LinkedBeneficiary)[0];
                    if (placeHolderSigner === null || placeHolderSigner === undefined) return false;
                    if (placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedDistributionGroups ||
                        placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedEquityHolders ||
                        placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedGrantPackageCodes ||
                        placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedGrants ||
                        placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedPlans ||
                        placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedTransactions) return true;
                }
                return false;
            }

            private getSignatureDescriptionMessage(): string {
                if (this.vm.package.packageType === documentPackages.PackageType.ExerciseAgreement) return null;

                const placeHolderSigner = this.vm.package.recipients.filter(
                    x => x.type === recipients.SignerSource.Dynamic
                        && x.dynamicType !== recipients.RecipientDynamicType.LinkedBeneficiary)[0];

                if (!placeHolderSigner) return null;

                if (placeHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedDistributionGroups) {
                    return "Upon release, one envelope will be created for each member of the distribution group. Additional signer(s) will receive each envelope."
                } else {
                    const dynamicSignerFirstName = this.getDynamicSignerFirstName(this.vm.package.packageType, placeHolderSigner.dynamicType);
                    if (!dynamicSignerFirstName) return null;
                    return "Upon release, one envelope will be created for each " + dynamicSignerFirstName + ". Additional signer(s) will receive each envelope."
                }
            }

            private getDynamicSignerFirstName(packageType: documentPackages.PackageType, dynamicType: recipients.RecipientDynamicType): string {
                if (packageType === documentPackages.PackageType.ExerciseAgreement) return this.exerciseParticipantSignerFirstName;
                if (packageType === documentPackages.PackageType.GrantAcceptance
                    || packageType === documentPackages.PackageType.SeedCapitalAcceptance) return this.grantParticipantSignerFirstName;
                if (packageType === documentPackages.PackageType.Signature) {
                    if (dynamicType === recipients.RecipientDynamicType.LinkedEquityHolders) return this.participantSignerFirstName;
                    if (dynamicType === recipients.RecipientDynamicType.LinkedTransactions) return this.transactionParticipantSignerFirstName;
                    if (dynamicType === recipients.RecipientDynamicType.LinkedGrantPackageCodes ||
                        dynamicType === recipients.RecipientDynamicType.LinkedGrants ||
                        dynamicType === recipients.RecipientDynamicType.LinkedPlans) return this.grantParticipantSignerFirstName;
                }
                return null;
            }

            private getBeneficiaryFirstName(dynamicType: recipients.RecipientDynamicType, lookupValue: string) {
                const name = this.getDynamicSignerFirstName(this.vm.package.packageType, dynamicType);
                return `${lookupValue} of ${name}`;
            }
        }

        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailTemplateController", DocumentPackageDetailTemplateController);
    })();
}
