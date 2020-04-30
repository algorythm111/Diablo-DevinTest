(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackageDetailController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state", "$window", "docMgmtSvc", "$confirm", "uiAlertsService", "validationService", "$filter"];
    function ctrlFn($scope, $localStorage, $state, $window, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

        var me = this;
        uiAlertsService.clearAlerts();

        me.docMgmtSvc = docMgmtSvc;
        me.acceptedTypes = ["htm", "html", "doc", "docx", "pdf"];
        me.acceptedTypesMessage = "Some files were not accepted.doc, docx, html, htm, pdf files only.";
        me.mergeTypes = ["htm", "html", "doc", "docx"];
        me.mergeTypesMessage = "doc, docx, html, htm only are merge types.";
        me.showAcceptedTypesMessage = false;
        me.showMergeTypesMessage = false;
        me.clickAddDocumentsMessage = "Click 'Add Document' to add a new document template";
        me.clickAddSignersMessage = "Click 'Add Signer' to add a signer to the workflow";
        me.grantAcceptanceType = true;

        me.package = {
            packageName: "",
            packageDescription: "",
            packageTypeId: "1",
            documents: [],
            signers: [],
            setSigningOrder: false

        };

        me.documentsSection = {};
        me.documentsSection.open = true;
        me.signatureWorkflowSection = {};
        me.signatureWorkflowSection.open = true;

        //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
        me.packageTypes = [
            { Id: "1", type: "Grant Acceptance Package" },
            { Id: "2", type: "Exercise Acceptance Package" },
            { Id: "3", type: "Document Signature Pacakge" },
            { Id: "4", type: "Document Distribution Package" }
        ];

        //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
        me.signerTypes = [
            { Id: "1", enum: "Signer", displayValue: "Signer" },
            { Id: "3", enum: "CarbonCopy", displayValue: "Carbon Copy" },
            { Id: "4", enum: "Approver", displayValue: "Approver" },
        ];

        //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
        me.authTypes = [
            { Id: "1", enum: "NoAuthentication", displayValue: "No Authentication" },
            { Id: "2", enum: "TwoFactorAuthentication", displayValue: "SMS Two-Factor Authentication" }
        ];

        me.deleteDocument = function (file) {
            $confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                var index = me.package.documents.indexOf(file);
                me.package.documents.splice(index, 1);
            });
        }

        me.deleteSigner = function (signer) {
            $confirm({ text: 'Deleting this signer cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                var index = me.package.signers.indexOf(signer);
                me.package.signers.splice(index, 1);
            }).then(function() {
            });
        }

        me.documentsSortableOptions = {
            handle: '.documentManagement-myHandle'
        };

        me.signersSortableOptions = {
            handle: '.documentManagement-myHandle',
            stop: function (e, ui) {
                me.dropindex = ui.item.sortable.dropindex;
                if (!me.package.setSigningOrder) {
                    me.package.setSigningOrder = true;
                    me.autoAssignSigningOrder();
                } else {
                    // if dropped in last index
                    if (me.package.signers.length === me.dropindex +1) {
                        me.package.signers[me.dropindex].signingOrder = (me.package.signers[me.dropindex - 1].signingOrder) + 1; 
                    }
                    else {
                        //if item is between 2 items of same signing order, then give it same order
                        if (me.dropindex!= 0 &&  me.package.signers[me.dropindex + 1].signingOrder === me.package.signers[me.dropindex - 1].signingOrder) {
                            me.package.signers[me.dropindex].signingOrder = (me.package.signers[me.dropindex + 1].signingOrder);
                        }
                        else {
                            me.package.signers[me.dropindex].signingOrder = (me.package.signers[me.dropindex + 1].signingOrder) - 1;
                        }
                        //first index
                        if (me.package.signers[me.dropindex].signingOrder === 0) {
                            me.package.signers[me.dropindex].signingOrder = 1;
                        }
                    }
                }

            }
        };

        me.onPackageTypeChanged = function (packageTypeId) {
            //TODO(DocMgmt): hardcoding to be removed with enum pattern(?) once available from backend
            if (packageTypeId == 1) {
                me.grantAcceptanceType = true;
            }
            else {
                me.grantAcceptanceType = false;
            }
        }

        $scope.$on('docsUploaded', function (event, files) {
            me.showAcceptedTypesMessage = false;
            me.showMergeTypesMessage = false;
            for (var i = 0; i < files.length; i++) {
                me.extension = files[i].name.split('.').pop();
                if (me.acceptedTypes.indexOf(me.extension) >= 0) {
                    me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: true };
                    if (me.mergeTypes.indexOf(me.extension) < 0) {
                        me.newFile.mergeType = false;
                        me.showMergeTypesMessage = true;
                    }
                    me.package.documents.push(me.newFile);
                }
                else {
                    me.showAcceptedTypesMessage = true;
                    $scope.$apply();
                }
            }
            $scope.$apply();
        });

        //TODO(DocMgmt): hardcoding to be removed with enum pattern(?) once available from backend
        me.addSigners = function () {
            me.package.signers = [{ name: "Benjamin Buttons", signerTypeId: "1", authTypeId: "1", email: "bbutton@test.com", phone: "1223232333", signingOrder: "", isGrantPartSigner: false },
                { name: "Sammy Buttons", signerTypeId: "1", authTypeId: "1", email: "sammy@test.comddddddddddddddddddddddddddcxcxcssssssssssssssssssssend", phone: "1223232333", signingOrder: "", isGrantPartSigner: false },
                { name: "Cool CEO Buttons", signerTypeId: "1", authTypeId: "1", email: "ceo@test.com", phone: "1223232333", signingOrder: "", isGrantPartSigner: false },
                { name: "Bobby Green", signerTypeId: "1", authTypeId: "1", email: "bobby@test.com", phone: "1223232333", signingOrder: "", isGrantPartSigner: false }];
            if (me.grantAcceptanceType) {
                me.newSigner = { name: "GRANT PARTICIPANT SIGNER", signerTypeId: "1", signingOrder: "", isGrantPartSigner: true };
                me.package.signers.unshift(me.newSigner);
            }

            if (me.package.setSigningOrder) {
                me.autoAssignSigningOrder();
            }
        };

        //Not currently used but could be in future
        me.getAccessCode = function () {
             signer.accessCode = (Math.floor(100000 + Math.random() * 900000));
        };

        me.evaluateSigningOrder = function (setSigningOrder) {
            if (setSigningOrder) {
                me.autoAssignSigningOrder();
            } else {
                angular.forEach(me.package.signers, function (value, key) {
                    value.signingOrder = "";
                });
            }
        };

        me.autoAssignSigningOrder = function () {
            angular.forEach(me.package.signers, function (value, key) {
                value.signingOrder = key + 1;
            });
        };

        me.orderSigners = function () {
            me.package.signers = $filter('orderBy')(me.package.signers, 'signingOrder');
        };

        me.saveChanges = function () {
            var activeForm = $scope.newPackageForm;
            if (activeForm.$invalid) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                validationService.setFormDirty(activeForm);
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                var savePromise = docMgmtSvc.createPackage(0, me.package);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        alert.type = 'success';
                        alert.message = 'Package created. Uploaded ' + result.recordsChanged + ' documents successfully.';
                        uiAlertsService.addNewAlert(angular.copy(alert));
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                });
            }
        }

        me.cancelChanges = function () {
            //go back to list page
            $state.go("DocumentPackages");
        }
    }
})();