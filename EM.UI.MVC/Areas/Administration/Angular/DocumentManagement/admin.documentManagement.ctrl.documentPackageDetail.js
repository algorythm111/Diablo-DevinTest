(function () {
    'use strict';

    angular.module('admin.documentManagement').controller('adminDocumentPackageDetailController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$localStorage", "$state", "$window","docMgmtSvc"];
    function ctrlFn($scope, $localStorage, $state, $window, docMgmtSvc) {

        currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES.DETAIL");

        var me = this;

        me.docMgmtSvc = docMgmtSvc;
        me.acceptedTypes = ["htm", "html", "doc", "docx"];
        me.acceptedTypesMessage = "htm, html, doc, docx files only";
        me.clickAddMessage = "Click 'Add Document' to add a new document template";

        me.signingDocumentsSortedLog = [];
        me.supplementalDocumentsSortedLog = [];
        me.miscDocumentsSortedLog = [];

        me.package = {
            packageName: "",
            packageDescription: "",
            packageTypeId: 0,
            signingDocuments: [],
            supplementalDocuments: [],
            miscDocuments: []
        };

        me.packageTypes = [
            { Id: "1", type: "Grant Acceptance Package" },
            { Id: "2", type: "Exercise Acceptance Package" },
            { Id: "3", type: "Document Signature Pacakge" },
            { Id: "4", type: "Document Distribution Package" }
        ];

        //me.filesList = [];


        me.deleteFile = function (file) {
            var index = me.package.signingDocuments.indexOf(file);
            me.package.signingDocuments.splice(index, 1);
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
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = me.package.supplementalDocuments.map(function (i) {
                    return i.name;
                }).join(', ');
                me.supplementalDocumentsSortedLog.push('Stop: ' + logEntry);
            }
        };

        me.miscDocumentsSortableOptions = {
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
            for (var i = 0; i < files.length; i++) {
                me.extension = files[i].name.split('.').pop();
                if (me.acceptedTypes.indexOf(me.extension) >= 0) {
                    me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType : true };
                    me.package.signingDocuments.push(me.newFile);
                }
                else {
                    me.acceptedTypesMessage = "htm, html, doc, docx files only";
                }
            }
            $scope.$apply();
        });

            $scope.$on('supplementalDocsUploaded', function (event, files) {
                for (var i = 0; i < files.length; i++) {
                    me.extension = files[i].name.split('.').pop();
                    if (me.acceptedTypes.indexOf(me.extension) >= 0) {
                        me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: false };
                        me.package.supplementalDocuments.push(me.newFile);
                    }
                    else {
                        me.acceptedTypesMessage = "htm, html, doc, docx files only";
                    }
                }
                $scope.$apply();
            });

            $scope.$on('miscDocsUploaded', function (event, files) {
                for (var i = 0; i < files.length; i++) {
                    me.extension = files[i].name.split('.').pop();
                    if (me.acceptedTypes.indexOf(me.extension) >= 0) {
                        me.newFile = { name: files[i].name, displayName: "", fileData: files[i], mergeType: false };
                        me.package.miscDocuments.push(me.newFile);
                    }
                    else {
                        me.acceptedTypesMessage = "htm, html, doc, docx files only";
                    }
                }
                $scope.$apply();
            });

        me.saveChanges = function () {
            console.log(me.package);
            docMgmtSvc.uploadDocument(0, me.package);
        }

        me.cancelChanges = function () {
            //go back to list page
            window.location.href = '../Index';
        }


    }
})();