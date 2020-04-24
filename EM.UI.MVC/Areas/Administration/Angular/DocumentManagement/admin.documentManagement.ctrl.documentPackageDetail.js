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

        me.sortingLog = [];

        me.package = {
            packageName: "",
            packageDescription: "",
            packageTypeId: 0,
            files : []
        };

        me.packageTypes = [
            { Id: "1", type: "Grant Acceptance Package" },
            { Id: "2", type: "Exercise Acceptance Package" },
            { Id: "3", type: "Document Signature Pacakge" },
            { Id: "4", type: "Document Distribution Package" }
        ];

        me.filesList = [];

        me.files = [];

        me.deleteFile = function (file) {
            var index = me.filesList.indexOf(file);
            me.filesList.splice(index, 1);
        }

        me.sortableOptions = {
            stop: function (e, ui) {
                // this callback has the changed model
                var logEntry = me.filesList.map(function (i) {
                    return i.name;
                }).join(', ');
                me.sortingLog.push('Stop: ' + logEntry);
            }
        };

        $scope.$on('signningDocsUploaded', function (event, files) {
            me.package.files = files;
            for (var i = 0; i < files.length; i++) {
                me.extension = files[i].name.split('.').pop();
                if (me.acceptedTypes.indexOf(me.extension) >= 0) {
                    me.newFile = { name: files[i].name, fileData: files[i] };
                    me.filesList.push(me.newFile);
                }
                else {
                    me.acceptedTypesMessage = "htm, html, doc, docx files only";
                }
            }
            $scope.$apply();
        });

        me.saveChanges = function () {
            //me.package.files = angular.copy(me.filesList);
            me.package.files = me.filesList;
            console.log(me.package);
            docMgmtSvc.uploadDocument(0, me.package);
        }

        me.cancelChanges = function () {
            //go back to list page
            window.location.href = '../Index';
        }


    }
})();