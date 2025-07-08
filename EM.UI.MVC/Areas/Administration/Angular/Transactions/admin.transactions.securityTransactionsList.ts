(function () {
    "use strict";
    angular.module("admin.transactions").controller("adminTransactionsSecurityTransactionsListController", ctrlFn);

    ctrlFn.$inject = ["deleteService", "$state", "transactionSvc", "uiAlertsService", "$confirm", "$q", "$scope", "$uibModal", "$localStorage"];
    function ctrlFn(deleteService, $state, transactionSvc, uiAlertsService, $confirm, $q, $scope, $uibModal, $localStorage: LocalStorageService) {

        var vm = this;
        let userLocalProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;
        let allowMultiCurrency: boolean = userLocalProfile?.companyCurrencySettings?.allowMultiCurrency;
        vm.pageName = "Security Transactions";
        vm.transactionSvc = transactionSvc;
        vm.selectedTransactions = [];
        vm.spinnerStatus = {
            active: false
        };

        vm.columnDefs = [
            { field: "registeredOwner.displayName", displayName: "NAME", visible: true },
            { field: "registeredOwner.equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
            { field: "certificateNumber", displayName: "CERTIFICATE NUMBER", visible: true },
            { field: "issueType", displayName: "ISSUE TYPE", filter: { type: "select" }, visible: true },
            { field: "issueDate", displayName: "ISSUE DATE", cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: true },
            { field: "sharePrice", displayName: "ISSUE PRICE", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.security.stockExchangeCurrency || entity.security.stockExchangeCurrency)', visible: true, filterCellFiltered: true },
            { field: 'security.stockExchangeCurrency', displayName: 'ISSUE PRICE CURRENCY', visible: false }, // for export
            { field: "sharesIssued", displayName: "SHARES ISSUED", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: vm.transactionSvc.formatShareNumber() },
            { field: "security.displaySecurityName", displayName: "SECURITY", visible: true },
            { field: 'tickerSymbol', displayName: 'TICKER SYMBOL', visible: true, type: 'text' },
            { field: "issueStatus", displayName: "STATUS", filter: { type: "select" }, visible: true },
            { field: "certificateLocation", displayName: "CERTIFICATE LOCATION", visible: true }
        ];

        const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
        // When multi-currency is off, take out related columns.
        if (!allowMultiCurrency) {
            const index = columnDefs.findIndex(x => x.field === 'security.stockExchangeCurrency');
            if (index >= 0) columnDefs.splice(index, 1);
        }

        vm.maskingRestrictions = userLocalProfile?.maskingRestrictions;
        if (this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME')) {
            const index = columnDefs.findIndex(x => x.field === 'registeredOwner.displayName');
            if (index >= 0) columnDefs.splice(index, 1);
        }
        if (this.maskingRestrictions.includes('f_PARTICIPANT ID')) {
            const index = columnDefs.findIndex(x => x.field === 'registeredOwner.equityHolderCode');
            if (index >= 0) columnDefs.splice(index, 1);
        }

        var fixedIssueTypes = ['Stock Sale', 'Option Exercise', 'Warrant Exercise', 'Option Repurchase', 'SAR Exercise', 'Restricted Stock', 'Purchase', 'Dividend', 'Transferred Shares'];
        var fixedStatuses = ["Active", "Cancelled", "Repurchased", "Transferred", "Split"];
        var defer = $q.defer();
        var filterOptionsObj = [];
        var filter1 = { id: 'issueType', value: fixedIssueTypes };
        var statusFilters = { id: "issueStatus", value: fixedStatuses };
        filterOptionsObj.push(filter1, statusFilters);
        defer.resolve(filterOptionsObj);
        vm.serverFilters = defer.promise;

        vm.newSecurityIssuance = function () {
            $state.go("Transactions.SecurityTransactions.NewTransaction.SelectSecurityOwner");
        };

        vm.repurchaseSelected = function () {
            if (vm.selectedTransactions.length >= 1) {
                $state.go("Transactions.SecurityTransactions.RepurchaseShares", { selectedTransactions: vm.selectedTransactions });
            }
        };

        vm.transferSelected = function () {
            if (vm.selectedTransactions.length === 1) {
                $state.go("Transactions.SecurityTransactions.TransferShares", { id: vm.selectedTransactions[0].id, selectedTransaction: vm.selectedTransactions[0] });
            }
        };

        vm.cancelSelected = function () {
            var modalInstance = $uibModal.open({
                template: '<div class="modal-header">' +
                    '<h3 class="modal-title">Cancel</h3>' +
                    '</div>' +
                    '<div class="card" ng-form="createNewCancellation">' +
                    '<div class="card-body">' +
                    '<div class="row">' +
                    '<div class="col-sm-offset-1 col-sm-9"><div class="form-group">' +
                    '<label>CANCELLATION DATE</label>' +
                    '<date-picker-input input-id="newCancellationDate" input-name="cancellationDate" date-model="ctrl.cancellationDate" is-required="true">' +
                    '</date-picker-input>' +
                    '</div></div></div>' +
                    '<div class="modal-footer">' +
                    '<button class="btn btn-primary" type="button" ng-click="ctrl.cancelTransactions()">SAVE</button>' +
                    '<button class="btn btn-secondary" type="button" ng-click="ctrl.exit()">CANCEL</button>' +
                    '</div>',

                controller: ["$uibModalInstance", function ($uibModalInstance) {
                    var vm = this;
                    vm.cancellationDate = new Date();
                    vm.cancelTransactions = function () {
                        $uibModalInstance.close(vm.cancellationDate);
                    };
                    vm.exit = function () {
                        $uibModalInstance.dismiss("cancel");
                    };
                }],
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'sm'

            });
            modalInstance.result.then(function (cancellationDate) {
                vm.spinnerStatus.active = true;
                var transactionIds = _.pluck(vm.selectedTransactions, "id");
                var cancelPromise = transactionSvc.cancelSecurityTransaction(transactionIds, cancellationDate);
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "info",
                    message: "Canceling " + vm.selectedTransactions.length + " transactions."
                };
                uiAlertsService.addNewAlert(alert);
                cancelPromise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    var alert = {
                        type: "success",
                        message: "Transactions Cancelled Successfully"
                    };
                    uiAlertsService.addNewAlert(alert);
                });
                cancelPromise.catch(function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                cancelPromise.finally(function () {
                    vm.spinnerStatus.active = false;
                });

            });
        };


        vm.deleteSelected = function () {
            $confirm({ text: "Deleting a security transaction is permanent and cannot be undone. All data associated with the transaction will also be permanently deleted. Continue?" }, { size: "sm" }).then(function () {
                vm.spinnerStatus.active = true;
                var transactionIds = _.pluck(vm.selectedTransactions, "id");
                var deletePromise = transactionSvc.deleteSecurityTransaction(transactionIds);
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "info",
                    message: "Deleting " + vm.selectedTransactions.length + " transactions."
                };
                uiAlertsService.addNewAlert(alert);
                deletePromise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    var alert = {
                        type: "success",
                        message: "Transactions Deleted Successfully"
                    };
                    uiAlertsService.addNewAlert(alert);
                    $state.reload();
                });
                deletePromise.catch(function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                deletePromise.finally(function () {
                    vm.spinnerStatus.active = false;
                });
            });
        };

        vm.uncancelSelected = function () {
            vm.spinnerStatus.active = true;
            var transactionIds = _.pluck(vm.selectedTransactions, "id");
            var uncancelPromise = transactionSvc.uncancelSecurityTransaction(transactionIds);
            uiAlertsService.clearAlerts();
            var alert = {
                type: "info",
                message: "Uncanceling " + vm.selectedTransactions.length + " transactions."
            };
            uiAlertsService.addNewAlert(alert);
            uncancelPromise.then(function () {
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "success",
                    message: "Transactions Uncanceled Successfully"
                };
                uiAlertsService.addNewAlert(alert);
                $state.reload();
            });
            uncancelPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            uncancelPromise.finally(function () {
                vm.spinnerStatus.active = false;
            });
        };

        vm.actionList = [
            {
                displayName: "New Security Issuance",
                action: vm.newSecurityIssuance,
                safeForReadOnly: false
            },
            {
                displayName: "Repurchase Selected Shares",
                action: vm.repurchaseSelected,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Transfer Selected Shares",
                action: vm.transferSelected,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Cancel Selected",
                action: vm.cancelSelected,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Uncancel Selected",
                action: vm.uncancelSelected,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Delete Selected",
                action: vm.deleteSelected,
                disabled: true,
                safeForReadOnly: false
            }

        ];
        vm.onclickfunc = function (rowEntity) {
            $state.go("Transactions.SecurityTransactions.Details", { id: rowEntity.id, securityTranscation: rowEntity });
        };

        vm.dataTransformer = function (data) {
            var newData = [];
            data.forEach(function (row) {
                if (row.issueType === "Purchase") {
                    row.certificateNumber = "Treasury";
                } else if (row.security.certificatePrefix) {
                    row.certificateNumber = row.security.certificatePrefix + (angular.isDefined(row.certificateNumber) ? row.certificateNumber : "");
                }
                newData.push(row);
            });
            return newData;
        };

        vm.reloadData = function () {
            vm.callingDataPagerDirFn();
        };

        vm.setCallingDataPagerFn = function (directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        };

        if ($state.is("Transactions.SecurityTransactions")) {
            vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
                var promise = vm.transactionSvc.getSecurityTransactionsList(pageSize, pageNum, filters, sort);
                return promise;
            };
        } else {
            vm.dataPager = function () {
                var def = $q.defer();
                return def.promise;
            };
        }

        $scope.$watch(function () {
            return vm.selectedTransactions;
        },
            function (newValue) {
                vm.actionList.forEach(function (item) {
                    switch (item.displayName) {
                        case "NEW SECURITY ISSUANCE":
                            break;
                        case "REPURCHASE SELECTED SHARES":
                            var repurchased =
                                _.filter(vm.selectedTransactions, function (transaction: any) { return transaction.certificateNumber === 'Treasury' && transaction.issueType === 'Purchase'; });
                            item.disabled = vm.selectedTransactions.length === 0 ||
                                vm.selectedTransactions.length > 1 ||
                                ["Cancelled", "Repurchased", "Transferred"].indexOf(vm.selectedTransactions[0].issueStatus) >= 0
                                || repurchased.length > 0;
                            break;
                        case "TRANSFER SELECTED SHARES":
                            item.disabled = vm.selectedTransactions.length === 0 || vm.selectedTransactions.length > 1 || vm.selectedTransactions[0].certificateNumber === "Treasury" ||
                                vm.selectedTransactions[0].issueStatus !== "Active";
                            break;
                        case "CANCEL SELECTED":
                            item.disabled = vm.selectedTransactions.length === 0 || vm.selectedTransactions.some(x => x.issueStatus === "Cancelled");
                            break;
                        case "UNCANCEL SELECTED":
                            item.disabled = vm.selectedTransactions.length === 0 || !vm.selectedTransactions.every(x => x.issueStatus === "Cancelled");
                            break;
                        case "DELETE SELECTED":
                            item.disabled = vm.selectedTransactions.length === 0 || vm.selectedTransactions.some(function (elem) { return elem.deleteFlag; });
                            break;
                    }
                });
            });
    }
})();