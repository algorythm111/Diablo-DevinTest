(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsViewGrantPackageController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "$scope", "grantService", "packageCodeId", "$q", "modalAlertService", "$localStorage", "downloadFileSvc"];
    function ctrlFn($uibModalInstance, $scope, grantService, packageCodeId, $q, modalAlertService, $localStorage, downloadFileSvc) {
        modalAlertService.clearAlerts();

        var alert = { type: "", message: "" };
        var vm = this;
        vm.grantService = grantService;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.equityResidenceInfo = {};
        vm.documentList = [];
        vm.isLoadingModal = false;
        var grantActionSetup = vm.grantService.grantPackageModels.grantActionSetup;
        vm.showAcceptForPart = grantActionSetup === "Acceptance Requested" || grantActionSetup === "Acceptance Required";

        function initData() {
            vm.isLoadingModal = true;
            var promises = {};
            promises.getDocumentPromise = grantService.getDocuments(packageCodeId);
            promises.getAddressPromise = grantService.getResidenceAddressHistory(grantService.grant.equityHolder.id);
            $q.all(promises).then(function (results) {
                vm.documentList = results.getDocumentPromise.data.documents;
                vm.equityResidenceInfo = results.getAddressPromise.data.reduce(function (result, current) { return new Date(result.asOfDate) > new Date(current.asOfDate) ? result : current; }, '');
                vm.isLoadingModal = false;
            }, function (err) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert(err);
                vm.isLoadingModal = false;
            });
        }

        initData();

        vm.exitModal = function () {
            $uibModalInstance.dismiss();
        }

        vm.viewDownloadDocument = function (documentId, isMergeType) {
            vm.isLoadingModal = true;
            modalAlertService.clearAlerts();

            var getPromise = vm.grantService.getDocumentFile(documentId, true, vm.grantService.grant.id, vm.grantService.grant.awardType);
            getPromise.then(function (data) {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];
                downloadFileSvc.downloadFile(data.data, fileName, contentType, isMergeType);
            });
            getPromise.catch(function() {
                modalAlertService.createErrorAlert("Error getting the document.");

            });
            getPromise.finally(function() {
                vm.isLoadingModal = false;
            });

        }

        // actionSetupCode: 1 = acknowledged, 2 = accepted, 3 = declined
        vm.takeGrantActionForParticiapnt = function (actionStatusCode) {

            vm.isLoadingModal = true;
            modalAlertService.clearAlerts();
            alert.type = "info";
            alert.message = "Saving...";
            modalAlertService.addNewAlert(alert);

            var promise = updateMethodCaller(vm.grantService.grant.awardType, vm.grantService.grantId, vm.grantService.grantPackageModels.specialInstructions, actionStatusCode);
            promise.then(function (result) {
                if (result.successful) {
                    alert.type = "success";
                    if (actionStatusCode === 1) {
                        alert.message = "Grant acknowledged successfully.";
                    } else if (actionStatusCode === 2) {
                        alert.message = "Grant accepted successfully.";
                        vm.grantService.grant.isGrantActionStatusAccepted = true;
                    } else if (actionStatusCode === 3) {
                        alert.message = "Grant declined successfully.";
                    }

                    vm.grantService.grantPackageModels.shouldUpdatePackageData = true;

                    var promises = {};

                    // if actin setup is not none, will activate the grant
                    if (vm.grantService.grant.grantActionSetup !== "None") {
                        promises.activateGrantPromise = activateMethodCaller(vm.grantService.grant.awardType, vm.grantService.grantId);
                    }

                    promises.responsePromise = responseMethodCaller(vm.grantService.grant.awardType, vm.grantService.grantId, vm.grantService.grantPackageModels.specialInstructions, actionStatusCode);

                    $q.all(promises).then(function (results) {
                        if (results.activateGrantPromise && results.activateGrantPromise.successful) {
                            vm.grantService.grant.grantStatus = "Active";
                        }
                        var packageResponse = results.responsePromise.data;
                        vm.grantService.grantPackageModels.grantActionStatus = packageResponse.grantActionStatus;
                        vm.grantService.grantPackageModels.grantActionStatusChangedBy = packageResponse.grantActionStatusChangedBy;
                        vm.grantService.grantPackageModels
                            .grantActionStatusChangedByName = packageResponse.grantActionStatusChangedByName;
                        vm.grantService.grantPackageModels
                            .grantActionStatusChangedByDate = moment(new Date(packageResponse.grantActionStatusChangedByDate))
                            .format('MM/DD/YYYY h:mm a');
                        vm.isLoadingModal = false;
                    }, function (err) {
                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert(err);
                        vm.isLoadingModal = false;
                    });

                } else {
                    alert.type = "danger";
                    alert.message = "Unable to take the grant action.";
                    modalAlertService.clearAlerts();
                    modalAlertService.addNewAlert(alert);
                    vm.isLoadingModal = false;
                }
            });
            promise.catch(function (err) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert(err);
                vm.isLoadingModal = false;
            });
        }

        function updateMethodCaller(grantType, grantId, instructionCode, actionStatusCode) {

            if (grantType === 'ISO' || grantType === 'NQSO' || grantType === 'SSAR' || grantType === 'CSAR' || grantType === 'PNQ') {
                return grantService.updateGrantActionStatusForOption(grantId, { specialInstructionsCode: instructionCode }, actionStatusCode);
            }
            else {
                return grantService.updateGrantActionStatusForRs(grantId, { specialInstructionsCode: instructionCode }, actionStatusCode);
            }
        };

        function responseMethodCaller(grantType, grantId, instructionCode, actionStatusCode) {
            if (grantType === 'ISO' || grantType === 'NQSO' || grantType === 'SSAR' || grantType === 'CSAR' || grantType === 'PNQ') {
                return grantService.getGrantPackageResponseForOption(grantId, { specialInstructionsCode: instructionCode }, actionStatusCode);
            }
            else {
                return grantService.getGrantPackageResponseForRs(grantId, { specialInstructionsCode: instructionCode }, actionStatusCode);
            }
        };

        function activateMethodCaller(grantType, grantId) {
            if (grantType === 'ISO' || grantType === 'NQSO' || grantType === 'SSAR' || grantType === 'CSAR' || grantType === 'PNQ') {
                return grantService.activateOption(grantId);
            }
            else {
                return grantService.activateRS(grantId);
            }
        }


    }


})();