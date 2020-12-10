namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailTemplateController", [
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
            ($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter, $uibModal, recipientsEnumDetailProvider, $window, $localStorage, docpackagesEnumDetailProvider, setActions,
                existingPackage, $q, documentPackageService, uiGridConstants, $stateParams, documentEnvelopeService, downloadFileSvc, quickViewFileSvc) =>
                new DocumentPackageDetailTemplateController($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter, $uibModal, recipientsEnumDetailProvider, $window, $localStorage,
                    docpackagesEnumDetailProvider, setActions, existingPackage, $q, documentPackageService, uiGridConstants, $stateParams, documentEnvelopeService, downloadFileSvc, quickViewFileSvc)
        ]);

        class DocumentPackageDetailTemplateController implements ng.IController {

            vm: {
                acceptedTypes: string[],
                mergeTypes: string[],
                hasSigners: boolean, // TODO: Review if this is still needed
                package: documentPackages.IPackageDetailDto,
                documentsSection: any,
                signatureWorkflowSection: { open: boolean, show: boolean },
                documentLinkingSection: any,
                documentsSortableOptions: any,
                dropindex: number,
                signersSortableOptions: any,
                newSigner: admin.documentManagement.recipients.ISigner,
                newPlaceHolderSigner: recipients.ISigner,
                newPackageForm: ng.IFormController,
                actionList: uic.types.ICallbackAction[],
                attachmentType: admin.documentManagement.recipients.AttachmentType,
                title: string,
                categoryOptions: any,
                participantListGridOptions: uic.types.ISimpleListPageVIewModel<any>,
                grantListGridOptions: uic.types.ISimpleListPageVIewModel<any>,
                planListGridOptions: uic.types.ISimpleListPageVIewModel<any>,
                grantPackageCodeGridOptions: uic.types.ISimpleListPageVIewModel<any>,
                securityListGridOptions: uic.types.ISimpleListPageVIewModel<any>,
                transactionsListGridOptions: uic.types.ISimpleListPageVIewModel<recipients.ILink>,
                securityIssueListGridOptions: uic.types.ISimpleListPageVIewModel<any>,
                linkDescriptionMessage: string,

                selectedRows: recipients.ILink[],
                loading: boolean,
                isPackageReleased: boolean,
                packageLinkTypes: { [key: string]: IEnumDetail<admin.documentManagement.recipients.AttachmentType>[] }
            }
            selection: {
                packageTypeSelectedOption: documentPackages.PackageType,
            }
            actions: {
                deleteDocument: (file: IDocument) => void,
                deleteSigner: (singer: admin.documentManagement.recipients.ISigner) => void,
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
                returnPlaceHolderSigner: (fName: string, packageLinkType: admin.documentManagement.recipients.RecipientDynamicType) => admin.documentManagement.recipients.ISigner,
                onHasAttachmentsChanged: () => void,
                deleteSelectedRows: () => void,
                clearLinks: () => void,
                download: (doc: IDocument) => void,
                quickView: (doc: IDocument) => void,
                changeLinkType: (linkType: admin.documentManagement.recipients.AttachmentType) => void;
                linkToDisabled: () => boolean;
            }

            constructor(private $scope: any,
                private $state: ng.ui.IStateService,
                private docMgmtSvc: IDocumentManagementService,
                private $confirm: any,
                private uiAlertsService: IUiAlertsService,
                private validationService: any,
                private $filter: ng.IFilterService,
                private $uibModal: ng.ui.bootstrap.IModalService,
                private recipientsEnumDetailProvider: admin.documentManagement.recipients.IEnumDetailsProvider,
                private $window: ng.IWindowService,
                private $localStorage: LocalStorageService,
                // docpackagesEnumDetailProvider is used by html
                private docpackagesEnumDetailProvider: documentPackages.IEnumDetailsProvider,
                setActions: (actions: uic.types.ICallbackAction[]) => void,
                private existingPackage: documentPackages.IPackageDto,
                private $q: ng.IQService,
                private documentPackageService: documentPackages.IDocumentPackageService,
                uiGridConstants: IUIGridConstants,
                private $stateParams: { packageType: documentPackages.PackageType },
                private documentEnvelopeService: documentEnvelopes.IDocumentEnvelopeService,
                private downloadFileSvc: util.interfaces.IDownloadService,
                private quickViewFileSvc: util.interfaces.IQuickViewService) {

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
                };

                this.selection = {
                    packageTypeSelectedOption: $stateParams.packageType ? $stateParams.packageType : admin.documentManagement.documentPackages.PackageType.Distribution,
                };

                this.vm = {
                    linkDescriptionMessage: null,
                    acceptedTypes: ["htm", "html", "doc", "docx", "pdf", "HTM", "HTML", "DOC", "DOCX", "PDF"],
                    mergeTypes: ["htm", "html", "doc", "docx", "HTM", "HTML", "DOC", "DOCX"],
                    hasSigners: $stateParams.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone,

                    package: this.returnPristinePackage(this.selection.packageTypeSelectedOption, true),
                    documentsSection: {},
                    signatureWorkflowSection: { open: false, show: $stateParams?.packageType !== undefined && $stateParams?.packageType !== null && $stateParams?.packageType !== documentPackages.PackageType.Distribution },
                    documentLinkingSection: {},
                    documentsSortableOptions: {
                        handle: '.documentManagement-myHandle',
                        update: (e, ui) => {
                            if (this.vm.isPackageReleased) {
                                ui.item.sortable.cancel();
                            }
                        }
                    },
                    dropindex: 0,
                    signersSortableOptions: {
                        handle: '.documentManagement-myHandle',
                        update: (e, ui) => {
                            let dropindex = ui.item.sortable.dropindex;
                            if (this.vm.isPackageReleased) {
                                ui.item.sortable.cancel();
                            }
                            if (this.vm.package.recipients[dropindex].role === admin.documentManagement.recipients.SignerRole.CarbonCopy) {
                                ui.item.sortable.cancel();
                            }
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
                            disabled: false
                        },
                        {
                            displayName: "SAVE & EXIT",
                            action: this.saveAndExit.bind(this, true),
                            disabled: false
                        },
                        {
                            displayName: "EXIT WITHOUT SAVING",
                            action: this.exit.bind(this),
                            disabled: false
                        }
                    ],
                    attachmentType: admin.documentManagement.recipients.AttachmentType.PublicToPortalUsers,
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
                            { field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('equityHolder').chain('displayName').name, displayName: 'NAME', enableColumnMenu: false },
                            { field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('equityHolder').chain('equityHolderCode').name, displayName: 'PARTICIPANT ID', enableColumnMenu: false },
                            { field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('grantNumber').name, displayName: 'GRANT NUMBER', enableColumnMenu: false },
                            { field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('awardType').name, displayName: 'GRANT TYPE', enableColumnMenu: false },
                            {
                                field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('grantDate').name, displayName: 'GRANT DATE', type: 'date', cellFilter: 'date:"MM/dd/yyyy"',
                                enableColumnMenu: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                            {
                                field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('sharesGranted').name, displayName: 'SHARES GRANTED', cellFilter: formatShareNumber,
                                cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', enableColumnMenu: false
                            },
                            { field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('transactionType').name, minWidth: 200, displayName: 'EVENT TYPE', enableColumnMenu: false },
                            { field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('exerciseStatus').name, displayName: 'EVENT STATUS', enableColumnMenu: false },
                            {
                                field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('eventDate').name, displayName: 'EVENT DATE', cellFilter: 'date:"MM/dd/yyyy"',
                                enableColumnMenu: false, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                            {
                                field: nameOfChain(this.vm).prop('transactionsListGridOptions').prop('data').prop(0).prop('transaction').chain('eventShares').name, displayName: 'EVENT SHARES', cellFilter: formatShareNumber,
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
                        ],
                        [documentPackages.PackageType.GrantAcceptance]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                        ],
                        [documentPackages.PackageType.SeedCapitalAcceptance]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                        ],
                        [documentPackages.PackageType.Signature]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.EquityHolder],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Grants],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Plans],
                            //recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.SeedCapital],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Transactions],
                        ],
                        [documentPackages.PackageType.StandAlone]: [
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.EquityHolder],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Grants],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Securities],
                            recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Transactions],
                        ],
                    },
                }

                this.vm.documentsSection.open = true;
                this.vm.signatureWorkflowSection.open = true;
                this.vm.documentLinkingSection.open = true;

                this.$scope.$on('docsUploaded', (event, files: IFile[]) => {
                    this.uiAlertsService.clearAlerts();
                    var documentsAggregateSize = 0;
                    var exceededLimitAlert = false;
                    var mergeTypesAlert = false;
                    var invalidFileAlert = false;
                    angular.forEach(this.vm.package.documents, (value, key) => {
                        documentsAggregateSize = documentsAggregateSize + value.contentLength;
                    });
                    for (var i = 0; i < files.length; i++) {
                        let extension = files[i].name.split('.').pop();
                        if (this.vm.acceptedTypes.indexOf(extension) >= 0) {
                            let newFile: IDocument = { fileName: files[i].name, name: "", categoryId: null, fileData: files[i], useMergeTags: true, documentIndex: 0, contentLength: files[i].size, contentType: files[i].type };
                            if (this.vm.mergeTypes.indexOf(extension) < 0) {
                                newFile.useMergeTags = false;
                                mergeTypesAlert = true;
                            }
                            documentsAggregateSize = documentsAggregateSize + newFile.contentLength;
                            //restricting to 20MB i.e. 20000000 in KB
                            if (documentsAggregateSize <= 20000000) {
                                this.vm.package.documents.push(newFile);
                            } else {
                                exceededLimitAlert = true;
                                documentsAggregateSize = documentsAggregateSize - newFile.contentLength;
                            }
                        }
                        else {
                            invalidFileAlert = true;
                        }
                    }
                    if (exceededLimitAlert) {
                        this.uiAlertsService.createErrorAlert("Total size of all document templates may not exceed 20 megabytes (MB)");
                    }
                    if (mergeTypesAlert) {
                        this.uiAlertsService.addNewAlert({
                            type: "warning",
                            message: "doc, docx, html, htm only are merge types."
                        });
                    }
                    if (invalidFileAlert) {
                        this.uiAlertsService.addNewAlert({
                            type: "warning",
                            message: "Some files were not accepted. Allowed file types: doc, docx, html, htm, pdf files."
                        });
                    }
                    $scope.$apply();
                });

                let optionsPromise = this.docMgmtSvc.getDocumentOptionDefaults();
                optionsPromise.then((result) => {
                    this.vm.categoryOptions = result.data.categories;
                });

                if (existingPackage === null) {
                    setActions(this.vm.actionList);
                    if ($stateParams?.packageType && $stateParams.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone) {
                        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGEDETAILS.DOCUMENTPACKAGEDETAIL.TEMPLATEDETAILSTANDALONE");
                    }
                    this.vm.loading = false;
                }
                else {
                    let packagePromise = docMgmtSvc.getPackageTemplate(existingPackage.id)
                        .then(p => this.vm.package = p.data);

                    let packageSummaryPromise = documentPackageService.getPackageSummary(existingPackage.id)
                        .then(r => this.existingPackage = r.data);

                    $q.all([packagePromise, packageSummaryPromise])
                        .finally(() => {
                            this.initiateExistingPackage();
                            this.vm.signatureWorkflowSection.show = this.vm.package.packageType !== admin.documentManagement.documentPackages.PackageType.Distribution;
                            if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone) {
                                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGEDETAILS.DOCUMENTPACKAGEDETAIL.TEMPLATEDETAILSTANDALONE");
                            }
                            setActions(this.vm.actionList);
                        });
                }
            }

            private initiateExistingPackage() {
                this.selection.packageTypeSelectedOption = this.vm.package.packageType;
                this.vm.isPackageReleased = this.existingPackage.status === admin.documentManagement.documentPackages.PackageStatus.Released;
                delete this.recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Securities];

                if (this.vm.package.recipients.length > 0) {
                    this.vm.package.setSigningOrder = false;
                    angular.forEach(this.vm.package.recipients, (value, key) => {
                        if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.Signature) {
                            value.isDistributionGroupSigner = false;
                            value.isParticipantContact = false;
                            value.isPlaceHolderSigner = false;
                        }
                        if (value.signOrder !== 1) {
                            this.vm.package.setSigningOrder = true;
                        }
                    });
                }

                if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.StandAlone) {
                    this.vm.actionList = [
                        {
                            displayName: "NEW DOCUMENT",
                            action: this.newStandAlonePackage.bind(this),
                            disabled: false
                        },
                        {
                            displayName: "DELETE DOCUMENT",
                            action: this.deleteStandAlonePackage.bind(this),
                            disabled: false
                        },
                        {
                            displayName: "EXIT",
                            action: this.exit.bind(this),
                            disabled: false
                        }
                    ]
                }

                if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.Signature) {
                    this.vm.hasSigners = true;
                    if (this.vm.package.recipients.length > 0) {
                        let distributionGroupSigner = this.vm.package.recipients.filter(r => r.type === recipients.SignerSource.Dynamic && r.dynamicType === admin.documentManagement.recipients.RecipientDynamicType.LinkedDistributionGroups)[0];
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

                if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.GrantAcceptance && this.vm.package.recipients.length > 0) {
                    this.vm.hasSigners = true;
                    this.vm.package.recipients.forEach(r => {
                        r.isParticipantContact = r.isEquityHolder;
                    });
                } else if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement && this.vm.package.recipients.length > 0) {
                    this.vm.hasSigners = true;
                } else if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.CertificateRepresentation) {
                    this.vm.hasSigners = false;
                    this.recipientsEnumDetailProvider.AttachmentTypeLookup[admin.documentManagement.recipients.AttachmentType.Securities] = {
                        description: "Securities",
                        enum: admin.documentManagement.recipients.AttachmentType.Securities
                    }
                    this.vm.attachmentType = recipients.AttachmentType.Securities;
                } else if (this.vm.package.packageType === admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance) {
                    this.vm.hasSigners = true;
                    this.vm.package.recipients.forEach(r => {
                        r.isParticipantContact = r.isEquityHolder;
                    });
                }

                this.vm.newPlaceHolderSigner = this.vm.package.recipients.filter(r => r.type === recipients.SignerSource.Dynamic && r.dynamicType !== admin.documentManagement.recipients.RecipientDynamicType.LinkedDistributionGroups)[0];
                if (this.vm.newPlaceHolderSigner) {
                    this.vm.newPlaceHolderSigner.isPlaceHolderSigner = true;
                    this.vm.newPlaceHolderSigner.isDistributionGroupSigner = false;
                    this.vm.newPlaceHolderSigner.isParticipantContact = false;
                    if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedEquityHolders) {
                        this.docMgmtSvc.getLinkedEquityHolders(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.participantListGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.EquityHolder));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedGrants) {
                        this.docMgmtSvc.getLinkedGrants(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.grantListGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.Grants));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedPlans) {
                        this.docMgmtSvc.getLinkedPlans(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.planListGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.Plans));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedGrantPackageCodes) {
                        this.docMgmtSvc.getLinkedGrantPackageCodes(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.grantPackageCodeGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.GrantAcceptanceCode));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedSecurities) {
                        this.docMgmtSvc.getLinkedSecurities(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.securityListGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.Securities));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedTransactions) {
                        this.docMgmtSvc.getLinkedTransactions(this.vm.package.id)
                            .then(p => (this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.transactionsListGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.Transactions));
                    }
                    else if (this.vm.newPlaceHolderSigner.dynamicType === recipients.RecipientDynamicType.LinkedSecurityIssues) {
                        this.docMgmtSvc.getLinkedSecurityIssues(this.vm.package.id)
                            .then(p => (
                                p.data.forEach(row => {
                                    if (row.securityIssue.issueType === "Purchase") {
                                        row.securityIssue.certificateNumber = "Treasury";
                                    } else if (row.securityIssue.security.certificatePrefix) {
                                        row.securityIssue.certificateNumber = row.securityIssue.security.certificatePrefix + (angular.isDefined(row.securityIssue.certificateNumber) ? row.securityIssue.certificateNumber : "");
                                    }
                                }),
                                this.vm.newPlaceHolderSigner.links = p.data,
                                this.vm.securityIssueListGridOptions.data = this.vm.newPlaceHolderSigner.links,
                                this.vm.attachmentType = recipients.AttachmentType.SecurityIssues));
                    }
                }

                if (this.vm.package.effectiveDate) {
                    this.vm.package.effectiveDate = new Date(this.vm.package.effectiveDate);
                }

                this.vm.loading = false;
            }

            private deleteDocument(file) {
                this.$confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.vm.package.documents.indexOf(file);
                    if (file.id > 0) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({ type: "info", message: "Deleting select document.." });
                        this.docMgmtSvc.deleteDocument(file.id)
                            .then(result => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({ type: "success", message: "Document deleted successfully" });
                                this.vm.package.documents.splice(index, 1);
                            }).catch(err => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({ type: "danger", message: "Error deleting document" });
                            });
                    }
                    else {
                        this.vm.package.documents.splice(index, 1);
                    }
                });
            }

            private deleteSigner(signer) {
                this.$confirm({ text: 'Deleting this signer cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.vm.package.recipients.indexOf(signer);
                    if (signer.id > 0) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({ type: "info", message: "Deleting selected signer.." });
                        this.docMgmtSvc.deleteRecipient(signer.id, false)
                            .then(result => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({ type: "success", message: "Signer deleted successfully" });
                                this.vm.package.recipients.splice(index, 1);
                                this.updateRecipientsIndex();
                            }).catch(err => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({ type: "danger", message: "Error deleting signer" });
                            });
                    }
                    else {
                        this.vm.package.recipients.splice(index, 1);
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
                    this.vm.newPlaceHolderSigner = this.returnPlaceHolderSigner("GRANT PARTICIPANT SIGNER", admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes);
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

                    this.vm.newPlaceHolderSigner = {
                        firstName: "EXERCISE PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: dynamicType,
                        links: [],
                        recipientIndex: 0
                    };
                    this.vm.package.recipients.unshift(this.vm.newPlaceHolderSigner);
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.Signature) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = true;
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.Distribution) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = false;
                }
                else if (packageTypeSelectedOption == admin.documentManagement.documentPackages.PackageType.CertificateRepresentation) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = false;
                    this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.Securities;
                }
                else if (packageTypeSelectedOption === admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance) {
                    this.vm.package = this.returnPristinePackage(packageTypeSelectedOption, false);
                    this.vm.hasSigners = true;
                    this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode;
                    this.vm.newPlaceHolderSigner = this.returnPlaceHolderSigner("GRANT PARTICIPANT SIGNER", admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes);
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
                let packageType = this.vm.package.packageType;
                var modalInstance = this.$uibModal.open({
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
                            angular.forEach(result.participantSigners, (value, key) => {
                                let addressPromise = this.docMgmtSvc.getParticipantAddress(value.id, new Date(), 'residential');
                                addressPromise.then((addressResult) => {
                                    this.vm.newSigner = {
                                        firstName: value.firstName,
                                        lastName: value.lastName,
                                        role: admin.documentManagement.recipients.SignerRole.Signer,
                                        signOrder: null,
                                        isPlaceHolderSigner: false,
                                        isDistributionGroupSigner: false,
                                        isParticipantContact: false,
                                        isEquityHolder: false,
                                        authentication: admin.documentManagement.recipients.AuthenticationType.Portal,
                                        phone: addressResult.cellPhone,
                                        email: value.emailAddress,
                                        type: result.source,
                                        entityId: value.id,
                                        dynamicType: null,
                                        links: null,
                                        recipientIndex: 0
                                    };
                                    this.actions.assignNewSignerSigningOrder();
                                    this.vm.package.recipients.push(this.vm.newSigner);
                                    this.updateRecipientsIndex();
                                });
                            });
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
                                    isEquityHolder: value.equityHolderId ? true : false,
                                    authentication: this.recipientsEnumDetailProvider.AuthenticationLookup[value.authType].enum,
                                    phone: value.phone,
                                    email: value.email,
                                    type: result.source,
                                    entityId: value.id,
                                    dynamicType: null,
                                    links: null,
                                    recipientIndex: 0
                                };
                                this.actions.assignNewSignerSigningOrder();
                                this.vm.package.recipients.push(this.vm.newSigner);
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
                                this.uiAlertsService.addNewAlert({
                                    type: "warning",
                                    message: "Only one distribution group can be in the signature workflow."
                                });
                                return;
                            } else if (alreadyHasDynamic) {
                                this.uiAlertsService.addNewAlert({
                                    type: "warning",
                                    message: "Contact Distribution Group may not be used on a Linked package"
                                });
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
                            };
                            this.actions.assignNewSignerSigningOrder();
                            this.vm.package.recipients.push(this.vm.newSigner);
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
                                isEquityHolder: false,
                                authentication: this.recipientsEnumDetailProvider.AuthenticationLookup[result.newContact.authType].enum,
                                phone: result.newContact.phone,
                                email: result.newContact.email,
                                type: admin.documentManagement.recipients.SignerSource.CompanyContact,
                                entityId: result.newContact.id,
                                dynamicType: null,
                                links: null,
                                recipientIndex: 0
                            };
                            this.actions.assignNewSignerSigningOrder();
                            this.vm.package.recipients.push(this.vm.newSigner);
                        }
                        this.updateRecipientsIndex();
                    }
                });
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
                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.participantListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });
            }

            private addGrantLinkModal(maxCount: number) {
                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.grantListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });
            }

            private addPlanLinkModal() {

                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.planListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

            }

            private addGrantPackageCodeModal() {

                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.grantPackageCodeGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });

            }

            private addSecurityLinkModal() {
                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.securityListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });
            }

            private addSecurityIssueLinkModal() {
                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.securityIssueListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });
            }

            private addTransactionsLinkModal() {

                var modalInstance = this.$uibModal.open({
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
                            }
                        });
                        this.vm.transactionsListGridOptions.data = this.vm.newPlaceHolderSigner.links;
                        this.updateRecipientsIndex();
                    }
                });
            }

            private changeLinkType(linkType: admin.documentManagement.recipients.AttachmentType) {
                this.vm.linkDescriptionMessage = null;
                if (linkType == admin.documentManagement.recipients.AttachmentType.EquityHolder) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedEquityHolders,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedGrantPackageCodes,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.Grants) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedGrants,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.Plans) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedPlans,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.PublicToPortalUsers) {
                    this.vm.newPlaceHolderSigner = null;
                    this.vm.linkDescriptionMessage = "Document(s) will visible to all participant portal users";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.Securities) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedSecurities,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.SecurityIssues) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedSecurityIssues,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.SeedCapital) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "GRANT PARTICIPANT SIGNER",
                        lastName: "",
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: admin.documentManagement.recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: admin.documentManagement.recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else if (linkType == admin.documentManagement.recipients.AttachmentType.Transactions) {
                    this.vm.newPlaceHolderSigner = {
                        firstName: "PARTICIPANT SIGNER",
                        lastName: null,
                        role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                        signOrder: 1,
                        isPlaceHolderSigner: true,
                        isDistributionGroupSigner: false,
                        isParticipantContact: false,
                        isEquityHolder: false,
                        authentication: recipients.AuthenticationType.Portal,
                        phone: null,
                        email: null,
                        type: recipients.SignerSource.Dynamic,
                        entityId: null,
                        dynamicType: recipients.RecipientDynamicType.LinkedTransactions,
                        links: [],
                        recipientIndex: 1
                    };
                    this.vm.linkDescriptionMessage = "Document(s) will be visible to each linked participant";
                }
                else {
                    this.vm.newPlaceHolderSigner = null;
                    this.vm.linkDescriptionMessage = "Document(s) will not be visible on the participant portal";
                }

                this.vm.package.recipients = this.vm.package.recipients.filter(x => x.type !== recipients.SignerSource.Dynamic);
                if (this.vm.newPlaceHolderSigner) {
                    this.vm.package.recipients.unshift(this.vm.newPlaceHolderSigner);
                }
            }

            private addLinks() {
                this.uiAlertsService.clearAlerts();
                let maxCount = this.vm.package.packageType === documentPackages.PackageType.StandAlone ? 1 : null;
                if (this.vm.attachmentType == admin.documentManagement.recipients.AttachmentType.EquityHolder) {
                    this.addEquityHolderDocumentLinkModal(maxCount);
                }
                else if (this.vm.attachmentType == admin.documentManagement.recipients.AttachmentType.Grants) {
                    this.addGrantLinkModal(maxCount);
                }
                else if (this.vm.attachmentType == admin.documentManagement.recipients.AttachmentType.Plans) {
                    this.addPlanLinkModal();
                }
                else if (this.vm.attachmentType == admin.documentManagement.recipients.AttachmentType.GrantAcceptanceCode) {
                    this.addGrantPackageCodeModal();
                }
                else if (this.vm.attachmentType == admin.documentManagement.recipients.AttachmentType.Securities) {
                    this.addSecurityLinkModal();
                }
                else if (this.vm.attachmentType === admin.documentManagement.recipients.AttachmentType.Transactions) {
                    this.addTransactionsLinkModal();
                }
                else if (this.vm.attachmentType == admin.documentManagement.recipients.AttachmentType.SecurityIssues) {
                    this.addSecurityIssueLinkModal();
                }
            }

            private deleteSelectedRows() {
                var confirmStr = " Document Link(s) will be deleted. Continue?";
                var infoStr = "Deleting selected document link(s)...";
                var alertStr = "Sucessfully deleted selected document link(s)";
                var deleteIds = [];
                var accepted = false;
                var confirmResult = this.$confirm({
                    text: this.vm.selectedRows.length + confirmStr
                },
                    {
                        size: "sm"
                    })
                    .then(() => {
                        accepted = true;
                    });
                confirmResult.finally(() => {
                    if (accepted) {
                        let alert: IAlert = {
                            type: "info",
                            message: infoStr
                        };
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert(alert);
                        angular.forEach(this.vm.selectedRows, (value, key) => {
                            var index = this.vm.newPlaceHolderSigner.links.indexOf(value);
                            if (index >= 0) {
                                if (value.id > 0) {
                                    deleteIds.push(value.id);
                                }
                                this.vm.newPlaceHolderSigner.links.splice(index, 1);
                            }
                        });
                        if (this.vm.newPlaceHolderSigner.links && this.vm.newPlaceHolderSigner.links.length === 0) {
                            var placeHolderSigner = this.vm.package.recipients.filter(e => e.isPlaceHolderSigner === true)[0];
                            if (placeHolderSigner && this.vm.package.packageType !== admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance) {
                                var index = this.vm.package.recipients.indexOf(placeHolderSigner);
                                if (this.vm.package.recipients[index].id) {
                                    this.docMgmtSvc.deleteRecipient(this.vm.package.recipients[index].id, false)
                                        .catch(err => {
                                            this.uiAlertsService.clearAlerts();
                                            this.uiAlertsService.addNewAlert({ type: "danger", message: "Error deleting placeholder signer" });
                                        });
                                }
                                this.vm.package.recipients.splice(index, 1);
                                this.updateRecipientsIndex();
                            }
                        }

                        if (deleteIds.length > 0) {
                            this.docMgmtSvc.deleteLinks(deleteIds, false)
                                .then(result => {
                                    this.uiAlertsService.clearAlerts();
                                    this.uiAlertsService.addNewAlert({
                                        type: "success",
                                        message: alertStr
                                    });
                                })
                                .catch(error => {
                                    this.uiAlertsService.clearAlerts();
                                    this.uiAlertsService.addNewAlert({
                                        type: "danger",
                                        message: "Error deleting links"
                                    });
                                });
                        } else {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.addNewAlert({
                                type: "success",
                                message: alertStr
                            });
                        }
                    }
                });
            }

            private returnPlaceHolderSigner(fName: string, recipientLinkType: admin.documentManagement.recipients.RecipientDynamicType) {
                return this.vm.newSigner = {
                    firstName: fName,
                    lastName: "",
                    role: this.vm.hasSigners ? admin.documentManagement.recipients.SignerRole.Signer : admin.documentManagement.recipients.SignerRole.CarbonCopy,
                    signOrder: 1,
                    isPlaceHolderSigner: true,
                    isDistributionGroupSigner: false,
                    isParticipantContact: false,
                    isEquityHolder: false,
                    authentication: admin.documentManagement.recipients.AuthenticationType.Portal,
                    phone: null,
                    email: null,
                    type: admin.documentManagement.recipients.SignerSource.Dynamic,
                    entityId: null,
                    dynamicType: recipientLinkType,
                    links: [],
                    recipientIndex: 0
                };
            }

            private onHasAttachmentsChanged() {
                this.uiAlertsService.clearAlerts();
                if (this.vm.newPlaceHolderSigner.links && this.vm.newPlaceHolderSigner.links.length > 0) {
                    let changeAccepted = false;
                    var confirmResult = this.$confirm({ text: 'Remove all links?' }, { size: 'sm' }).then(() => {
                        changeAccepted = true;
                        var deleteAll = true;
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({ type: "info", message: "Deleting all attachments" });
                        this.docMgmtSvc.deleteLinks([this.vm.package.id], deleteAll)
                            .then(result => {
                                this.uiAlertsService.clearAlerts();
                                this.clearLinks();
                                this.uiAlertsService.addNewAlert({ type: "success", message: "Attachments removed successfully" });
                            }).catch(err => {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({ type: "danger", message: "Error removing attachments" });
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
            }

            private packageHasChange(): boolean {
                if (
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
                this.vm.package.recipients.filter(x => x.role !== admin.documentManagement.recipients.SignerRole.CarbonCopy)
                    .sort((a, b) => { return a.signOrder - b.signOrder; })
                    .forEach(r => {
                        r.recipientIndex = indexValue++;
                        maxSignOrder = r.signOrder;
                    });
                this.vm.package.recipients.filter(x => x.role === admin.documentManagement.recipients.SignerRole.CarbonCopy)
                    .forEach(r => {
                        r.recipientIndex = indexValue++;
                        r.signOrder = ++maxSignOrder;
                    });
                this.vm.package.recipients = this.vm.package.recipients.sort((a, b) => { return a.signOrder - b.signOrder; });
            }

            private saveChanges() {
                this.actions.adjustOrdinalsBeforeSave();
                var activeForm = this.vm.newPackageForm;
                if (activeForm.$invalid) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                    this.validationService.setFormDirty(activeForm);
                }
                else {
                    if (this.vm.package.id !== null && this.vm.package.id !== 0) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavingAlert();
                        var updatePromise = this.docMgmtSvc.updatePackage(this.existingPackage.id, this.vm.package);
                        updatePromise.then((result) => {
                            if (result.successful) {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({
                                    type: "success",
                                    message: "Package updated successfully."
                                });

                                this.vm.loading = true;

                                let packagePromise = this.docMgmtSvc.getPackageTemplate(result.createdIds[0])
                                    .then(p => this.vm.package = p.data);

                                let summaryPromise = this.documentPackageService.getPackageSummary(result.createdIds[0])
                                    .then(d => this.existingPackage = d.data);

                                this.$q.all([packagePromise, summaryPromise])
                                    .finally(() => {
                                        this.vm.loading = false;
                                        this.initiateExistingPackage();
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
                            activeForm.$setPristine();
                        });
                        return updatePromise;
                    }
                    else {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavingAlert();
                        var savePromise = this.docMgmtSvc.createPackage(0, this.vm.package);
                        savePromise.then((result) => {
                            if (result.successful) {
                                this.uiAlertsService.clearAlerts();
                                this.uiAlertsService.addNewAlert({
                                    type: "success",
                                    message: "Package created successfully."
                                });
                            } else {
                                this.uiAlertsService.clearAlerts();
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
                            activeForm.$setPristine();
                        });
                        return savePromise;
                    }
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
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "success",
                            message: "Package deleted successfully."
                        });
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

            private download(doc: IDocument) {
                if (doc.id) {
                    this.documentEnvelopeService.getDocumentsContent([doc.id])
                        .then(d => this.downloadFileSvc.downloadFile(d.data, d.headers["content-disposition"].split("=").splice(-1)[0], d.headers["content-type"]));
                } else {
                    this.downloadFileSvc.downloadFile(doc.fileData, doc.fileName, doc.contentType);
                }
            }

            private quickView(doc: IDocument) {
                if (doc.id) {
                    this.documentEnvelopeService.getDocumentsContent([doc.id])
                        .then(d => {
                            let fileName = d.headers["content-disposition"].split("=").splice(-1)[0].replace(/['"]+/g, "");
                            this.quickViewFileSvc.quickViewFile(d.data, fileName);
                        });
                } else {
                    this.quickViewFileSvc.quickViewFile(doc.fileData, doc.fileName, true);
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
                    this.uiAlertsService.addNewAlert({
                        type: "warning",
                        message: "SMS Two-Factor requires valid cell phone number."
                    });
                }
            };

            private linkToDisabled(): boolean {
                console.dir(this.vm?.newPlaceHolderSigner?.links?.length);
                return this.vm?.newPlaceHolderSigner?.links?.length > 0 ||
                    (this.vm.package.packageType !== documentManagement.documentPackages.PackageType.Signature &&
                        this.vm.package.packageType !== documentManagement.documentPackages.PackageType.Distribution &&
                        this.vm.package.packageType !== documentManagement.documentPackages.PackageType.StandAlone &&
                        this.vm.package.packageType !== documentManagement.documentPackages.PackageType.CertificateRepresentation) ||
                    this.vm.isPackageReleased;
            }
        }
    })();
}

