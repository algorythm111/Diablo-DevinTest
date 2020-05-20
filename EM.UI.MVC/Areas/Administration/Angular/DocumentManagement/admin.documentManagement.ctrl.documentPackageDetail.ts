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
            ($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter, $uibModal, enumDetailProvider) =>
                new DocumentPackageDetailController($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter, $uibModal, enumDetailProvider)
        ]);


        interface IDocumentPackageDetailControllerScope extends ng.IScope {
            acceptedTypes: string[],
            acceptedTypesMessage: string,
            mergeTypes: string[],
            mergeTypesMessage: string,
            showAcceptedTypesMessage: boolean,
            showMergeTypesMessage: boolean,
            clickAddDocLinksMessage: string,
            documentLinkingCardTitle: string,
            addLinkDesriptionMessage: string,
            package: IPackage,
            documentsSection: any,
            signatureWorkflowSection: any,
            documentLinkingSection: any,
            packageTypes: any[],
            signerTypes: any[],
            authTypes: any[],
            deleteDocument: (file: IDocument) => void,
            deleteSigner: (singer: ISigner) => void,
            documentsSortableOptions: any,
            dropindex: number,
            signersSortableOptions: any,
            onPackageTypeChanged: (packageTypeSelectedOption: string, packageTypeSelectedOptionOld: string) => void,
            evaluateSigningOrder: (setSigningOrder: boolean) => void,
            assignNewSignerSigningOrder: () => void,
            autoAssignSigningOrder: () => void,
            orderSigners: () => void,
            saveChanges: () => void,
            cancelChanges: () => void,
            newSigner: ISigner,
            newPackageForm: ng.IFormController,
            addSignerModal: () => void,
            returnPristinePackage: (packageTypeSelectedOption: string) => IPackage,
            returnPlaceHolderSigner: () => ISigner,
            packageTypeSelectedOption: string,
        }

        interface IPackage {
            packageName: string,
            packageDescription: string,
            packageTypeEnum: string,
            documents: IDocument[],
            signers: ISigner[],
            setSigningOrder: boolean
        }

        interface IDocument {
            name: string,
            displayName: string,
            fileData: any,
            mergeType: boolean
        }

        interface ISigner {
            name: string,
            signerTypeId: string,
            authTypeId: string,
            email: string,
            phone: string,
            signingOrder: number,
            isPlaceHolderSigner: boolean,
            isDistributionGroupSigner: boolean,
            signerSourceType: string,
            signerSourceId: number
        }

        interface IAddSignerResult {
            source: string,
            participantSigners: any[],
            contactSigners: settings.company.contacts.ICompanyContactVM[],
            distributionGroup: settings.company.dtos.ILookupValueDto,
            newContact: settings.company.contacts.IContact;
        }

        class DocumentPackageDetailController implements ng.IController {

            constructor(private $scope: IDocumentPackageDetailControllerScope,
                private $state: any,
                private docMgmtSvc: IDocumentManagementService,
                private $confirm: any,
                private uiAlertsService: any,
                private validationService: any,
                private $filter: any,
                private $uibModal: any,
                private enumDetailProvider: admin.documentManagement.recipients.IEnumDetailsProvider) {

                uiAlertsService.clearAlerts();

                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

                this.$scope.deleteDocument = this.deleteDocument.bind(this);
                this.$scope.deleteSigner = this.deleteSigner.bind(this);
                this.$scope.onPackageTypeChanged = this.onPackageTypeChanged.bind(this);
                this.$scope.evaluateSigningOrder = this.evaluateSigningOrder.bind(this);
                this.$scope.assignNewSignerSigningOrder = this.assignNewSignerSigningOrder.bind(this);
                this.$scope.autoAssignSigningOrder = this.autoAssignSigningOrder.bind(this);
                this.$scope.orderSigners = this.orderSigners.bind(this);
                this.$scope.saveChanges = this.saveChanges.bind(this);
                this.$scope.cancelChanges = this.cancelChanges.bind(this);
                this.$scope.addSignerModal = this.addSignerModal.bind(this);
                this.$scope.returnPristinePackage = this.returnPristinePackage.bind(this);
                this.$scope.returnPlaceHolderSigner = this.returnPlaceHolderSigner.bind(this);

                this.$scope.acceptedTypes = ["htm", "html", "doc", "docx", "pdf"];
                this.$scope.acceptedTypesMessage = "Some files were not accepted.doc, docx, html, htm, pdf files only.";
                this.$scope.mergeTypes = ["htm", "html", "doc", "docx"];
                this.$scope.mergeTypesMessage = "doc, docx, html, htm only are merge types.";
                this.$scope.showAcceptedTypesMessage = false;
                this.$scope.showMergeTypesMessage = false;
                this.$scope.clickAddDocLinksMessage = "Click 'Add' to link a grant for acceptance.";
                this.$scope.documentLinkingCardTitle = "GRANTS";
                this.$scope.addLinkDesriptionMessage = "Package documents will be distributed to the associated participant in each grant.";
                this.$scope.dropindex = 0;
                this.$scope.packageTypeSelectedOption = "GrantAcceptancePackage";
                this.$scope.package = this.$scope.returnPristinePackage(this.$scope.packageTypeSelectedOption);

                this.$scope.documentsSection = {};
                this.$scope.documentsSection.open = true;
                this.$scope.signatureWorkflowSection = {};
                this.$scope.signatureWorkflowSection.open = true;
                this.$scope.documentLinkingSection = {};
                this.$scope.documentLinkingSection.open = true;

                //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
                this.$scope.packageTypes = [
                    { Id: "1", enum: "GrantAcceptancePackage", type: "Grant Acceptance Package" },
                    { Id: "2", enum: "ExerciseAcceptancePackage", type: "Exercise Acceptance Package" },
                    { Id: "3", enum: "DocumentSignaturePacakge", type: "Document Signature Pacakge" },
                    { Id: "4", enum: "DocumentDistributionPackage", type: "Document Distribution Package" }
                ];

                //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
                this.$scope.signerTypes = [
                    { Id: "1", enum: "Signer", displayValue: "Signer" },
                    { Id: "3", enum: "CarbonCopy", displayValue: "Carbon Copy" },
                    { Id: "4", enum: "Approver", displayValue: "Approver" },
                ];

                //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
                this.$scope.authTypes = [
                    { Id: "1", enum: "NoAuthentication", displayValue: "No Authentication" },
                    { Id: "2", enum: "TwoFactorAuthentication", displayValue: "SMS Two-Factor Authentication" }
                ];

                this.$scope.documentsSortableOptions = {
                    handle: '.documentManagement-myHandle'
                };

                this.$scope.signersSortableOptions = {
                    handle: '.documentManagement-myHandle',
                    stop: (e, ui) => {
                        let dropindex = ui.item.sortable.dropindex;
                        if (!this.$scope.package.setSigningOrder) {
                            this.$scope.package.setSigningOrder = true;
                            this.$scope.autoAssignSigningOrder();
                        } else {
                            // if dropped in last index
                            if (this.$scope.package.signers.length === dropindex + 1) {
                                this.$scope.package.signers[dropindex].signingOrder = (this.$scope.package.signers[dropindex - 1].signingOrder) + 1;
                            }
                            else {
                                //if item is between 2 items of same signing order, then give it same order
                                if (dropindex != 0 && this.$scope.package.signers[dropindex + 1].signingOrder === this.$scope.package.signers[dropindex - 1].signingOrder) {
                                    this.$scope.package.signers[dropindex].signingOrder = (this.$scope.package.signers[dropindex + 1].signingOrder);
                                }
                                else {
                                    this.$scope.package.signers[dropindex].signingOrder = (this.$scope.package.signers[dropindex + 1].signingOrder) - 1;
                                }
                                //first index
                                if (this.$scope.package.signers[dropindex].signingOrder === 0) {
                                    this.$scope.package.signers[dropindex].signingOrder = 1;
                                }
                            }
                        }

                    }
                };

                this.$scope.$on('docsUploaded', (event, files) => {
                    this.$scope.showAcceptedTypesMessage = false;
                    this.$scope.showMergeTypesMessage = false;
                    for (var i = 0; i < files.length; i++) {
                        let extension = files[i].name.split('.').pop();
                        if (this.$scope.acceptedTypes.indexOf(extension) >= 0) {
                            let newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: true };
                            if (this.$scope.mergeTypes.indexOf(extension) < 0) {
                                newFile.mergeType = false;
                                this.$scope.showMergeTypesMessage = true;
                            }
                            this.$scope.package.documents.push(newFile);
                        }
                        else {
                            this.$scope.showAcceptedTypesMessage = true;
                            $scope.$apply();
                        }
                    }
                    $scope.$apply();
                });

                //ADD grant participant signer on constructor
                this.$scope.newSigner = this.$scope.returnPlaceHolderSigner();
                this.$scope.package.signers.unshift(this.$scope.newSigner);
            }

            private deleteDocument(file) {
                this.$confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.$scope.package.documents.indexOf(file);
                    this.$scope.package.documents.splice(index, 1);
                });
            }

            private deleteSigner(signer) {
                this.$confirm({ text: 'Deleting this signer cannot be undone.  Continue?' }, { size: 'sm' }).then(() => {
                    var index = this.$scope.package.signers.indexOf(signer);
                    this.$scope.package.signers.splice(index, 1);
                });
            }

            private onPackageTypeChanged(packageTypeSelectedOption, packageTypeSelectedOptionOld) {
                //Better way to do this with $confirm?
                let changeAccepted = false;
                var confirmResult = this.$confirm({ text: 'Changing the Package Type will clear all data.  Continue?' }, { size: 'sm' }).then(() => {
                    //TODO(DocMgmt): hardcoding to be removed with enum pattern(?) once available from backend
                    changeAccepted = true;
                    if (packageTypeSelectedOption == "GrantAcceptancePackage") {
                        //set package defaults
                        this.$scope.package = this.$scope.returnPristinePackage(packageTypeSelectedOption);

                        //set signer defaults
                        this.$scope.newSigner = this.returnPlaceHolderSigner();
                        this.$scope.package.signers.unshift(this.$scope.newSigner);

                        //set default titles
                        this.$scope.documentLinkingCardTitle = "GRANTS";
                        this.$scope.addLinkDesriptionMessage = "Package documents will be distributed to the associated participant in each grant.";
                    }
                    else if (packageTypeSelectedOption == "ExerciseAcceptancePackage") {
                        this.$scope.package = this.$scope.returnPristinePackage(packageTypeSelectedOption);

                        this.$scope.newSigner = this.returnPlaceHolderSigner();
                        this.$scope.newSigner.name = "EXERCISE PARTICIPANT SIGNER";
                        this.$scope.package.signers.unshift(this.$scope.newSigner);

                        this.$scope.documentLinkingCardTitle = "PLANS";
                        this.$scope.addLinkDesriptionMessage = "Package documents will be distributed to each participant associated with the plan.";
                    }
                    else if (packageTypeSelectedOption == "DocumentSignaturePacakge") {
                        this.$scope.package = this.$scope.returnPristinePackage(packageTypeSelectedOption);

                        this.$scope.documentLinkingCardTitle = "DOCUMENT LINKING";
                        this.$scope.addLinkDesriptionMessage = "";
                    }
                    else if (packageTypeSelectedOption == "DocumentDistributionPackage") {
                        this.$scope.package = this.$scope.returnPristinePackage(packageTypeSelectedOption);

                        this.$scope.documentLinkingCardTitle = "DOCUMENT LINKING";
                        this.$scope.addLinkDesriptionMessage = "";
                    }
                });

                confirmResult.finally(() => {
                    if (changeAccepted === false) {
                        this.$scope.packageTypeSelectedOption = packageTypeSelectedOptionOld;
                    }
                });

            }

            private addSignerModal() {
                let packageType = this.$scope.package.packageTypeEnum;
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
                        if (result.source === "P") {
                            angular.forEach(result.participantSigners, (value, key) => {
                                let addressPromise = this.docMgmtSvc.getParticipantAddress(value.id, new Date(), 'residential');
                                addressPromise.then((addressResult) => {
                                        this.$scope.newSigner = {
                                            name: value.firstName + " " + value.lastName,
                                            signerTypeId: "1",
                                            signingOrder: null,
                                            isPlaceHolderSigner: false,
                                            isDistributionGroupSigner: false,
                                            authTypeId: "1",
                                            //TODO(DocMgmt): remove phone hardcoding. Make api call to get phone number
                                            phone: addressResult.cellPhone,
                                            email: value.emailAddress,
                                            signerSourceType: result.source,
                                            signerSourceId: value.id
                                        };
                                        this.$scope.assignNewSignerSigningOrder();
                                        this.$scope.package.signers.push(this.$scope.newSigner);
                                });
                            });
                        }
                        else if (result.source === "C") {
                            angular.forEach(result.contactSigners, (value, key) => {
                                this.$scope.newSigner = {
                                    name: value.firstName + " " + value.lastName,
                                    signerTypeId: "1",
                                    signingOrder: null,
                                    isPlaceHolderSigner: false,
                                    isDistributionGroupSigner: false,
                                    authTypeId: "1",
                                    phone: value.phone,
                                    email: value.email,
                                    signerSourceType: result.source,
                                    signerSourceId: value.id
                                };
                                this.$scope.assignNewSignerSigningOrder();
                                this.$scope.package.signers.push(this.$scope.newSigner);
                            });

                        }
                        else if (result.source === "D") {
                            var alreadyHasDistGroup = false;
                            for (var i = 0; i < this.$scope.package.signers.length; i++) {
                                if (this.$scope.package.signers[i].signerSourceType == 'D') {
                                    alreadyHasDistGroup = true;
                                    this.uiAlertsService.addNewAlert({
                                        type: "warning",
                                        message: "cannot add more than one distribution group."
                                    });
                                    break;
                                }
                            }
                            if (alreadyHasDistGroup === false) {
                                this.$scope.newSigner = {
                                    name: result.distributionGroup.value,
                                    signerTypeId: "1",
                                    signingOrder: null,
                                    isPlaceHolderSigner: false,
                                    isDistributionGroupSigner: true,
                                    authTypeId: "1",
                                    phone: null,
                                    email: null,
                                    signerSourceType: result.source,
                                    signerSourceId: result.distributionGroup.id
                                };
                                this.$scope.assignNewSignerSigningOrder();
                                this.$scope.package.signers.push(this.$scope.newSigner);
                            }
                        }
                        else if (result.source === "NC") {
                            this.$scope.newSigner = {
                                name: result.newContact.firstName + result.newContact.lastName,
                                signerTypeId: "1",
                                signingOrder: null,
                                isPlaceHolderSigner: false,
                                isDistributionGroupSigner: false,
                                authTypeId: "1",
                                phone: result.newContact.phone,
                                email: result.newContact.email,
                                signerSourceType: result.source,
                                signerSourceId: result.newContact.id
                            };
                            this.$scope.assignNewSignerSigningOrder();
                            this.$scope.package.signers.push(this.$scope.newSigner);
                        }
                    }
                });
            }

            private assignNewSignerSigningOrder() {
                if (this.$scope.package.setSigningOrder && this.$scope.package.signers.length > 0) {
                    this.$scope.newSigner.signingOrder = this.$scope.package.signers[this.$scope.package.signers.length - 1].signingOrder + 1;
                } else if (this.$scope.package.setSigningOrder && this.$scope.package.signers.length === 0) {
                    //if first signer
                    this.$scope.newSigner.signingOrder = 1;
                }
            }

            private evaluateSigningOrder(setSigningOrder) {
                if (setSigningOrder) {
                    this.$scope.autoAssignSigningOrder();
                } else {
                    angular.forEach(this.$scope.package.signers, (value, key) => {
                        value.signingOrder = null;
                    });
                }
            };

            private autoAssignSigningOrder() {
                angular.forEach(this.$scope.package.signers, (value, key) => {
                    value.signingOrder = key + 1;
                });
            };

            private orderSigners() {
                this.$scope.package.signers = this.$filter('orderBy')(this.$scope.package.signers, 'signingOrder');
            };

            private returnPristinePackage(packageTypeEnum) {
                this.validationService.setFormPristine(this.$scope.newPackageForm);
                return this.$scope.package = {
                    packageName: "",
                    packageDescription: "",
                    packageTypeEnum: packageTypeEnum,
                    documents: [],
                    signers: [],
                    setSigningOrder: false
                };
            }

            private returnPlaceHolderSigner() {
                return this.$scope.newSigner = {
                    name: "GRANT PARTICIPANT SIGNER",
                    signerTypeId: "1",
                    signingOrder: null,
                    isPlaceHolderSigner: true,
                    isDistributionGroupSigner: false,
                    authTypeId: null,
                    phone: null,
                    email: null,
                    signerSourceType: null,
                    signerSourceId: null
                };  
            }

            private saveChanges() {
                var activeForm = this.$scope.newPackageForm;
                if (activeForm.$invalid) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                    this.validationService.setFormDirty(activeForm);
                }
                else {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavingAlert();
                    var savePromise = this.docMgmtSvc.createPackage(0, this.$scope.package);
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

