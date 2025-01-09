(function() {
    angular.module("admin.esppTransactions").controller("adminEsppTransactionsController", ctrlFn);
    ctrlFn.$inject = ["adminEsppTransactionsService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "downloadFileSvc", "listpageSvc", "commonSvc"];

    function ctrlFn(adminEsppTransactionsService, $confirm, uiAlertsService, $scope, $q, profileState, downloadFileSvc, listpageSvc, commonSvc) {
        var me = this;
        me.esppTransactionsService = adminEsppTransactionsService;
        me.commonSvc = commonSvc;
        me.spinnerStatus = { active: true };
        me.downloadFileSvc = downloadFileSvc;
        me.listpageSvc = listpageSvc;
        $scope.selectedEsppTransactions = [];

        currentContext.set("ADMINISTRATION.ESPPTRANSACTIONS");

        //check to see if we should show or hide participant id for espp roles
        me.eqhCodeVisible = me.listpageSvc.EqhCodeVisible();

        var defer = $q.defer();
        me.serverFilters = defer.promise;
        var filterOptionsObj = [];
        filterOptionsObj.push({
            id: 'eventTypeDesc', value: ['Employee Contribution', 'Employer Contribution', 'Purchase', 'Refund',
                'Limit Refund', 'Fractional Refund', 'Carry Forward', 'Initial Balance Forward', 'Share Fraction Residual',
                'Share Limit Residual']
        });
        defer.resolve(filterOptionsObj);

        me.showParticipantId = function () {
            $scope.selectedEsppTransactions.forEach(function (item) {
                item.equityHolderCode = item.equityHolderCodeActual;
            });
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: "Reveal Participant ID",
                action: me.showParticipantId,
                hide: me.eqhCodeVisible,
                disabled: true
            }
        ];
        me.searchCurrency = function (searchTerm, cellValue) {
            return me.commonSvc.searchCurrency(searchTerm, cellValue);
        };
        // name of the page to be passed into the list page directive
        me.pageName = "Participant Transactions";

        me.columnDefs = [
            { field: 'equityHolderName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'planName', displayName: 'PLAN', visible: true },
            { field: 'offeringPeriodNumber', displayName: 'OP ID', visible: true },
            { field: 'offeringPeriodBeginDate', displayName: 'OP BEGIN DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'offeringPeriodEndDate', displayName: 'OP END DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'purchasePeriodNumber', displayName: 'PP ID', visible: true },
            { field: 'purchasePeriodBeginDate', displayName: 'PP BEGIN DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'purchasePeriodEndDate', displayName: 'PP END DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'eventDate', displayName: 'EVENT DATE', visible: true, type: 'date', cellFilter: 'datetimeformat', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'eventTypeDesc', displayName: 'EVENT TYPE', visible: true, filter: { type: 'select' }, minWidth: 200 },
            { field: 'amount', displayName: 'AMOUNT', visible: true, type: 'number', cellFilter: 'customCurrency | suffix: (row.entity.planSecurityCurrency || entity.planSecurityCurrency)', filterCellFiltered: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filter: { condition: me.searchCurrency } },
            { field: 'shares', displayName: 'SHARES', visible: false, cellFilter: 'number', filterCellFiltered: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },
            { field: 'offeringPeriodBeginFmv', displayName: 'BEGIN OP FMV', visible: false, type: 'number', cellFilter: 'customCurrency | suffix: (row.entity.planSecurityCurrency || entity.planSecurityCurrency)', filterCellFiltered: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filter: { condition: me.searchCurrency } }, 
            { field: 'purchasePeriodBeginFmv', displayName: 'BEGIN PP FMV', visible: false, type: 'number', cellFilter: 'customCurrency | suffix: (row.entity.planSecurityCurrency || entity.planSecurityCurrency)', filterCellFiltered: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filter: { condition: me.searchCurrency } },
            { field: 'purchaseDateFmv', displayName: 'PURCHASE DATE FMV', visible: false, type: 'number', cellFilter: 'customCurrency | suffix: (row.entity.planSecurityCurrency || entity.planSecurityCurrency)', filterCellFiltered: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filter: { condition: me.searchCurrency } },
            { field: 'purchasePrice', displayName: 'PURCHASE PRICE', visible: false, type: 'number', cellFilter: 'customCurrency | suffix: (row.entity.planSecurityCurrency || entity.planSecurityCurrency)', filterCellFiltered: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filter: { condition: me.searchCurrency } }
            , { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false },
            { field: "planSecurityCurrency", displayName: 'TRANSACTION CURRENCY', visible: false, type: "string", filterCellFiltered: true }
        ];
        if (!me.esppTransactionsService.getIsMulticurrencyEnabled()) {
            const columnDefs = me.columnDefs as uiGrid.IColumnDef[];
            const planSecurityCurrencyDef = columnDefs.findIndex(x => x.field === 'planSecurityCurrency');
            if (planSecurityCurrencyDef >= 0) columnDefs.splice(planSecurityCurrencyDef, 1);
        }
        me.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            var deferredValue = $q.defer();

            var promise = me.esppTransactionsService.getTransactionAmounts(pageSize, pageNum, filters, sort);
            promise.then(function (result) {

                // hide participant ID if flag is set
                if (!me.eqhCodeVisible) {
                    result.data.forEach(function (item) {
                        item.equityHolderCodeActual = item.equityHolderCode;
                        item.equityHolderCode = me.listpageSvc.EqhBuffer;
                    });
                }

                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        $scope.$watch('selectedEsppTransactions',
            function () {
                me.actionList.forEach(function (action) {
                    if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = $scope.selectedEsppTransactions.length === 0;
                    }
                });
            });
    }
})();