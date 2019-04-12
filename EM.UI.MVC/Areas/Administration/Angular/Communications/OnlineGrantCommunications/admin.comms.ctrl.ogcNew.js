(function () {
    'use strict';

    angular.module('admin.comms').controller('ogcNewController', dirFn);

    dirFn.$inject = ["ogcService", "commsMainSvc", "$uibModalInstance", "grantPackageCodeId", "validationService", "$scope"];

    function dirFn(ogcService, commsMainSvcs, $uibModalInstance, grantPackageCodeId, validationService, $scope) {
        var vm = this;

        vm.cancel = function () {

            $uibModalInstance.dismiss();
        }

        vm.alerts = [];

        vm.ogcDocument = {
            "id": 0,
            "companyId": 0,
            "documentCode": "",
            "documentName": "",
            "fileName": "",
            "publicFlag": false,
            "acceptanceRequired": false,
            "mergeTypeDocument": false,
            "isSecurityCertificate": false,
            "isSecurityIssueCertificate": false,
            "effectiveDate": null,
            "lastModified": null,
            "category": {
                "id": 1,
                "category": "Participant",
                "prefix": "PART"
            },
            "links": [
                {
                    "id": 0,
                    "type": "grantpackage",
                    "name": "",
                    "description": ""
                }
            ],
            "file": null
        }


        vm.loadedFile = null;

        vm.save = function () {

            vm.alerts = [];
            var alert = {};

            // validation
            if (!vm.ogcDocument.documentName) {
                alert.type = "danger";
                alert.message = "Document name is required.";
                vm.alerts.push(alert);
                validationService.setFormDirty($scope.newDocumentForm);
                return;
            }

            if (!vm.ogcDocument.file.theFile) {
                alert.type = "danger";
                alert.message = "Please choose a file.";
                vm.alerts.push(alert);
            }
            else { // which means it is an accepted file type

                // setting the docuemnt info
                vm.ogcDocument.links[0].id = grantPackageCodeId;
                vm.ogcDocument.effectiveDate = new Date();
                vm.ogcDocument.lastModified = new Date();
                vm.ogcDocument.fileName = vm.ogcDocument.file.theFile.files[0].name;
                var postPromise = ogcService.uploadDocument(0, vm.ogcDocument);
                postPromise.then(function() {
                    alert.type = 'success';
                    alert.message = 'The document has been saved successfully.';
                    $uibModalInstance.close(alert);
                });
                postPromise.catch(function(err) {
                    vm.alerts = [];
                    alert.type = "danger";
                    alert.message = err.data.errors[0];
                    //err.data.errors[0]
                    vm.alerts.push(alert);

                });
            }

        }

        vm.acceptedTypes = { types: [] };

        vm.resetFile = function () {

            if (vm.ogcDocument.mergeTypeDocument) {
                vm.acceptedTypes.types = ["htm", "html", "doc", "docx"];
            } else {
                vm.acceptedTypes.types = [];
            }

        }




    }


})();