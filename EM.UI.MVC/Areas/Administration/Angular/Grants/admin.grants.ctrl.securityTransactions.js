(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsSecurityTransactionsController', controllerFn);

    controllerFn.$inject = ["grantService", "$scope"];

    function controllerFn(grantService, $scope) {

        var vm = this;
        vm.grantService = grantService;
        vm.isInitialized = false;
        vm.gridOptions = {};
        vm.gridOptions.columnDefs = [
            {
                field: "issueDate", displayName: "Issue Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy",cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: "issueType", displayName: "Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "certificateNumber", displayName: "Certificate Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 200
            },
            {
                field: "sharesIssued", displayName: "Shares Issued", enableColumnMenu: false, cellClass: 'grid-align-number-right', filterCellFiltered: true, enableCellEdit: false, type: "number", minWidth: 150, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "issueStatus", displayName: "Status", enableColumnMenu: false, filterCellFiltered: true, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "sharePrice", displayName: "Share Price", enableColumnMenu: false, filterCellFiltered: true, enableCellEdit: false, type: "number",cellClass: 'grid-align-number-right', cellFilter: 'customCurrency', minWidth: 150
            }
        ];

        function setupDataForSecurity() {
            if (vm.grantService.grant.securityTransactions) {
                vm.gridOptions.data = vm.grantService.grant.securityTransactions;
            }

        }

        setupDataForSecurity();

        $scope.$on("grantDataReady", function() {
            setupDataForSecurity();
        });

        vm.isInitialized = true;


    }

})();