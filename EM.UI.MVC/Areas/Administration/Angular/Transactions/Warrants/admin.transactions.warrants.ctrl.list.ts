(function () {
    angular.module("admin.transactions").controller("adminTransactionsWarrantListController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$state", "$scope", "deleteService", "uiAlertsService", "$q", "$localStorage"];

    function ctrlFn(transactionSvc, $state, $scope, deleteService, uiAlertsService, $q, $localStorage: LocalStorageService) {
        var vm = this;
        vm.transactionSvc = transactionSvc;
        vm.selectedWarrants = [];
        vm.pageName = "Warrants";
        vm.columnDefs = [
            { displayName: "OWNER NAME", field: "ownerName", visible: true },
            { displayName: "UNDERLYING SECURITY", field: "underlyingSecurityName", visible: true },
            { displayName: "SHARES", field: "numberOfShares", cellFilter: vm.transactionSvc.formatShareNumber(), cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', type: "number", visible: true },
            { displayName: "ISSUE DATE", field: "issueDate", cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: true },
            { displayName: "EXPIRATION DATE", field: "expirationDate", cellFilter: "date: 'MM/dd/yyyy'", filterCellFilter: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', type: "date", visible: true },
            { displayName: "STATUS", field: "warrantStatus", visible: true }
        ];

        const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
        vm.maskingRestrictions = $localStorage.userProfileLocal?.maskingRestrictions;
        if (this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME')) {
            const index = columnDefs.findIndex(x => x.field === 'ownerName');
            if (index >= 0) columnDefs.splice(index, 1);
        }

        vm.onclickfunc = function (rowEntity) {
            $state.go("Transactions.Warrants.Detail", { id: rowEntity.id });
        }

        vm.datasourcePromise = vm.transactionSvc.getWarrants();
        vm.dataTransformer = function (data) {
            var transformedData = [];
            data.forEach(function (row) {
                row.issueDate = new Date(row.issueDate);
                row.expirationDate = new Date(row.expirationDate);
                transformedData.push(row);
            });
            return transformedData;
        }

        vm.createNew = function() {
            $state.go("Transactions.Warrants.NewWarrant");
        }
        
        vm.deleteSelected = function() {

            var success = deleteService.confirmAndDelete(
                    'Deleting the selected warrants cannot be reversed. Continue?',
                    'sm',
                    vm.selectedWarrants,
                    'warrant (s)',
                    vm,
                    vm.transactionSvc.isInitialized.initialized,
                    uiAlertsService,
                    vm.transactionSvc.deleteWarrant
                );
        }

        vm.actionList = [
            {
                displayName: "New Warrant",
                action: vm.createNew,
                safeForReadOnly: false
            },
            {
                displayName: "Delete Selected",
                action: vm.deleteSelected,
                disabled: vm.selectedWarrants.length === 0,
                safeForReadOnly: false
            }
        ];
        $scope.$watch(function() {
                return vm.selectedWarrants;
            },
            function() {
                vm.actionList[1].disabled = vm.selectedWarrants.length === 0;
            });
    }
})();