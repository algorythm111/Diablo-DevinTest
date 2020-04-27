(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackageDetailController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state", "$window", "docMgmtSvc", "$confirm", "uiAlertsService", "validationService"];
    function ctrlFn($scope, $localStorage, $state, $window, docMgmtSvc, $confirm, uiAlertsService, validationService) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

        var me = this;
        uiAlertsService.clearAlerts();

        me.docMgmtSvc = docMgmtSvc;
        me.acceptedTypes = ["htm", "html", "doc", "docx"];
        me.acceptedTypesMessage = "Some of the files you selected cannot be allowed. doc, docx, html, htm files only.";
        me.showAcceptedTypesMessage = false;
        me.clickAddMessage = "Click 'Add Document' to add a new document template";

        me.signingDocumentsSortedLog = [];
        me.supplementalDocumentsSortedLog = [];
        me.miscDocumentsSortedLog = [];

        me.package = {
            packageName: "",
            packageDescription: "",
            packageTypeId: "1",
            signingDocuments: [],
            supplementalDocuments: [],
            miscDocuments: []
        };

        //DEVNOTE: This will be replaced with a backend source when endpoint available
        me.packageTypes = [
            { Id: "1", type: "Grant Acceptance Package" },
            { Id: "2", type: "Exercise Acceptance Package" },
            { Id: "3", type: "Document Signature Pacakge" },
            { Id: "4", type: "Document Distribution Package" }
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

        me.signingDocumentsSortableOptions = {
            handle: '.myHandle',
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = me.package.signingDocuments.map(function (i) {
                    return i.name;
                }).join(', ');
                me.signingDocumentsSortedLog.push('Stop: ' + logEntry);
            }
        };

        me.supplementalDocumentsSortableOptions = {
            handle: '.myHandle',
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = me.package.supplementalDocuments.map(function (i) {
                    return i.name;
                }).join(', ');
                me.supplementalDocumentsSortedLog.push('Stop: ' + logEntry);
            }
        };

        me.miscDocumentsSortableOptions = {
            handle: '.myHandle',
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = me.package.miscDocuments.map(function (i) {
                    return i.name;
                }).join(', ');
                me.miscDocumentsSortedLog.push('Stop: ' + logEntry);
            }
        };

        $scope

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
                var savePromise = docMgmtSvc.uploadDocument(0, me.package);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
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