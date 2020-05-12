(function () {
    'use strict';

    angular.module('admin.comms').controller('ogcMainController', dirFn);

    dirFn.$inject = ["ogcService", "$uibModal", "uiAlertsService", "$q", "$confirm", "$window", "$localStorage", "$location", '$state', 'commsSeedCapSvc'];

    function dirFn(ogcService, $uibModal, uiAlertsService, $q, $confirm, $window, $localStorage, $location, $state, commsSeedCapSvc) {
        uiAlertsService.clearAlerts();

        var vm = this;

        vm.$state = $state;
        vm.ogcService = ogcService;
        vm.commsSeedCapSvc = commsSeedCapSvc;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        ogcService.initOptions();

        vm.packageCodeDocuments = [];

        vm.isDeleteDisabled = false;

        vm.grantPackageSection = { open: true };

        vm.grantStatusSection = { open: true };

        vm.spinnerStatus = { active: false };

        vm.showSeedCapitalTab = false;

        vm.toggleAllText = "Collapse All";

        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.grantPackageSection.open = vm.grantStatusSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.grantPackageSection.open = vm.grantStatusSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        };

        vm.selectedPackageCode = null;

        vm.getDocuments = function () {

            vm.ogcService.isInitialized = false;

            // get the documents
            var getPromise = ogcService.getDocuments(vm.selectedPackageCode.id);
            getPromise.then(function (result) {

                var packageCodeDocuments = result.data;
                packageCodeDocuments.documents.forEach(function (document) {
                    document.acceptanceRequired = document.acceptanceRequired ? "Yes" : "No";
                    document.mergeTypeDocument = document.mergeTypeDocument ? "Yes" : "No";
                });
                vm.packageCodeDocuments = packageCodeDocuments;

                // if any grant has been accepted, the documents cannot be removed.
                vm.isDeleteDisabled = vm.packageCodeDocuments.grantPackageAwardCount.numberOfOptions > 0 || vm.packageCodeDocuments.grantPackageAwardCount.numberOfAwards > 0;
                // if any grant has been accepted, cannot create new documents.
                if (vm.safeForReadOnly)
                    vm.actionList[0].disabled = vm.isDeleteDisabled;
                else
                    vm.actionList[0].disabled = false;

                uiAlertsService.clearAlerts();
            });
            getPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            getPromise.finally(function () {
                vm.ogcService.isInitialized = true;
            });

            return getPromise;
        };

        vm.onSelectedCodeChanged = function (callback) {
            vm.getDocumentsAndGrantList()
            .then(function () {
                $location.path("/OGC/Grants/" + vm.selectedPackageCode.id);
            });
            vm.commsSeedCapSvc.getSeedCapitalTransactionsAndOptionsByGrantPackageCode(10, 1, new Date(), vm.selectedPackageCode.id)
                .then(function (data) {
                    if (data.totalResults === 0) {
                        vm.showSeedCapitalTab = false;
                    } else {
                        vm.showSeedCapitalTab = true;
                    }
                });
        };

        vm.getDocumentsAndGrantList = function (callback) {

            var getPromise = vm.getDocuments();
            getPromise.then(function () {
                // set the action list to enabled, and calling the get grant list data pager function
                vm.actionList.forEach(function (action) {
                    if (action !== vm.actionList[0] && vm.safeForReadOnly)
                        action.disabled = false;
                });
            });
            vm.$state.reload('OnlineGrantCommunications.Grants');

            return getPromise;

        };

        vm.addNewDocument = function () {

            uiAlertsService.clearAlerts();

            // confirmation pop up
            var uibModalInsance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Communications/OnlineGrantCommunications/admin.comms.modal.ogcNew.html',
                controller: 'ogcNewController',
                controllerAs: 'ctrl',
                //backdrop: 'static',
                keyboard: false,
                size: 'sm',
                resolve: {
                    grantPackageCodeId: function () {
                        return vm.selectedPackageCode.id;
                    }
                }
            });

            uibModalInsance.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                vm.getDocuments();
            });
        };

        vm.releaseGrantsInPackage = function () {

            vm.ogcService.isInitialized = false;
            vm.spinnerStatus.active = true;
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Releasing all grants in this package.'
            };
            uiAlertsService.addNewAlert(alert);

            var promise = ogcService.releaseGrantPackageCodeForAll(vm.selectedPackageCode.id);
            promise.then(function (result) {

                alert.type = 'success';
                alert.message = 'All grants in this package have been released.';
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                // totango tracking
                if (useTotango) {
                    totango.track("Grant Agreements", totangoModules.grant);
                }
                vm.$state.reload('OnlineGrantCommunications.Grants');
            });
            promise.catch(function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                vm.ogcService.isInitialized = true;
                vm.spinnerStatus.active = false;
            });

        };

        vm.unreleaseAllGrantsInPackage = function () {

            vm.ogcService.isInitialized = false;
            vm.spinnerStatus.active = true;
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Unreleasing all grants in this package.'
            };
            uiAlertsService.addNewAlert(alert);

            var promise = ogcService.unreleaseGrantPackageCodeForAll(vm.selectedPackageCode.id);
            promise.then(function (result) {

                alert.type = 'success';
                alert.message = 'All grants in this package have been unreleased.';
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                vm.$state.reload('OnlineGrantCommunications.Grants');
            });
            promise.catch(function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                vm.ogcService.isInitialized = true;
                vm.spinnerStatus.active = false;
            });

        };

        vm.sendNotificationToNotAccepted = function () {

            uiAlertsService.clearAlerts();

            // confirmation pop up
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Communications/OnlineGrantCommunications/admin.comms.modal.ogcSendNotification.html',
                controller: 'ogcSendNotificationController',
                controllerAs: 'ctrl',
                keyboard: false,
                size: 'medium'
            });

            modalInstance.result.then(function (result) {

                vm.ogcService.isInitialized = false;
                vm.spinnerStatus.active = true;
                uiAlertsService.clearAlerts();
                var alert = {
                    type: 'info',
                    message: 'Sending notification to not accepted.'
                };
                uiAlertsService.addNewAlert(alert);

                var promise = ogcService.sendGrantPackageNotification(result, vm.selectedPackageCode.id);
                promise.then(function (result) {

                    alert.type = 'success';
                    alert.message = 'Notification has been sent.';
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.ogcService.isInitialized = true;
                    vm.spinnerStatus.active = false;
                });
            });
        };

        vm.deleteDocument = function (documentId) {

            $confirm({ text: 'Delete the document? This cannot be reversed.' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                var alert = {
                    type: 'info',
                    message: 'Deleting the document...'
                };
                uiAlertsService.addNewAlert(alert);
                vm.ogcService.isInitialized = false;

                var deletePromise = ogcService.deleteDocument(documentId);
                deletePromise.then(function (result) {
                    alert.type = 'success';
                    alert.message = 'Document has been deleted.';
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    vm.getDocuments();
                });
                deletePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                deletePromise.finally(function () {
                });
            });
        };

        vm.toGrantDetailwithNewTab = function (rowEntity) {

            var url = "/em/Administration/Grants/Detail/" + rowEntity.awardType + "/" + rowEntity.id;
            if (rowEntity && rowEntity.performanceAwardType) {
                url = "/em/Administration/Grants/Detail/" + rowEntity.awardType + "/" + rowEntity.performanceAwardType +  "/" + rowEntity.id;
            } 
            $window.open(url, '_blank');
        };

        // action list to be passed into the list page directive
        vm.actionList = [
            {
                displayName: 'NEW DOCUMENT',
                action: vm.addNewDocument,
                disabled: true,
                safeForReadOnly: false

            },
            {
                displayName: 'RELEASE GRANTS IN PACKAGE FOR VIEWING',
                action: vm.releaseGrantsInPackage,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'UNRELEASE ALL GRANTS IN PACKAGE',
                action: vm.unreleaseAllGrantsInPackage,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'SEND NOTIFICATION TO NOT ACCEPTED',
                action: vm.sendNotificationToNotAccepted,
                disabled: true
            }
        ];
    }

})();