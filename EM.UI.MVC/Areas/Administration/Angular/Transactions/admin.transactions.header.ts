(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsHeaderCtrl", ctrlFn);

    ctrlFn.$inject = ["$rootScope", "transactionSvc", "$stateParams", "$localStorage", "$q", "$state"];

    function ctrlFn($rootScope, transactionSvc, $stateParams, $localStorage, $q, $state) {
        var vm = this;
        vm.transactionSvc = transactionSvc;
        var pathArray = window.location.pathname.split('/');
        vm.transactionSvc.isInitialized.initialized = true;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];
        vm.enableResidualCarryForward = vm.localStorage["enableResidualCarryForward"];
        vm.IsCapTableAnalyticsCompany = $localStorage["userProfileLocal"].isCapTableAnalyticsCompany;
        vm.showPIUTab = vm.localStorage.showPIU;
        vm.showTransferGrant = vm.localStorage.grantTransfersEnabled;
        // only show seed capital tab if enabled in schema properties and have convertible debt or safe securities setup in settings
        vm.HasSeedCapital = false;
        vm.EnableLongShares = vm.localStorage.enableLongShares === true;

        if (vm.localStorage.enableSeedCapital && vm.accessibleMenus.indexOf('ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL') > -1) {
            // TODO this code causes the Seed Capital tab to flash, must fix
            vm.transactionSvc.getSeedCapOptions().then((result) => {
                vm.HasSeedCapital = !!result.seedCapitalSecurities?.length;
            });
        }

        this.clientBaseUrl = "/Administration/Transactions/Index";
        this.needsRedirection = window.location.href.indexOf('#/Transactions') === -1 || window.location.href.split('#/Transactions')[1].length === 0;
        this.routeMapping = [
            { url: 'Transactions.EquityTransactions', route: 'ADMINISTRATION.TRANSACTIONS.EQUITYTRANSACTIONS'},
            { url: 'Transactions.LongShares', route: 'ADMINISTRATION.TRANSACTIONS.LONGSHARES', enabled:() => this.EnableLongShares},
            { url: 'Transactions.SecurityTransactions', route: 'ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS'},
            { url: 'Transactions.SeedCapital', route: 'ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL', enabled:() => this.HasSeedCapital},        
            { url: 'Transactions.Warrants.List', route: 'ADMINISTRATION.TRANSACTIONS.WARRANTLIST'},
            { url: 'Transactions.Dividends', route: 'ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS'},
            { url: 'Transactions.BankingCycleEvents', route: 'ADMINISTRATION.TRANSACTIONS.BANKINGCYCLEEVENTS'},
            { url: 'Transactions.PNQVestingEvents', route: 'ADMINISTRATION.TRANSACTIONS.PNQVESTINGEVENTS'},
            { url: 'Transactions.CapControls', route: 'ADMINISTRATION.TRANSACTIONS.CAPCONTROLS', enabled:() =>  this.IsCapTableAnalyticsCompany},
            { url: 'Transactions.PerformanceTrueUpEvents', route: 'ADMINISTRATION.TRANSACTIONS.PERFORMANCETRUEUPEVENTS', enabled:() => this.showPIUTab},
            { url: 'Transactions.TaLetter', route: 'ADMINISTRATION.TRANSACTIONS.TALETTERLIST'},
            { url: 'Transactions.TransfersList', route: 'ADMINISTRATION.TRANSACTIONS.TRANSFERSLIST', enabled:() => this.showTransferGrant}
        ];

        this.init = function () {
            this.redirectToTab();
        }
        
        this.redirectToTab = function() {
            if(window.location.href.indexOf(this.clientBaseUrl) > -1 && this.needsRedirection)
            {
                for (let x of this.routeMapping) {
                    if ((x.enabled === undefined || x.enabled()) && $localStorage?.userProfileLocal?.accessibleMenus?.indexOf(x.route) > -1) {
                        $state.go(x.url);
                        break;  // Navigate to First Route
                    }
                }
            }
        }
        
        $rootScope.$on('$stateChangeSuccess', function(_, toState) {
            if(toState.name === 'Transactions')
            {
                vm.redirectToTab();
            }
        });
    }
})();