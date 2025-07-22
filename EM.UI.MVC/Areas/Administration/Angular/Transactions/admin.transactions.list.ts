(function () {

    angular.module('admin.transactions').controller('adminTransactionsListController', ctrlFn);
    ctrlFn.$inject = [
        "transactionSvc", "transactionsGatewaySvc", "$state", "$stateParams", "$q", "deleteService", "uiAlertsService",
        "$confirm", "$scope", "$sessionStorage", "$window", "$timeout", "$localStorage", "roleEnum", "uiMessageProvider"
    ];

    function ctrlFn(transactionSvc,
        transactionsGatewaySvc,
        $state,
        $stateParams,
        $q,
        deleteService,
        uiAlertsService,
        $confirm,
        $scope,
        $sessionStorage,
        $window,
        $timeout,
        $localStorage,
        roleEnum,
        uiMessageProvider) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.pageName = 'Transactions';
        vm.transactionSvc = transactionSvc;
        vm.transGateway = transactionsGatewaySvc;
        vm.spinnerStatus = {
            active: false
        }
        vm.equityHolderIds = null;
        vm.isLoaded = true;
        vm.storage = $sessionStorage;
        vm.selectedTransactions = [];
        vm.justAddedGrantIdsToStorage = false;
        vm.showPIU = $localStorage.userProfileLocal.showPIU;
        var fixedAwardTypes = [
            'NQSO', 'ISO', 'CSAR', 'SSAR', 'PNQ', 'RSU', 'RSA', 'RSP', 'CRSU', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM', 'PSUB',
            'PSUM'
        ];
        var fixedEventTypes = [
            'Stock Option Exercise',
            'Normal Vesting w/ Release',
            'Vesting w/ Deferral',
            'Deferred Release',
            'PSU Performance Payment',
            'RSA, PSS, RSP 83(b) Election',
            'Cash Payout Time Based',
            'Cash Payout Performance Based',
            'Dividend Payout - DIVI',
            'Dividend Payout - OI',
            'RSU/ DSU -  Retirement Eligibility Date',
            'RSU/ DSU - Vest w/Release after Retirement Eligibility Date',
            'RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date',
            'Vest with Release after 83b'
        ];
        if (vm.showPIU) {
            fixedAwardTypes.push("PIU");
            fixedEventTypes.push('PIU Repurchase');
        }
        if (vm.transactionSvc.enableRetirementEligibilityRule) {
            fixedEventTypes.push('RSA - Retirement Eligibility Date');
            fixedEventTypes.push('RSA - Vest w/Release after Retirement Eligibility Date');
        }
        var fixedExerciseStatus = ["Modeled", "Elected", "Transacted", "Settled", "Final", "Cancelled", "Pending"];

        var defer = $q.defer();
        var filterOptionsObj = [];
        var filter1 = { id: 'awardType', value: fixedAwardTypes };
        var filter2 = { id: 'transactionType', value: fixedEventTypes };
        filterOptionsObj.push(filter1);
        filterOptionsObj.push(filter2);
        filterOptionsObj.push({
            id: "exerciseStatus",
            value: fixedExerciseStatus
        });
        filterOptionsObj.push({
            id: "awardPaymentMethod",
            value: [
                "Cash/Check",
                "From Account",
                "Payroll Withholding",
                "Loan",
                "Sell to Cover",
                "Withhold to Cover",
                "Stock Swap",
                "Sell All",
                "Sell Remaining",
                "From Sale Proceeds"
            ]
        });
        filterOptionsObj.push({
            id: "taxPaymentMethod",
            value: [
                "Cash/Check",
                "From Account",
                "Payroll Withholding",
                "Loan",
                "Sell to Cover",
                "Withhold to Cover",
                "Stock Swap",
                "Sell All",
                "From Sale Proceeds"
            ]
        });
        defer.resolve(filterOptionsObj);
        vm.serverFilters = defer.promise;

        vm.columnDefs = [
            { field: "sequenceNumber", displayName: "SEQUENCE NUMBER", visible: false },
            { field: 'equityHolder.displayName', displayName: 'NAME', visible: true },
            { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
            { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'plan', displayName: 'PLAN', visible: true },
            { field: 'tickerSymbol', displayName: 'TICKER SYMBOL', visible: true },
            { field: 'awardType', displayName: 'GRANT TYPE', filter: { type: 'select' }, visible: true },
            { field: "clientSequenceNumber", displayName: "CLIENT EXERCISE ID", visible: false },
            { field: 'grantDate', displayName: 'GRANT DATE', type: 'date', cellFilter: 'companyDate', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'grantPriceInput.value', displayName: 'GRANT PRICE INPUT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.grantPriceInput.currency || entity.grantPriceInput.currency)', filterCellFiltered: true },
            { field: 'grantPriceInput.currency', displayName: 'GRANT PRICE INPUT CURRENCY', visible: false, }, // for export
            { field: 'grantPrice', displayName: 'GRANT PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)', filterCellFiltered: true },
            { field: 'stockExchangeCurrency', displayName: 'GRANT PRICE CURRENCY', visible: false, }, // for export
            { field: 'sharesGranted', displayName: 'SHARES GRANTED', cellFilter: vm.transactionSvc.formatShareNumber(), cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true },
            { field: 'transactionType', minWidth: 200, displayName: 'EVENT TYPE', filter: { type: 'select' }, visible: true },
            { field: 'exerciseStatus', displayName: 'STATUS', filter: { type: 'select' }, visible: true },
            { field: 'eventDate', displayName: 'EVENT DATE', cellFilter: 'companyDate', filterCellFiltered: true, visible: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'eventShares', displayName: 'EVENT SHARES', cellFilter: vm.transactionSvc.formatShareNumber(), cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true },
            { field: "transactionReferenceId", displayName: "TRANSACTION ID", visible: false },
            { field: "awardPaymentMethod", displayName: "GRANT PRICE PAYMENT METHOD", filter: { type: 'select' }, visible: false },
            { field: "taxPaymentMethod", displayName: "TAX PAYMENT METHOD", filter: { type: 'select' }, visible: false }
        ];

        // to remove grantPriceInput.value, grantPriceInput.currency, and stockExchangeCurrency columns from columnDefs if allowMultiCurrency is off
        const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
        function removeMulticurrencyFields(field: string) {
            const idx = columnDefs.findIndex(x => x.field === field)
            if (idx !== -1) {
                columnDefs.splice(idx, 1)
            }
        }

        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;

        if(this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME'))
        {
            removeMulticurrencyFields('equityHolder.displayName');
        }

        if(this.maskingRestrictions.includes('f_PARTICIPANT ID'))
        {
            removeMulticurrencyFields('equityHolder.equityHolderCode');
        }

        if (!$localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency) {
            removeMulticurrencyFields('grantPriceInput.value');
            removeMulticurrencyFields('grantPriceInput.currency');
            removeMulticurrencyFields('stockExchangeCurrency');
        }

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        vm.beforeDeleteSelected = function () {
            var hasActiveLots = vm.selectedTransactions
                .filter(function (t) {
                    return t.hasLongSharesLots === true;
                })
                .length > 0;

            uiAlertsService.clearAlerts();
            if (hasActiveLots) {
                uiAlertsService.addNewAlert({
                    type: 'warning',
                    message: uiMessageProvider.ActiveLotsWarning
                });
            }
            else {
                vm.deleteSelected();
            }
        };

        vm.deleteSelected = function () {
            var confirmMessage = 'Deleting the selected transaction(s) cannot be reversed. Continue?';
            if (vm.isLongSharesEnabled()) {
                confirmMessage = 'Deleting the selected transaction(s) cannot be reversed. Long Share lots associated with this transaction will also be deleted.';
            }

            $confirm(
                { text: confirmMessage },
                { size: 'sm' })
                .then(function () {
                    vm.spinnerStatus.active = true;
                    uiAlertsService.clearAlerts();
                    var hasProration = vm.selectedTransactions.some(function (transaction) {
                        return transaction.grantHasTerminationWithProration;
                    });

                    if (hasProration) {
                        uiAlertsService.addNewAlert({
                            type: "danger",
                            message: "Prorations applied; deletion of this transaction is prohibited."
                        });
                        vm.spinnerStatus.active = false;
                        return;  
                    }

                    uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Deleting " + vm.selectedTransactions.length + " transaction(s)..."
                    });
                    var deletePromises = [];
                    vm.selectedTransactions.forEach(function (transaction) {
                        if (transaction.transactionListType === "RS Event" || transaction.transactionListType === "Performance Event" || (transaction.transactionListType.indexOf("PIU Event") > -1 && transaction.transactionType !== "PIU Repurchase")) {
                            deletePromises.push(transactionSvc.deleteTaxableEvents(transaction.id));
                        } else if (transaction.transactionListType === "PIU Repurchase") {
                            deletePromises.push(transactionSvc.deletePiuRepurchase(transaction.id));
                        } else {
                            deletePromises.push(transactionSvc.deleteExercise(transaction.id));
                        }
                    });

                    $q.all(deletePromises).then(function (results) {

                        uiAlertsService.clearAlerts();
                        var deletedCount = 0;
                        results.forEach(function (result) {
                            if (result.successful) {
                                deletedCount += 1;
                            }
                        });
                        let alert;


                        if (deletedCount === results.length) {
                            alert = {
                                type: "success",
                                message: "Successfully deleted the selected transaction(s)."
                            };
                        } else {
                            alert = {
                                type: "warning",
                                message: "Unable to delete all selected transaction(s)."
                            };
                        }


                        uiAlertsService.addNewAlert(alert);
                        vm.callingDataPagerDirFn();
                    }, function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    }).finally(function () {
                        vm.spinnerStatus.active = false;
                    });
                });
        }

        vm.newTransaction = function () {
            $state.go("Transactions.EquityTransactions.NewTransaction");
        }
        vm.viewGrants = function () {
            if (vm.selectedTransactions.length > 0) {
                vm.storage["grant_ids"] = _.pluck(vm.selectedTransactions, "grantId");
                vm.justAddedGrantIdsToStorage = true;
            }
            window.location.href = "/em/Administration/Grants/Index";
        }

        vm.newRSEvent = function () {
            window.location.href = "/em/Administration/Grants/ViewProcessEvents#/RS";
        }

        vm.newPerformanceEvent = function () {
            window.location.href = "/em/Administration/Grants/ViewProcessEvents#/Performance";
        }

        vm.newPiuEvent = function () {
            window.location.href = '/em/Administration/Grants/ViewProcessEvents#/ProfitInterest';
        }

        vm.viewRelatedParticipant = function () {
            window.location.href = '/em/Administration/Participants/Detail/' + vm.selectedTransactions[0].equityHolder.id;
        }

        // isAdvisorRole is a boolean flag that will only be true if the current user's role is
        // 'Advisor'. the flag is used to make the 'New Option Exercise' action "safe for readonly";
        // i.e. allow users in the Advisor role to create new option exercises. 
        var isAdvisorRole = !isNaN(+$localStorage.userProfileLocal.roleId) &&
            +$localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor;
        // isReadWriteSecurityLevel considers the current security level of the user & role
        // if true, the security level of the user and role combo is 2 or greater
        var isReadWriteSecurityLevel = !isNaN(+$localStorage.userProfileLocal.securityLevel) &&
            +$localStorage.userProfileLocal.securityLevel > 1;

        vm.actionList = [
            {
                displayName: 'Delete Selected',
                action: vm.beforeDeleteSelected,
                disabled: () => !vm.selectedTransactions?.length,
                safeForReadOnly: false
            },
            {
                displayName: 'New Option Exercise',
                action: vm.newTransaction,
                safeForReadOnly: isAdvisorRole && isReadWriteSecurityLevel
            },
            {
                displayName: "New RS Event",
                action: vm.newRSEvent,
                safeForReadOnly: false
            },
            {
                displayName: "New Performance Event",
                action: vm.newPerformanceEvent,
                safeForReadOnly: false
            },
            {
                displayName: "New PIU Event",
                action: vm.newPiuEvent,
                safeForReadOnly: false,
                hide: !vm.showPIU
            },
            {
                displayName: "View Participant Record",
                action: vm.viewRelatedParticipant,
                disabled: () => vm.selectedTransactions?.length !== 1,
            },
            {
                displayName: "View Grants",
                action: vm.viewGrants,
                disabled: () => !vm.selectedTransactions?.length,
            }
        ];

        if ($localStorage.userProfileLocal.enableBrokerFIXAwardConnection) {
            vm.actionList.push({
                action: null,
                displayName: "Send Broker Order",
                disabled: true,
            });
        }
        vm.onclickfunc = function (rowEntity) {

            if (rowEntity.transactionListType === 'RS Event') {
                $state.go("Transactions.EquityTransactions.Details.RSEvent", { id: rowEntity.id });
            } else if (rowEntity.transactionListType === 'Performance Event') {
                $state.go("Transactions.EquityTransactions.Details.PerformanceEvent", { id: rowEntity.id });
            } else if (rowEntity.transactionListType === 'PIU Repurchase') {
                $state.go("Transactions.EquityTransactions.Details.PiuRepurchaseEvent", { id: rowEntity.id });
            } else if (rowEntity.transactionListType === 'PIU Event') {
                $state.go("Transactions.EquityTransactions.Details.PIUEvent", { id: rowEntity.id });
            } else if (rowEntity.transactionListType === 'PPIU Event') {
                $state.go("Transactions.EquityTransactions.Details.PPIUEvent", { id: rowEntity.id });
            } else {
                $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: rowEntity.id });
            }
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        }

        if ($state.current.name.indexOf("Details") === -1) {
            vm.dataPager = getDataPager();
        }
        else {
            vm.dataPager = function () {
                var def = $q.defer();
                return def.promise;
            }
        }

        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort) {
                var deferredValue = $q.defer();
                vm.equityHolderIds = vm.equityHolderIds ? vm.equityHolderIds : vm.storage["participant_ids"];
                if (angular.isUndefined(filters) || filters === null) {
                    filters = {};
                }
                if (vm.equityHolderIds && vm.equityHolderIds.length > 0) {
                    filters["equityHolderId"] = vm.equityHolderIds;
                }
                if (vm.storage["grant_ids"] && vm.storage["grant_ids"].length > 0) {
                    filters["grantId"] = vm.storage["grant_ids"];
                }

                var promise = vm.transactionSvc.getExercisesAndEvents(pageSize, pageNum, filters, sort);
                promise.then(function (result) {
                    result.data.forEach(function (data) {
                        // performance are PSU, PSS, PNQ, CPSU //
                        if (data.isEvent) {
                            data.transactionListType = data.awardType && data.awardType[0] === 'P' || data.awardType === 'CPSU'
                                ? "Performance Event"
                                : "RS Event";
                            if (data.awardType === 'PIU' && data.transactionType === 'PIU Repurchase') {
                                data.transactionListType = 'PIU Repurchase';
                            }
                            if (data.awardType === 'PIU' && data.transactionType !== 'PIU Repurchase') {
                                data.transactionListType = data.isPiuPerformance ? "PPIU Event" : "PIU Event";
                            }
                        } else {
                            data.transactionListType = "Stock Option Exercise";
                        }
                    });
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }
        }

        window.onbeforeunload = clearStorage;
        function clearStorage() {
            $sessionStorage["participant_ids"] = null;
            if (!vm.justAddedGrantIdsToStorage) {
                $sessionStorage["grant_ids"] = null;
            }
            $sessionStorage.$apply();
        }
        $scope.$on("filtersChanged",
            function () {
                vm.isLoaded = false;
                vm.dataPager = getDataPager();
                $timeout(function () {
                    vm.isLoaded = true;
                });
            });
    }
})();
