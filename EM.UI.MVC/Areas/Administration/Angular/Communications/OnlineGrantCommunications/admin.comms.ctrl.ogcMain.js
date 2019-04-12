(function () {
    'use strict';

    angular.module('admin.comms').controller('ogcMainController', dirFn);

    dirFn.$inject = ["ogcService", "$uibModal", "uiAlertsService", "$q", "$confirm", "$window", "$localStorage"];

    function dirFn(ogcService, $uibModal, uiAlertsService, $q, $confirm, $window, $localStorage) {

        uiAlertsService.clearAlerts();

        var vm = this;

        vm.ogcService = ogcService;

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        ogcService.initOptions();

        vm.packageCodeDocuments = [];
        vm.isDeleteDisabled = false;

        vm.grantPackageSection = { open: true };
        vm.grantStatusSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function() {
            if (vm.toggleAllText === "Collapse All") {
                vm.grantPackageSection.open = vm.grantStatusSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.grantPackageSection.open = vm.grantStatusSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }
    
        vm.selectedPackageCode = null;

        vm.getDocuments = function() {
            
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
        }

        vm.getDocumentsAndGrantList = function (callback) {

            var getPromise = vm.getDocuments();
            getPromise.then(function () {
                // set the action list to enabled, and calling the get grant list data pager function
                vm.actionList.forEach(function (action) {
                    if (action != vm.actionList[0] && vm.safeForReadOnly)
                        action.disabled = false;
                });
                vm.callingDataPagerFn();
            });
            return getPromise;

        }

        // list page variables
        vm.pageName = "Grants";
        vm.selectedGrants = { rows: [] };
        vm.callingDataPagerFn = null;
        vm.setCallingDataPagerFn = function(dirFn) {
            vm.callingDataPagerFn = dirFn;
        }

        vm.spinnerStatus = {
            active: true
        }

        vm.dataPager = function (pageSize, pageNum) {

            var deferredValue = $q.defer();
            if (vm.selectedPackageCode !== null && angular.isObject(vm.selectedPackageCode)) { 

                var filters = JSON.stringify({ grantPackageCode: [vm.selectedPackageCode.value] });

                var promise1 = vm.ogcService.getOptionGrants(pageSize, pageNum, filters, true);
                var promise2 = vm.ogcService.getPerformanceGrants(pageSize, pageNum, filters, true);
                var promise3 = vm.ogcService.getRestrictedAwards(pageSize, pageNum, filters, true);
                var promise4 = vm.ogcService.getPerformanceRestrictedAwards(pageSize, pageNum, filters, true);

                $q.all([promise1, promise2, promise3, promise4]).then(function (values) {
                    var combined = { data: [], totalResults: 0 };
                    var datas = _.union(values[0].data, values[1].data, values[2].data, values[3].data);
                    combined.data = datas;
                    combined.totalResults = values[0].totalResults + values[1].totalResults + values[2].totalResults + values[3].totalResults;

                    deferredValue.resolve(combined);
                });
            }

            return deferredValue.promise;
            
        }

        vm.actionStatusGridOptions = {};

        vm.columnDefs = [
            {
                field: "equityHolder.displayName", displayName: "NAME", enableColumnMenu: false,  enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "equityHolder.equityHolderCode", displayName: "PARTICIPANT ID", enableColumnMenu: false,  enableCellEdit: false, type: "number", minWidth: 150
            },
            {
                field: "grantNumberWithPrefixAndSuffix", displayName: "GRANT NUMBER", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "awardType", displayName: "GRANT TYPE", enableColumnMenu: false,  enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "grantDate", displayName: "GRANT DATE", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy",  enableCellEdit: false,
                type: "date", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150
            },
            {
                field: "sharesGranted", displayName: "SHARES GRANTED", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', minWidth: 150
            },
            {
                field: "grantActionSetup", displayName: "GRANT ACTION SETUP", enableColumnMenu: false,  enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "grantActionStatus", displayName: "GRANT ACTION STATUS", enableColumnMenu: false,  enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "visibleToParticipant", displayName: "RELEASED", enableColumnMenu: false,  enableCellEdit: false, type: "text", minWidth: 150
            }
        ];

        // transforms the list page data after it has been received by the list page directive
        vm.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                item.visibleToParticipant = item.visibleToParticipant ? 'Yes' : 'No';
                newData.push(item);
            });
            return newData;
        }

        vm.addNewDocument = function() {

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
            }
            uiAlertsService.addNewAlert(alert);

            var promise = ogcService.releaseGrantPackageCodeForAll(vm.selectedPackageCode.id);
            promise.then(function(result) {

                alert.type = 'success';
                alert.message = 'All grants in this package have been released.';
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                // totango tracking
                if (useTotango) {
                    totango.track("Grant Agreements", totangoModules.grant);
                }

                vm.callingDataPagerFn();
            });
            promise.catch(function(err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function() {
                vm.ogcService.isInitialized = true;
                vm.spinnerStatus.active = false;
            });

        }


        vm.unreleaseAllGrantsInPackage = function () {

            vm.ogcService.isInitialized = false;
            vm.spinnerStatus.active = true;
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Unreleasing all grants in this package.'
            }
            uiAlertsService.addNewAlert(alert);

            var promise = ogcService.unreleaseGrantPackageCodeForAll(vm.selectedPackageCode.id);
            promise.then(function (result) {

                alert.type = 'success';
                alert.message = 'All grants in this package have been unreleased.';
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                vm.callingDataPagerFn();
            });
            promise.catch(function (err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                vm.ogcService.isInitialized = true;
                vm.spinnerStatus.active = false;
            });

        }

        vm.resetSelectedGrantStatus = function () {

            vm.spinnerStatus.active = true;
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'info',
                message: 'Resetting the selected grant(s).'
            }
            uiAlertsService.addNewAlert(alert);

            var promises = [];
            vm.selectedGrants.rows.forEach(function(grant) {
                promises.push(ogcService.resetStatusMethodCaller(grant.awardType, grant.id));
            });

            $q.all(promises).then(function(results) {

                var selectedRowsNum = vm.selectedGrants.rows.length; // store the num because vm.selectedGrants.rows will be empty after delete
                var successCount = 0;
                results.forEach(function(result) {
                    if (result.successful) {
                        successCount++;
                    }
                });

                var getPromise = vm.getDocumentsAndGrantList();
                getPromise.then(function() {
                    alert = successCount === selectedRowsNum
                        ? { type: 'success', message: 'All the selected grant status have been reset.' }
                        : { type: 'warning', message: 'Unable to reset all the selected grant status.' };

                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                });

                vm.spinnerStatus.active = false;

            }, function(err) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(err);
                vm.spinnerStatus.active = false;
            });
        }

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

            modalInstance.result.then(function(result) {

                vm.ogcService.isInitialized = false;
                vm.spinnerStatus.active = true;
                uiAlertsService.clearAlerts();
                var alert = {
                    type: 'info',
                    message: 'Sending notification to not accepted.'
                }
                uiAlertsService.addNewAlert(alert);

                var promise = ogcService.sendGrantPackageNotification(result, vm.selectedPackageCode.id);
                promise.then(function(result) {

                    alert.type = 'success';
                    alert.message = 'Notification has been sent.';
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                });
                promise.catch(function(err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function() {
                    vm.ogcService.isInitialized = true;
                    vm.spinnerStatus.active = false;
                });
            });
        }

        vm.deleteDocument = function (documentId) {

            $confirm({ text: 'Delete the document? This cannot be reversed.' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                var alert = {
                    type: 'info',
                    message: 'Deleting the document...'
                }
                uiAlertsService.addNewAlert(alert);
                vm.ogcService.isInitialized = false;

                var deletePromise = ogcService.deleteDocument(documentId);
                deletePromise.then(function(result) {
                    alert.type = 'success';
                    alert.message = 'Document has been deleted.';
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    vm.getDocuments();
                });
                deletePromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                deletePromise.finally(function() {
                });
            });
        }

        vm.toGrantDetailwithNewTab = function (rowEntity) {

            var url = "/em/Administration/Grants/Detail/" + rowEntity.awardType + "/" + rowEntity.id;
            $window.open(url, '_blank');
        }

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