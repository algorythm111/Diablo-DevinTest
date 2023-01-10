(() => {
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider) {

        //set default state
        $urlRouterProvider.when("", "Transactions");
        $urlRouterProvider.when("/Transactions/Dividends", "/Transactions/Dividends/Summary");

        $stateProvider.state("Transactions",
            {
                url: "/Transactions",
                abstract: true,
                views: {
                    "": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.transactionsbase.html",
                        controller: "adminTransactionsHeaderCtrl as headerCtrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONLIST");
                }
            });

        $stateProvider.state("Transactions.EquityTransactions",
            {
                url: "",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.equitytransactions.html",
                        controller: "adminTransactionsListController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONLIST");
                }
            });

        $stateProvider.state("Transactions.SecurityTransactions",
            {
                url: "/SecurityTransactions",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.securitytransactions.html",
                        controller: "adminTransactionsSecurityTransactionsListController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS");
                }
            });

        $stateProvider.state("Transactions.EquityTransactions.NewTransaction",
            {
                url: "/NewTransaction",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newtransaction.html",
                        controller: "adminTransactionsNewTransactionsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.NEWEQUITYTRANSACTION");
                }
            });

        $stateProvider.state("Transactions.EquityTransactions.Details",
            {
                url: "/TransactionDetails/:id",
                abstract: true,
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.equitytransactionsdetailbase.html",
                        controller: "adminTransactionsEquityTransactionsHeaderCtrl as headerCtrl"
                    }
                },
                resolve: {
                    params: [
                        "$stateParams", ($stateParams: ng.ui.IStateParamsService) => $stateParams
                    ]
                }
            });

        $stateProvider.state("Transactions.EquityTransactions.Details.DetailsTab",
            {
                url: "/Detail",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.details.html",
                        controller: "adminTransactionsDetailsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.EXERCISEDETAILS");
                    window.scrollTo(0, 0);
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.OrdersTab",
            {
                url: "/Order",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl: "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.order.html",
                        controller: "adminTransactionsOrderController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.ORDERDETAILS");
                    window.scrollTo(0, 0);
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.DocumentsTab",
            {
                url: "/Documents",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.documents.html",
                        controller: "adminTransactionsDocumentsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.DOCUMENTS");
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.RSEvent",
            {
                url: "/RSEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.RSDocuments",
            {
                url: "/RSDocuments",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsDocuments.html",
                        controller: "adminTransactionsRSDocumentsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS.RSDOCUMENTS");
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.PerformanceEvent",
            {
                url: "/PerformanceEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.PIUEvent",
            {
                url: "/PIUEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            });
        $stateProvider.state("Transactions.EquityTransactions.Details.PPIUEvent",
            {
                url: "/PPIUEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            });

        $stateProvider.state("Transactions.EquityTransactions.Details.PiuRepurchaseEvent",
            {
                url: "/PiuRepurchaseEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.piuRepurchaseEventDetails.html",
                        controller: "adminTransactionsPiuRepurchaseEventDetailsController as $ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.PIUREPURCHASEDETAILS");
                }
            });

        $stateProvider.state("Transactions.SecurityTransactions.Details",
            {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.securityTransactionDetails.html",
                        controller: "adminTransactionsSecurityTransactionsDetailController as ctrl"
                    }
                },
                params: {
                    securityTranscation: null,
                    type: null,
                    message: null
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONDETAILS");
                }
            });

        $stateProvider.state("Transactions.SecurityTransactions.NewTransaction",
            {
                url: "/NewTransaction",
                abstract: true,
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newSecurityTransactionBase.html",
                        controller: "adminTransactionsSecurityTransactionsNewTransactionHeaderController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.NEWTRANSACTION");
                }
            });
        $stateProvider.state("Transactions.SecurityTransactions.NewTransaction.CompleteDetails",
            {
                url: "/CompleteDetails",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.NEWTRANSACTION.DETAIL");
                }
            });
        $stateProvider.state("Transactions.SecurityTransactions.NewTransaction.SelectSecurityOwner",
            {
                url: "/SelectSecurityOwner",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.NEWTRANSACTION.OWNER");
                }
            });

        $stateProvider.state("Transactions.SecurityTransactions.RepurchaseShares",
            {
                url: "/RepurchaseShares",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.repurchaseShares.html",
                        controller: "adminTransactionsSecurityTransactionsRepurchaseSharesController as ctrl"
                    }
                },
                params: {
                    selectedTransactions: null
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.REPURCHASESHARES");
                }
            });

        $stateProvider.state("Transactions.SecurityTransactions.TransferShares",
            {
                url: "/:id/TransferShares",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.transferShares.html",
                        controller: "adminTransactionsSecurityTransactionsTransferSharesController as ctrl"
                    }
                },
                params: {
                    selectedTransaction: null
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.TRANSFERSHARES");
                }
            });


        $stateProvider.state("Transactions.Dividends",
            {
                url: "/Dividends",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendsBase.html"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS");
                }
            });

        $stateProvider.state("Transactions.Dividends.Summary",
            {
                url: "/Summary",
                views: {
                    "main@Transactions.Dividends": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividends.html",
                        controller: "adminTransactionsDividendsListController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSUMMARY");
                },
                params: {
                    successfulCreate: null
                }
            });
        $stateProvider.state("Transactions.Dividends.Detail",
            {
                url: "/Detail",
                views: {
                    "main@Transactions.Dividends": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendsDetailList.html",
                        controller: "adminTransactionsDividendsDetailListController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS.DIVIDENDANDDEUDETAILLIST");
                }
            });

        $stateProvider.state("Transactions.NewDividend",
            {
                url: "/NewDividend",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.newDividend.html",
                        controller: "adminTransactionsCreateDividend as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS.DIVIDENDANDDEU.NEW");
                }
            });

        $stateProvider.state("Transactions.DividendDetail",
            {
                url: "/:divOrDe/:grantOrSecurity/:id/Detail",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendDetail.html",
                        controller: "adminTransactionsDividendDetailsController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS.DIVIDENDDEUDETAILS");
                }
            });
        $stateProvider.state("Transactions.PreviewDividend",
            {
                url: "/NewDividend/Preview",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendPreview.html",
                        controller: "adminTransactionsPreviewDividendController as ctrl"
                    }
                },
                params: {
                    dividend: null
                }
            });

        $stateProvider.state("Transactions.Warrants",
            {
                url: "/Warrants",
                abstract: true
            });

        $stateProvider.state("Transactions.Warrants.List",
            {
                url: "",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.list.html",
                        controller: "adminTransactionsWarrantListController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTLIST");
                }
            });

        $stateProvider.state("Transactions.Warrants.Detail",
            {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.detail.html",
                        controller: "adminTransactionsWarrantDetailController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTDETAILS");
                }
            });


        $stateProvider.state("Transactions.Warrants.NewWarrant",
            {
                url: "/New",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.newWarrantBase.html",
                        controller: "adminTransactionsNewWarrantController as ctrl"
                    }
                }
            });

        $stateProvider.state("Transactions.Warrants.NewWarrant.Details",
            {
                url: "/CompleteDetails",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTS.NEW.DETAILS");
                }
            });

        $stateProvider.state("Transactions.Warrants.NewWarrant.SelectOwner",
            {
                url: "/SelectSecurityOwner",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTS.NEW.OWNER");
                }
            });

        //Banking cycle event routing
        $stateProvider.state("Transactions.BankingCycleEvents",
            {
                url: "/BankingCycleEvents",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/BankingCycleEvents/admin.transactions.tmpl.bankingCycleMain.html",
                        controller: "adminTransactionsBankingCycleMainController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.BANKINGCYCLEEVENTS");
                }
            });

        //PNQ Vesting event routing
        $stateProvider.state("Transactions.PNQVestingEvents",
            {
                url: "/PNQVestingEvents",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/PnqVestingEvents/admin.transactions.tmpl.pnqVestEventMain.html",
                        controller: "adminTransactionspnqVestEventMainController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.PNQVESTINGEVENTS");
                }
            });

        // CapControls event routing
        $stateProvider.state("Transactions.CapControls",
            {
                url: "/CapControls",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/CapControls/admin.transactions.tmpl.capcontrols.html",
                        controller: "adminTransactionsCapControlsMainController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.CAPCONTROLS");
                }
            });

        // SAFE/Convertible Debt event routing
        $stateProvider.state("Transactions.SeedCapital",
            {
                url: "/SeedCapital",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/SeedCapital/admin.transactions.seedCapital.list.tmpl.html",
                        controller: "adminTransactionsSeedCapitalListController as seed"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL");
                }
            });

        $stateProvider.state("Transactions.SeedCapital.Details",
            {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/SeedCapital/admin.transactions.seedCapSecurityTransactionDetails.tmpl.html",
                        controller: "adminTransactionsSeedCapSecurityTransactionsDetailController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.DETAILS");
                }
            });

        //Long Shares
        $stateProvider.state("Transactions.LongShares",
            {
                url: "/LongShares",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.longshares.html",
                        controller: "adminTransactionsLongSharesController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.LONGSHARES");
                }
            });

        $stateProvider.state("Transactions.LongShares.Details",
            {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.longsharesDetails.html",
                        controller: "adminTransactionsLongSharesDetailController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.LONGSHARESDETAILS");
                }
            });

        $stateProvider.state("Transactions.LongShares.NewTransaction",
            {
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.LONGSHARES.NEWTRANSACTION");
                },
                url: "/NewTransaction",
                views: {
                    "main@Transactions": {
                        controller: "newLongShareTransactionController",
                        controllerAs: "controller",
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newLongSharesTransaction.html"
                    }
                }
            });

        //Banking True Up event routing
        $stateProvider.state("Transactions.PerformanceTrueUpEvents",
            {
                url: "/PerformanceTrueUpEvents",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/PerformanceTrueUpEvents/admin.transactions.tmpl.performanceTrueUp.html",
                        controller: "adminTransactionsPerformanceTrueUpController as ctrl"
                    }
                },
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.PERFORMANCETRUEUPEVENTS");
                }
            });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    angular.module("admin.transactions").config(routeConfig);
})();
