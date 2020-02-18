(function () {
    "use strict";
    angular.module("admin.transactions").controller("adminTransactionsLongSharesController", ctrlFn);

    ctrlFn.$inject = ["$state", "transactionSvc", "uiAlertsService", "$confirm", "$q", "$scope", "$uibModal", "downloadFileSvc"];
    function ctrlFn($state, transactionSvc, uiAlertsService, $confirm, $q, $scope, $uibModal, downloadFileSvc) {

        var vm = this;
        vm.pageName = "Long Shares";
        vm.transactionSvc = transactionSvc;
        vm.downloadFileSvc = downloadFileSvc;
        vm.selectedLongShares = [];
        vm.allLotIdsWithCreatedStatus = [];
        vm.spinnerStatus = { active: false };
        vm.transactionSvc.isInitialized.initialized = false;

        vm.columnDefs = [
            { field: "id",                      displayName: "LOT ID",                 visible: false },
            { field: "equityholdercode",        displayName: "PARTICIPANT ID",       visible: true },
            { field: "name",                    displayName: "NAME",                 visible: true },
            { field: "numberofshares",          displayName: "SHARES HELD",          visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.transactionSvc.formatShareNumber() },
            { field: "sharessold",              displayName: "SHARES SOLD",          visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.transactionSvc.formatShareNumber() },
            { field: "availableshares",         displayName: "SHARES OUTSTANDING",   visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.transactionSvc.formatShareNumber() },
            { field: "costbasis",               displayName: "COST BASIS",           visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: "lotdate",                 displayName: "ISSUE DATE",           visible: true, cellClass: 'grid-align-center',       headerCellClass: 'grid-align-center',              cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date' },
            { field: "status",                  displayName: "STATUS",               visible: true, filter: { type: 'select' } },
            { field: "sourceevent",             displayName: "SOURCE TYPE",          visible: true, filter: { type: 'select' } },
            { field: "sourceid",                displayName: "SOURCE ID",            visible: true },
            { field: "granttype",               displayName: "GRANT TYPE",           visible: true, filter: { type: 'select' } },
            { field: "taxpaymentmethod",        displayName: "TAX PAYMENT METHOD",   visible: true, filter: { type: 'select' } },
            { field: "grantpricepaymentmethod", displayName: "GRANT PAYMENT METHOD", visible: true, filter: { type: 'select' } },
            { field: "securityname",            displayName: "UNDERLYING SECURITY",  visible: false }            
        ];

        vm.deleteSelected = function () {

            $confirm(
                { text: 'Deleting the selected lot(s) cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(function () {
                    vm.spinnerStatus.active = true;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Deleting " + vm.selectedLongShares.length + " lot(s)..."
                    });

                    var deletePromises = [];
                    vm.selectedLongShares.forEach(function (ls) {
                        deletePromises.push(transactionSvc.deleteLots(ls.id));
                    });

                    $q.all(deletePromises).then(function (results) {

                        uiAlertsService.clearAlerts();
                        var deletedCount = 0;
                        results.forEach(function (result) {
                            if (result.successful) {
                                deletedCount += 1;
                            }
                        });
                        var alert = deletedCount === results.length
                            ? {
                                type: "success",
                                message: "Successfully deleted the selected lot(s)."
                            }
                            : {
                                type: "warning",
                                message: "Unable to delete all selected lot(s)."
                            };
                        uiAlertsService.addNewAlert(alert);
                        vm.spinnerStatus.active = false;
                        vm.callingDataPagerDirFn();
                    });
                });
        };

        vm.pushSelectedToBroker = function () {
            var lotids = [];
            vm.selectedLongShares.forEach(function (row) {
                lotids.push(row.id);
            });
            vm.createSharesDepositRequest(lotids);
        };

        vm.pushAllToBroker = function () {
            vm.createSharesDepositRequest(vm.allLotIdsWithCreatedStatus);
        };

        vm.createSharesDepositRequest = function (lotIds) {

            $confirm(
                { text: 'Creating shares deposit request for the selected lot(s) cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(function () {
                    vm.spinnerStatus.active = true;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Creating shares deposit request " + vm.selectedLongShares.length + " lot(s)..."
                    });

                    var sharesDepositPromises = [];
                    sharesDepositPromises.push(transactionSvc.createSharesDepositRequest(lotIds));

                    $q.all(sharesDepositPromises).then(function (result) {

                        var recordCount = (result !== null) ? result[0].recordsChanged : 0;
                        var alert = recordCount === lotIds.length
                            ? {
                                type: "success",
                                message: "Successfully created shares deposit for the selected lot(s)."
                            }
                            : {
                                type: "warning",
                                message: "Unable to create shares deposit for all the selected lot(s)."
                            };

                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                        vm.callingDataPagerDirFn();
                        vm.spinnerStatus.active = false;
                        $state.reload();
                    }, function (err) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(err);
                        vm.spinnerStatus.active = false;
                    });
                });
        };

        vm.exportAll = function () {
            var promise = vm.transactionSvc.ExportAllLongShares();
            promise.then(function (response) {
                // detected octet-stream means I'm receiving a csv.
                if (response.headers !== undefined && response.headers["content-type"] === "application/octet-stream") {
                    var headers = response.headers;
                    var fileName = "downloadAll.csv";
                    var contentType = headers["content-type"];
                    vm.downloadFileSvc.downloadFile(response.data, fileName, contentType);
                    return;
                }
            });
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        };

        vm.actionList = [
            {
                displayName: 'Push Selected Created to Broker',
                action: vm.pushSelectedToBroker,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: 'Push All Created to Broker',
                action: vm.pushAllToBroker,
                safeForReadOnly: false
            },
            {
                displayName: "Delete Selected",
                action: vm.deleteSelected,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Export All",
                action: vm.exportAll,
                safeForReadOnly: false
            }
        ];

        vm.onclickfunc = function (rowEntity) {
            $state.go("Transactions.LongShares.Details", { id: rowEntity.id });
        };

        vm.dataTransformer = function (data) {
            var newData = [];
            data.forEach(function (row) {
                newData.push(row);
            });
            return newData;
        };

        var dataPromise = vm.transactionSvc.getLongSharesList();
        vm.datasourcePromise = dataPromise;
        vm.datasourcePromise.then(function (result) {
            result.data.forEach(function (item) {
                item.id = item.lotid;
                if (item.status !== "Created" || item.sourceevent === "OptionExercise") {
                    item.isCheckboxRemoved = true;
                }
                else {
                    vm.allLotIdsWithCreatedStatus.push(item.lotid);
                }                
            });
            vm.transactionSvc.isInitialized.initialized = true;
        });

        $scope.$watch(function () {
            return vm.selectedLongShares;
        }, function () {

            vm.actionList.forEach(function (item) {
                switch (item.displayName) {
                    case "PUSH SELECTED CREATED TO BROKER":
                        item.disabled = vm.selectedLongShares.length === 0;
                        break;
                    case "DELETE SELECTED":
                        item.disabled = vm.selectedLongShares.length === 0;
                        break;
                }
            });
        });
    }
})();