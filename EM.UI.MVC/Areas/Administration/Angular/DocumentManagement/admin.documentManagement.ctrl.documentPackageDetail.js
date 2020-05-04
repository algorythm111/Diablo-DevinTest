"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        (function () {
            angular.module("admin.documentManagement").controller("adminDocumentPackageDetailController", [
                "$scope",
                "$state",
                "docMgmtSvc",
                "$confirm",
                "uiAlertsService",
                "validationService",
                "$filter",
                function ($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter) {
                    return new DocumentPackageDetailController($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter);
                }
            ]);
            var DocumentPackageDetailController = /** @class */ (function () {
                function DocumentPackageDetailController($scope, $state, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter) {
                    var _this = this;
                    this.$scope = $scope;
                    this.$state = $state;
                    this.docMgmtSvc = docMgmtSvc;
                    this.$confirm = $confirm;
                    this.uiAlertsService = uiAlertsService;
                    this.validationService = validationService;
                    this.$filter = $filter;
                    uiAlertsService.clearAlerts();
                    currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");
                    this.$scope.deleteDocument = this.deleteDocument.bind(this);
                    this.$scope.deleteSigner = this.deleteSigner.bind(this);
                    this.$scope.onPackageTypeChanged = this.onPackageTypeChanged.bind(this);
                    this.$scope.addSigners = this.addSigners.bind(this);
                    this.$scope.evaluateSigningOrder = this.evaluateSigningOrder.bind(this);
                    this.$scope.autoAssignSigningOrder = this.autoAssignSigningOrder.bind(this);
                    this.$scope.orderSigners = this.orderSigners.bind(this);
                    this.$scope.saveChanges = this.saveChanges.bind(this);
                    this.$scope.cancelChanges = this.cancelChanges.bind(this);
                    this.$scope.acceptedTypes = ["htm", "html", "doc", "docx", "pdf"];
                    this.$scope.acceptedTypesMessage = "Some files were not accepted.doc, docx, html, htm, pdf files only.";
                    this.$scope.mergeTypes = ["htm", "html", "doc", "docx"];
                    this.$scope.mergeTypesMessage = "doc, docx, html, htm only are merge types.";
                    this.$scope.showAcceptedTypesMessage = false;
                    this.$scope.showMergeTypesMessage = false;
                    this.$scope.clickAddDocumentsMessage = "Click 'Add Document' to add a new document template";
                    this.$scope.clickAddSignersMessage = "Click 'Add Signer' to add a signer to the workflow";
                    this.$scope.grantAcceptanceType = true;
                    this.$scope.dropindex = 0;
                    this.$scope.package = {
                        packageName: "",
                        packageDescription: "",
                        packageTypeId: "1",
                        documents: [],
                        signers: [],
                        setSigningOrder: false
                    };
                    this.$scope.documentsSection = {};
                    this.$scope.documentsSection.open = true;
                    this.$scope.signatureWorkflowSection = {};
                    this.$scope.signatureWorkflowSection.open = true;
                    //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
                    this.$scope.packageTypes = [
                        { Id: "1", type: "Grant Acceptance Package" },
                        { Id: "2", type: "Exercise Acceptance Package" },
                        { Id: "3", type: "Document Signature Pacakge" },
                        { Id: "4", type: "Document Distribution Package" }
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
                        stop: function (e, ui) {
                            var dropindex = ui.item.sortable.dropindex;
                            console.log(dropindex);
                            if (!_this.$scope.package.setSigningOrder) {
                                _this.$scope.package.setSigningOrder = true;
                                _this.$scope.autoAssignSigningOrder();
                            }
                            else {
                                // if dropped in last index
                                if (_this.$scope.package.signers.length === dropindex + 1) {
                                    _this.$scope.package.signers[dropindex].signingOrder = (_this.$scope.package.signers[dropindex - 1].signingOrder) + 1;
                                }
                                else {
                                    //if item is between 2 items of same signing order, then give it same order
                                    if (dropindex != 0 && _this.$scope.package.signers[dropindex + 1].signingOrder === _this.$scope.package.signers[dropindex - 1].signingOrder) {
                                        _this.$scope.package.signers[dropindex].signingOrder = (_this.$scope.package.signers[dropindex + 1].signingOrder);
                                    }
                                    else {
                                        _this.$scope.package.signers[dropindex].signingOrder = (_this.$scope.package.signers[dropindex + 1].signingOrder) - 1;
                                    }
                                    //first index
                                    if (_this.$scope.package.signers[dropindex].signingOrder === 0) {
                                        _this.$scope.package.signers[dropindex].signingOrder = 1;
                                    }
                                }
                            }
                        }
                    };
                    this.$scope.$on('docsUploaded', function (event, files) {
                        _this.$scope.showAcceptedTypesMessage = false;
                        _this.$scope.showMergeTypesMessage = false;
                        for (var i = 0; i < files.length; i++) {
                            var extension = files[i].name.split('.').pop();
                            if (_this.$scope.acceptedTypes.indexOf(extension) >= 0) {
                                var newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: true };
                                if (_this.$scope.mergeTypes.indexOf(extension) < 0) {
                                    newFile.mergeType = false;
                                    _this.$scope.showMergeTypesMessage = true;
                                }
                                _this.$scope.package.documents.push(newFile);
                            }
                            else {
                                _this.$scope.showAcceptedTypesMessage = true;
                                $scope.$apply();
                            }
                        }
                        $scope.$apply();
                    });
                }
                DocumentPackageDetailController.prototype.deleteDocument = function (file) {
                    var _this = this;
                    this.$confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                        var index = _this.$scope.package.documents.indexOf(file);
                        _this.$scope.package.documents.splice(index, 1);
                    });
                };
                DocumentPackageDetailController.prototype.deleteSigner = function (signer) {
                    var _this = this;
                    this.$confirm({ text: 'Deleting this signer cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                        var index = _this.$scope.package.signers.indexOf(signer);
                        _this.$scope.package.signers.splice(index, 1);
                    });
                };
                DocumentPackageDetailController.prototype.onPackageTypeChanged = function (packageTypeId) {
                    //TODO(DocMgmt): hardcoding to be removed with enum pattern(?) once available from backend
                    if (packageTypeId == 1) {
                        this.$scope.grantAcceptanceType = true;
                    }
                    else {
                        this.$scope.grantAcceptanceType = false;
                    }
                };
                //TODO(DocMgmt): hardcoding to be removed with enum pattern(?) once available from backend
                DocumentPackageDetailController.prototype.addSigners = function () {
                    this.$scope.package.signers = [{ name: "Benjamin Buttons", signerTypeId: "1", authTypeId: "1", email: "bbutton@test.com", phone: "1223232333", signingOrder: "", isGrantPartSigner: false },
                        { name: "Sammy Buttons", signerTypeId: "1", authTypeId: "1", email: "sammy@test.comddddddddddddddddddddddddddcxcxcssssssssssssssssssssend", phone: "1223232333", signingOrder: "", isGrantPartSigner: false },
                        { name: "Cool CEO Buttons", signerTypeId: "1", authTypeId: "1", email: "ceo@test.com", phone: "1223232333", signingOrder: "", isGrantPartSigner: false },
                        { name: "Bobby Green", signerTypeId: "1", authTypeId: "1", email: "bobby@test.com", phone: "1223232333", signingOrder: "", isGrantPartSigner: false }];
                    if (this.$scope.grantAcceptanceType) {
                        this.$scope.newSigner = { name: "GRANT PARTICIPANT SIGNER", signerTypeId: "1", signingOrder: "", isGrantPartSigner: true };
                        this.$scope.package.signers.unshift(this.$scope.newSigner);
                    }
                    if (this.$scope.package.setSigningOrder) {
                        this.$scope.autoAssignSigningOrder();
                    }
                };
                ;
                DocumentPackageDetailController.prototype.evaluateSigningOrder = function (setSigningOrder) {
                    if (setSigningOrder) {
                        this.$scope.autoAssignSigningOrder();
                    }
                    else {
                        angular.forEach(this.$scope.package.signers, function (value, key) {
                            value.signingOrder = "";
                        });
                    }
                };
                ;
                DocumentPackageDetailController.prototype.autoAssignSigningOrder = function () {
                    angular.forEach(this.$scope.package.signers, function (value, key) {
                        value.signingOrder = key + 1;
                    });
                };
                ;
                DocumentPackageDetailController.prototype.orderSigners = function () {
                    this.$scope.package.signers = this.$filter('orderBy')(this.$scope.package.signers, 'signingOrder');
                };
                ;
                DocumentPackageDetailController.prototype.saveChanges = function () {
                    var _this = this;
                    var activeForm = this.$scope.newPackageForm;
                    if (activeForm.$invalid) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                        this.validationService.setFormDirty(activeForm);
                    }
                    else {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavingAlert();
                        console.log(this.$scope.package);
                        var savePromise = this.docMgmtSvc.createPackage(0, this.$scope.package);
                        savePromise.then(function (result) {
                            if (result.successful) {
                                _this.uiAlertsService.clearAlerts();
                                _this.uiAlertsService.addNewAlert({
                                    type: "success",
                                    message: "Package created. Uploaded " + result.recordsChanged + " documents successfully."
                                });
                            }
                        });
                        savePromise.catch(function (err) {
                            _this.uiAlertsService.clearAlerts();
                            _this.uiAlertsService.createErrorAlert(err);
                        });
                        savePromise.finally(function () {
                            activeForm.$setPristine();
                        });
                    }
                };
                DocumentPackageDetailController.prototype.cancelChanges = function () {
                    //go back to list page
                    this.$state.go("DocumentPackages");
                };
                return DocumentPackageDetailController;
            }());
        })();
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.ctrl.documentPackageDetail.js.map