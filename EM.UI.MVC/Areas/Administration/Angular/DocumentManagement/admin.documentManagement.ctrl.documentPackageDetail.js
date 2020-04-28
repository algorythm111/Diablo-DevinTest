(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackageDetailController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state", "$window", "docMgmtSvc", "$confirm", "uiAlertsService", "validationService", "$filter"];
    function ctrlFn($scope, $localStorage, $state, $window, docMgmtSvc, $confirm, uiAlertsService, validationService, $filter) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

        var me = this;
        uiAlertsService.clearAlerts();

        me.docMgmtSvc = docMgmtSvc;
        me.acceptedTypes = ["htm", "html", "doc", "docx"];
        me.acceptedTypesMessage = "Some of the files you selected cannot be allowed. doc, docx, html, htm files only.";
        me.showAcceptedTypesMessage = false;
        me.clickAddDocumentsMessage = "Click 'Add Document' to add a new document template";
        me.clickAddSignersMessage = "Click 'Add Signer' to add a signer to the workflow";

        me.package = {
            packageName: "",
            packageDescription: "",
            packageTypeId: "1",
            signingDocuments: [],
            supplementalDocuments: [],
            miscDocuments: [],
            signers: [],
            setSigningOrder: false

        };

        me.signingDocumentsSection = {};
        me.signingDocumentsSection.open = true;
        me.supplementalDocumentsSection = {};
        me.supplementalDocumentsSection.open = true;
        me.miscDocumentsSection = {};
        me.miscDocumentsSection.open = true;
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
            { Id: "2", enum: "NeedsToReview", displayValue: "Needs To Review" },
            { Id: "3", enum: "CarbonCopy", displayValue: "Carbon Copy" },
            { Id: "4", enum: "Approver", displayValue: "Approver" },
        ];

        //TODO(DocMgmt): This will be replaced with a backend source when endpoint available
        me.authTypes = [
            { Id: "1", enum: "TwoFactorAuthentication", displayValue: "SMS Two-Factor Authentication" },
            { Id: "2", enum: "AccessCode", displayValue: "Access Code" },
            { Id: "3", enum: "NoAuthentication", displayValue: "No Authentication" },
        ];
        me.deleteSigningFile = function (file) {
            $confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                var index = me.package.signingDocuments.indexOf(file);
                me.package.signingDocuments.splice(index, 1);
            });
        }

        me.deleteSupplementalFile = function (file) {
            $confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                var index = me.package.supplementalDocuments.indexOf(file);
                me.package.supplementalDocuments.splice(index, 1);
            });

        }

        me.deleteMiscFile = function (file) {
            $confirm({ text: 'Deleting this document template cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                var index = me.package.miscDocuments.indexOf(file);
                me.package.miscDocuments.splice(index, 1);
            });
        }

        me.deleteSigner = function (signer) {
            $confirm({ text: 'Deleting this signer cannot be undone.  Continue?' }, { size: 'sm' }).then(function () {
                var index = me.package.signers.indexOf(signer);
                me.package.signers.splice(index, 1);
            });
        }

        me.signingDocumentsSortableOptions = {
            handle: '.documentManagement-myHandle'
        };

        me.supplementalDocumentsSortableOptions = {
            handle: '.documentManagement-myHandle'
        };

        me.miscDocumentsSortableOptions = {
            handle: '.documentManagement-myHandle'
        };

        me.signersSortableOptions = {
            handle: '.documentManagement-myHandle'
        };

        $scope.$on('signingDocsUploaded', function (event, files) {
            me.showAcceptedTypesMessage = false;
            for (var i = 0; i < files.length; i++) {
                me.extension = files[i].name.split('.').pop();
                if (me.acceptedTypes.indexOf(me.extension) >= 0) {
                    me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: true, showMergeTypeOption: true };
                    me.package.signingDocuments.push(me.newFile);
                }
                else {
                    me.showAcceptedTypesMessage = true;
                }
            }
            $scope.$apply();
        });

        $scope.$on('supplementalDocsUploaded', function (event, files) {
                for (var i = 0; i < files.length; i++) {
                    me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: false, showMergeTypeOption: true };
                    me.extension = files[i].name.split('.').pop();   
                    if (me.acceptedTypes.indexOf(me.extension) < 0) {
                        me.newFile.showMergeTypeOption = false;   
                    }
                    me.package.supplementalDocuments.push(me.newFile);
                }
                $scope.$apply();
            });

        $scope.$on('miscDocsUploaded', function (event, files) {
                for (var i = 0; i < files.length; i++) {
                    me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: false, showMergeTypeOption: true };
                    me.extension = files[i].name.split('.').pop();
                    if (me.acceptedTypes.indexOf(me.extension) < 0) {
                        me.newFile.showMergeTypeOption = false;
                    }
                    me.package.miscDocuments.push(me.newFile);
                }
                $scope.$apply();
        });

        me.addSigners = function () {
            me.package.signers = [{ name: "GRANT PARTICIPANT SIGNER", signerTypeId: "1", authTypeId: "1", email: "test@test.commmmmmmmmmmmmmmmmmmmm20mmmmmmmmmmmmmmmmmmm30mmmmmmmmmendhere", phone: "1223232333", accessCode:"", signingOrder: "" },
                { name: "Benjamin Buttons", signerTypeId: "1", authTypeId: "1", email: "bbutton@test.com", phone: "1223232333", accessCode: "", signingOrder: ""},
                { name: "Sammy Buttons", signerTypeId: "1", authTypeId: "1", email: "sammy@test.com", phone: "1223232333", accessCode: "", signingOrder: "" },
                { name: "Cool CEO Buttons", signerTypeId: "1", authTypeId: "1", email: "ceo@test.com", phone: "1223232333", accessCode: "", signingOrder: "" }];
        };

        me.getAccessCode = function (signer) {
            //TODO(Dheeraj): remove hardcoding
            if (signer.authTypeId === '2') {
                //TODO(DocMgmt): This will be replaced with a backend source when endpoint available, if necessary
                signer.accessCode = (Math.floor(100000 + Math.random() * 900000));
            }
        };

        me.evaluateSigningOrder = function (setSigningOrder) {
            if (setSigningOrder) {
                console.log('do nothing');
            } else {
                angular.forEach(me.package.signers, function (value, key) {
                    value.signingOrder = "";
                });
                console.log(me.package.signers);
            }
        };

        me.orderSigners = function () {
            me.package.signers = $filter('orderBy')(me.package.signers, 'signingOrder');
        };

        me.saveChanges = function () {
            var activeForm = $scope.newPackageForm;
            console.log(me.package);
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