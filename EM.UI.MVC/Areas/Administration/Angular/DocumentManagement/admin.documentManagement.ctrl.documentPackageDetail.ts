namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailController", [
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
            ($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter, $uibModal, enumDetailProvider,$window, $localStorage,) =>
                new DocumentPackageDetailController($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter, $uibModal, enumDetailProvider, $window, $localStorage)
        ]);

        class DocumentPackageDetailController implements ng.IController {

            vm: {
                acceptedTypes: string[],
                acceptedTypesMessage: string,
                mergeTypes: string[],
                mergeTypesMessage: string,
                showAcceptedTypesMessage: boolean,
                showMergeTypesMessage: boolean,
                hasSigners: boolean,
                hasDocumentAttachments: boolean,
                documentLinkingCardTitle: string,
                addLinkDesriptionMessage: string,
                package: IPackage,
                documentsSection: any,
                signatureWorkflowSection: any,
                documentLinkingSection: any,
                documentsSortableOptions: any,
                dropindex: number,
                signersSortableOptions: any,
                newSigner: ISigner,
                newPackageForm: ng.IFormController,
                actionList: settings.company.contacts.ICallbackAction[],
                attachmentType: admin.documentManagement.recipients.AttachmentType
            }
            selection: {
                packageTypeSelectedOption: string,
            }
            actions: {
                deleteDocument: (file: IDocument) => void,
                deleteSigner: (singer: ISigner) => void,
                dockLinkDelete: (docLink: IDocumentLink) => void,
                onPackageTypeChanged: (packageTypeSelectedOption: string, packageTypeSelectedOptionOld: string) => void,
                evaluateSigningOrder: (setSigningOrder: boolean) => void,
                assignNewSignerSigningOrder: () => void,
                autoAssignSigningOrder: () => void,
                orderSigners: () => void,
                saveChanges: () => void,
                cancelChanges: () => void,
                addSignerModal: () => void,
                returnPristinePackage: (packageTypeSelectedOption: string, onInit: boolean) => IPackage,
                addDocLinks: () => void,
                returnPlaceHolderSigner: () => ISigner,
                onHasSignersChanged: () => void,
                onHasAttachmentsChanged: () => void,
            }

            constructor(private $scope: any,
                private $state: any,
                private docMgmtSvc: IDocumentManagementService,
                private $confirm: any,
                private uiAlertsService: any,
                private validationService: any,
                private $filter: any,
                private $uibModal: any,
                private enumDetailProvider: admin.documentManagement.recipients.IEnumDetailsProvider,
                private $window: ng.IWindowService,
                $localStorage: any) {

                uiAlertsService.clearAlerts();

                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                this.actions = {
                    deleteDocument: this.deleteDocument.bind(this),
                    deleteSigner: this.deleteSigner.bind(this),
                    dockLinkDelete: this.dockLinkDelete.bind(this),
                    onPackageTypeChanged: this.onPackageTypeChanged.bind(this),
                    evaluateSigningOrder: this.evaluateSigningOrder.bind(this),
                    assignNewSignerSigningOrder: this.assignNewSignerSigningOrder.bind(this),
                    autoAssignSigningOrder: this.autoAssignSigningOrder.bind(this),
                    orderSigners: this.orderSigners.bind(this),
                    saveChanges: this.saveChanges.bind(this),
                    cancelChanges: this.cancelChanges.bind(this),
                    addSignerModal: this.addSignerModal.bind(this),
                    returnPristinePackage: this.returnPristinePackage.bind(this),
                    addDocLinks: this.addDocLinks.bind(this),
                    returnPlaceHolderSigner: this.returnPlaceHolderSigner.bind(this),
                    onHasSignersChanged: this.onHasSignersChanged.bind(this),
                    onHasAttachmentsChanged: this.onHasAttachmentsChanged.bind(this)
                };

                this.selection = {
                    packageTypeSelectedOption: admin.documentManagement.recipients.PackageType.DocumentDistributionPackage,
                };

                this.vm = {
                    acceptedTypes: ["htm", "html", "doc", "docx", "pdf"],
                    acceptedTypesMessage: "Some files were not accepted.doc, docx, html, htm, pdf files only.",
                    mergeTypes: ["htm", "html", "doc", "docx"],
                    mergeTypesMessage: "doc, docx, html, htm only are merge types.",
                    showAcceptedTypesMessage: false,
                    showMergeTypesMessage: false,
                    hasDocumentAttachments: false,
                    hasSigners: false,
                    documentLinkingCardTitle: "DOCUMENT LINKING",
                    addLinkDesriptionMessage: "Package documents will be distributed to each participant associated linked.",

                    package: this.returnPristinePackage(this.selection.packageTypeSelectedOption, true),
                    documentsSection: {},
                    signatureWorkflowSection: {},
                    documentLinkingSection: {},
                    documentsSortableOptions: {
                        handle: '.documentManagement-myHandle'
                    },
                    dropindex: 0,
                    signersSortableOptions: {
                        handle: '.documentManagement-myHandle',
                        stop: (e, ui) => {
                            let dropindex = ui.item.sortable.dropindex;
                            if (!this.vm.package.setSigningOrder) {
                                this.vm.package.setSigningOrder = true;
                                this.actions.autoAssignSigningOrder();
                            } else {
                                // if dropped in last index
                                if (this.vm.package.signers.length === dropindex + 1) {
                                    this.vm.package.signers[dropindex].signingOrder = (this.vm.package.signers[dropindex - 1].signingOrder) + 1;
                                }
                                else {
                                    //if item is between 2 items of same signing order, then give it same order
                                    if (dropindex != 0 && this.vm.package.signers[dropindex + 1].signingOrder === this.vm.package.signers[dropindex - 1].signingOrder) {
                                        this.vm.package.signers[dropindex].signingOrder = (this.vm.package.signers[dropindex + 1].signingOrder);
                                    }
                                    else {
                                        this.vm.package.signers[dropindex].signingOrder = (this.vm.package.signers[dropindex + 1].signingOrder) - 1;
                                    }
                                    //first index
                                    if (this.vm.package.signers[dropindex].signingOrder === 0) {
                                        this.vm.package.signers[dropindex].signingOrder = 1;
                                    }
                                }
                            }

                        }
                    },
                    newSigner: null,
                    newPackageForm: null,
                    actionList: [
                        {
                            displayName: "SAVE",
                            action: this.saveChanges.bind(this),
                            disabled: false
                        },
                        {
                            displayName: "SAVE & EXIT",
                            action: this.saveChanges.bind(this),
                            disabled: false
                        },
                        {
                            displayName: "EXIT WITHOUT SAVING",
                            action: this.cancelChanges.bind(this),
                            disabled: false
                        }
                    ],
                    attachmentType: admin.documentManagement.recipients.AttachmentType.PublicToPortalUsers
                }

                this.vm.documentsSection.open = true;
                this.vm.signatureWorkflowSection.open = true;
                this.vm.documentLinkingSection.open = true;

                this.vm.documentsSortableOptions = {
                    handle: '.documentManagement-myHandle'
                };

                this.vm.signersSortableOptions = {
                    handle: '.documentManagement-myHandle',
                    stop: (e, ui) => {
                        let dropindex = ui.item.sortable.dropindex;
                        if (!this.vm.package.setSigningOrder) {
                            this.vm.package.setSigningOrder = true;
                            this.actions.autoAssignSigningOrder();
                        } else {
                            // if dropped in last index
                            if (this.vm.package.signers.length === dropindex + 1) {
                                this.vm.package.signers[dropindex].signingOrder = (this.vm.package.signers[dropindex - 1].signingOrder) + 1;
                            }
                            else {
                                //if item is between 2 items of same signing order, then give it same order
                                if (dropindex != 0 && this.vm.package.signers[dropindex + 1].signingOrder === this.vm.package.signers[dropindex - 1].signingOrder) {
                                    this.vm.package.signers[dropindex].signingOrder = (this.vm.package.signers[dropindex + 1].signingOrder);
                                }
                                else {
                                    this.vm.package.signers[dropindex].signingOrder = (this.vm.package.signers[dropindex + 1].signingOrder) - 1;
                                }
                                //first index
                                if (this.vm.package.signers[dropindex].signingOrder === 0) {
                                    this.vm.package.signers[dropindex].signingOrder = 1;
                                }
                            }
                        }

                    }
                };

                this.$scope.$on('docsUploaded', (event, files) => {
                    this.vm.showAcceptedTypesMessage = false;
                    this.vm.showMergeTypesMessage = false;
                    for (var i = 0; i < files.length; i++) {
                        let extension = files[i].name.split('.').pop();
                        if (this.vm.acceptedTypes.indexOf(extension) >= 0) {
                            let newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: true };
                            if (this.vm.mergeTypes.indexOf(extension) < 0) {
                                newFile.mergeType = false;
                                this.vm.showMergeTypesMessage = true;
                            }
                            this.vm.package.documents.push(newFile);
                        }
                        else {
                            this.vm.showAcceptedTypesMessage = true;
                            $scope.$apply();
                        }
                    }
                    $scope.$apply();
                });
            }

            private deleteDocument(file) {
                this.$confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.vm.package.documents.indexOf(file);
                    this.vm.package.documents.splice(index, 1);
                });
            }

            private deleteSigner(signer) {
                this.$confirm({ text: 'Deleting this signer cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.vm.package.signers.indexOf(signer);
                    this.vm.package.signers.splice(index, 1);
                });
            }

            private dockLinkDelete(docLink) {
                this.$confirm({ text: 'Deleting this document link cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.vm.package.docLinks.indexOf(docLink);
                    this.vm.package.docLinks.splice(index, 1);
                });
            }

            private onPackageTypeChanged(packageTypeSelectedOption, packageTypeSelectedOptionOld) {
                let changeAccepted = false;
                var confirmResult = this.$confirm({ text: 'Changing the Package Type will clear all data.  Continue?' }, { size: 'sm' }).then(() => {
                    changeAccepted = true;
                    //common actions
                    this.uiAlertsService.clearAlerts();
                    this.vm.showAcceptedTypesMessage = false;
                    this.vm.showMergeTypesMessage = false
                    if (packageTypeSelectedOption == admin.documentManagement.recipients.PackageType.GrantAcceptancePackage) {
                        //set package defaults
                        this.vm.package = this.actions.returnPristinePackage(packageTypeSelectedOption, false);
                        this.vm.hasSigners = true;

                        //set signer defaults
                        this.vm.newSigner = this.returnPlaceHolderSigner();
                        this.vm.package.signers.unshift(this.vm.newSigner);

                        //set default titles
                        this.vm.documentLinkingCardTitle = "GRANTS";
                        this.vm.addLinkDesriptionMessage = "Package documents will be distributed to the associated participant in each grant.";
                    }
                    else if (packageTypeSelectedOption == admin.documentManagement.recipients.PackageType.ExerciseAcceptancePackage) {
                        this.vm.package = this.actions.returnPristinePackage(packageTypeSelectedOption, false);
                        this.vm.hasSigners = true;

                        this.vm.newSigner = this.returnPlaceHolderSigner();
                        this.vm.newSigner.name = "EXERCISE PARTICIPANT SIGNER";
                        this.vm.package.signers.unshift(this.vm.newSigner);

                        this.vm.documentLinkingCardTitle = "PLANS";
                        this.vm.addLinkDesriptionMessage = "Package documents will be distributed to each participant associated with the plan.";
                    }
                    else if (packageTypeSelectedOption == admin.documentManagement.recipients.PackageType.DocumentDistributionPackage) {
                        this.vm.package = this.actions.returnPristinePackage(packageTypeSelectedOption, false);
                        this.vm.hasSigners = false;

                        this.vm.documentLinkingCardTitle = "DOCUMENT LINKING";
                        this.vm.addLinkDesriptionMessage = "Package documents will be distributed to each participant associated linked.";
                    }
                });

                confirmResult.finally(() => {
                    if (changeAccepted === false) {
                        this.selection.packageTypeSelectedOption = packageTypeSelectedOptionOld;
                    }
                });

            }

            private addSignerModal() {
                let packageType = this.vm.package.packageTypeEnum;
                var modalInstance = this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.modal.addSigners.html',
                    controller: 'adminDocMgmtAddSignersController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    resolve: {
                        packageType: function () {
                            return packageType;
                        }
                    }
                });

                modalInstance.result.then((result: IAddSignerResult) => {
                    this.uiAlertsService.clearAlerts();
                    if (!angular.isUndefined(result)) {
                        if (result.source === admin.documentManagement.recipients.SignerSource.Participant) {
                            angular.forEach(result.participantSigners, (value, key) => {
                                let addressPromise = this.docMgmtSvc.getParticipantAddress(value.id, new Date(), 'residential');
                                addressPromise.then((addressResult) => {
                                    this.vm.newSigner = {
                                            name: value.firstName + " " + value.lastName,
                                            signerType: admin.documentManagement.recipients.SignerRole.Signer,
                                            signingOrder: null,
                                            isPlaceHolderSigner: false,
                                            isDistributionGroupSigner: false,
                                            isParticipantContact: false,
                                            authType: admin.documentManagement.recipients.AuthenticationType.Portal,
                                            phone: addressResult.cellPhone,
                                            email: value.emailAddress,
                                            signerSourceType: result.source,
                                            signerSourceId: value.id
                                    };
                                    this.actions.assignNewSignerSigningOrder();
                                    this.vm.package.signers.push(this.vm.newSigner);
                                });
                            });
                        }
                        else if (result.source === admin.documentManagement.recipients.SignerSource.Contact) {
                            angular.forEach(result.contactSigners, (value, key) => {
                                this.vm.newSigner = {
                                    name: value.firstName + " " + value.lastName,
                                    signerType: admin.documentManagement.recipients.SignerRole.Signer,
                                    signingOrder: null,
                                    isPlaceHolderSigner: false,
                                    isDistributionGroupSigner: false,
                                    isParticipantContact: value.equityHolderId ? true : false,
                                    authType: this.enumDetailProvider.AuthenticationLookup[value.authType].enum,
                                    phone: value.phone,
                                    email: value.email,
                                    signerSourceType: result.source,
                                    signerSourceId: value.id
                                };
                                this.actions.assignNewSignerSigningOrder();
                                this.vm.package.signers.push(this.vm.newSigner);
                            });

                        }
                        else if (result.source === admin.documentManagement.recipients.SignerSource.DistributionGroup) {
                            var alreadyHasDistGroup = false;
                            for (var i = 0; i < this.vm.package.signers.length; i++) {
                                if (this.vm.package.signers[i].signerSourceType == admin.documentManagement.recipients.SignerSource.DistributionGroup) {
                                    alreadyHasDistGroup = true;
                                    this.uiAlertsService.addNewAlert({
                                        type: "warning",
                                        message: "cannot add more than one distribution group."
                                    });
                                    break;
                                }
                            }
                            if (alreadyHasDistGroup === false) {
                                if (this.vm.hasDocumentAttachments) {
                                    this.uiAlertsService.addNewAlert({
                                        type: "warning",
                                        message: "Contact Distribution Group may not be used on a Linked package"
                                    });
                                    return;
                                } 

                                this.vm.newSigner = {
                                    name: result.distributionGroup.value,
                                    signerType: admin.documentManagement.recipients.SignerRole.Signer,
                                    signingOrder: null,
                                    isPlaceHolderSigner: false,
                                    isDistributionGroupSigner: true,
                                    isParticipantContact: false,
                                    authType: admin.documentManagement.recipients.AuthenticationType.None,
                                    phone: null,
                                    email: null,
                                    signerSourceType: result.source,
                                    signerSourceId: result.distributionGroup.id
                                };
                                this.actions.assignNewSignerSigningOrder();
                                this.vm.package.signers.push(this.vm.newSigner);
                            }
                        }
                        else if (result.source === admin.documentManagement.recipients.SignerSource.NewContact) {
                            this.vm.newSigner = {
                                name: result.newContact.firstName +' '+ result.newContact.lastName,
                                signerType: admin.documentManagement.recipients.SignerRole.Signer,
                                signingOrder: null,
                                isPlaceHolderSigner: false,
                                isDistributionGroupSigner: false,
                                isParticipantContact: result.newContact.participant == null ? true : false,
                                authType: this.enumDetailProvider.AuthenticationLookup[result.newContact.authType].enum,
                                phone: result.newContact.phone,
                                email: result.newContact.email,
                                signerSourceType: result.source,
                                signerSourceId: result.newContact.id
                            };
                            this.actions.assignNewSignerSigningOrder();
                            this.vm.package.signers.push(this.vm.newSigner);
                        }
                    }
                });
            }

            private assignNewSignerSigningOrder() {
                if (this.vm.package.setSigningOrder && this.vm.package.signers.length > 0) {
                    this.vm.newSigner.signingOrder = this.vm.package.signers[this.vm.package.signers.length - 1].signingOrder + 1;
                } else if (this.vm.package.setSigningOrder && this.vm.package.signers.length === 0) {
                    //if first signer
                    this.vm.newSigner.signingOrder = 1;
                }
            }

            private evaluateSigningOrder(setSigningOrder) {
                if (setSigningOrder) {
                    this.actions.autoAssignSigningOrder();
                } else {
                    angular.forEach(this.vm.package.signers, (value, key) => {
                        value.signingOrder = null;
                    });
                }
            };

            private autoAssignSigningOrder() {
                angular.forEach(this.vm.package.signers, (value, key) => {
                    value.signingOrder = key + 1;
                });
            };

            private orderSigners() {
                this.vm.package.signers = this.$filter('orderBy')(this.vm.package.signers, 'signingOrder');
            };

            private returnPristinePackage(packageTypeEnum, onInit) {
                if (!onInit) {
                    this.validationService.setFormPristine(this.vm.newPackageForm);
                }
                return {
                    packageName: "",
                    packageDescription: "",
                    effectiveDate: null,
                    packageTypeEnum: packageTypeEnum,
                    documents: [],
                    signers: [],
                    docLinks: [],
                    setSigningOrder: false
                };
            }

            //TODO(DocMgmt): Hardcoded until implemented
            private addDocLinks() {
                this.vm.package.docLinks = [{ equityHolderId: 13434, participantName: "Bilbo Baggins" }, { equityHolderId: 200043, participantName: "Saruman the White" }, { equityHolderId: 641578, participantName: "Gandalf the Gray" }];
                if (this.vm.hasSigners && this.vm.package.signers.filter(e => e.isPlaceHolderSigner === true).length === 0) {
                        this.vm.newSigner = this.returnPlaceHolderSigner();
                        this.vm.newSigner.name = "PARTICIPANT SIGNER";
                        this.vm.newSigner.signingOrder = 1;
                        this.vm.package.signers.unshift(this.vm.newSigner);
                    }
            }

            private returnPlaceHolderSigner() {
                return this.vm.newSigner = {
                    name: "GRANT PARTICIPANT SIGNER",
                    signerType: admin.documentManagement.recipients.SignerRole.Signer,
                    signingOrder: null,
                    isPlaceHolderSigner: true,
                    isDistributionGroupSigner: false,
                    isParticipantContact: false,
                    authType: admin.documentManagement.recipients.AuthenticationType.Portal,
                    phone: null,
                    email: null,
                    signerSourceType: null,
                    signerSourceId: null
                };  
            }

            private onHasSignersChanged() {
                if (this.vm.hasSigners === true && this.selection.packageTypeSelectedOption === admin.documentManagement.recipients.PackageType.DocumentDistributionPackage) {

                    this.vm.documentLinkingCardTitle = "DOCUMENT LINKING";
                    this.vm.addLinkDesriptionMessage = "Package documents will be distributed to each participant associated linked.";

                    this.vm.package.packageTypeEnum = admin.documentManagement.recipients.PackageType.DocumentSignaturePackage;
                    this.vm.package.effectiveDate = null;
                    //change default assignment
                    this.vm.attachmentType = admin.documentManagement.recipients.AttachmentType.Participants;
                }
                else if (this.vm.hasSigners === false && this.selection.packageTypeSelectedOption === admin.documentManagement.recipients.PackageType.DocumentDistributionPackage) {
                    if (this.vm.package.signers.length > 0) {
                        let changeAccepted = false;
                        var confirmResult = this.$confirm({ text: 'Remove all signers from Signature Workflow?' }, { size: 'sm' }).then(() => {
                            changeAccepted = true;
                            this.vm.package.packageTypeEnum = admin.documentManagement.recipients.PackageType.DocumentDistributionPackage;
                            this.vm.package.signers = [];
                        })
                        confirmResult.finally(() => {
                            if (changeAccepted === false) {
                                this.vm.hasSigners = true;
                            }
                        })
                    } else {
                        this.vm.package.packageTypeEnum = admin.documentManagement.recipients.PackageType.DocumentDistributionPackage;
                        this.vm.package.signers = [];
                    }
                }
            }

            private onHasAttachmentsChanged() {
                if (this.vm.hasDocumentAttachments) {
                    if (this.vm.package.signers.filter(e => e.isDistributionGroupSigner === true).length > 0) {
                        this.uiAlertsService.addNewAlert({
                            type: "warning",
                            message: "Contact Distribution Group may not be used on a Linked package"
                        });
                        this.vm.hasDocumentAttachments = false;
                    }
                }
                else {
                    if (this.vm.package.docLinks.length > 0) {
                        let changeAccepted = false;
                        var confirmResult = this.$confirm({ text: 'Remove all attachments?' }, { size: 'sm' }).then(() => {
                            changeAccepted = true;
                            this.vm.package.docLinks = [];
                            var placeHolderSigner = this.vm.package.signers.filter(e => e.isPlaceHolderSigner === true)[0];
                            if (placeHolderSigner) {
                                var index = this.vm.package.signers.indexOf(placeHolderSigner);
                                this.vm.package.signers.splice(index, 1);
                            }
                        })
                        confirmResult.finally(() => {
                            if (changeAccepted === false) {
                                this.vm.hasDocumentAttachments = true;
                            }
                        })
                    }
                }
            }

            private saveChanges() {
                console.log(this.vm.package);
                var activeForm = this.vm.newPackageForm;
                if (activeForm.$invalid) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                    this.validationService.setFormDirty(activeForm);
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
                                message: "Package created. Uploaded " + result.recordsChanged + " documents successfully."
                            });
                        }
                    });
                    savePromise.catch((err) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    savePromise.finally(() => {
                        activeForm.$setPristine();
                    });
                }
            }

            private cancelChanges() {
                //go back to list page
                this.$state.go("DocumentPackages");
            }
        }
    })();
}

