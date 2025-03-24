module admin.transactions {
    const clientBaseUrl = "/Administration/Transactions/Index";
    const profile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);
    const enableLongShares = window.localStorage["enableLongShares"] == true;

    const routeMapping = [
        { url: 'Transactions/EquityTransactions', route: 'ADMINISTRATION.TRANSACTIONS.EQUITYTRANSACTIONS'},
        { url: 'Transactions/LongShares', route: 'ADMINISTRATION.TRANSACTIONS.LONGSHARES', enabled: enableLongShares},
        { url: 'Transactions/SecurityTransactions', route: 'ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS'},
        { url: 'Transactions/SeedCapital', route: 'ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL'},        
        { url: 'Transactions/Warrants', route: 'ADMINISTRATION.TRANSACTIONS.WARRANTLIST'},
        { url: 'Transactions/Dividends', route: 'ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS'},
        { url: 'Transactions/BankingCycleEvents', route: 'ADMINISTRATION.TRANSACTIONS.BANKINGCYCLEEVENTS'},
        { url: 'Transactions/PNQVestingEvents', route: 'ADMINISTRATION.TRANSACTIONS.PNQVESTINGEVENTS'},
        { url: 'Transactions/CapControls', route: 'ADMINISTRATION.TRANSACTIONS.CAPCONTROLS', enabled: profile.isCapTableAnalyticsCompany},
        { url: 'Transactions/PerformanceTrueUpEvents', route: 'ADMINISTRATION.TRANSACTIONS.PERFORMANCETRUEUPEVENTS', enabled: profile.showPIUTab},
        { url: 'Transactions/TaLetter', route: 'ADMINISTRATION.TRANSACTIONS.TALETTERLIST'},
        { url: 'Transactions/TransfersList', route: 'ADMINISTRATION.TRANSACTIONS.TRANSFERSLIST', enabled: profile.grantTransfersEnabled}
    ];

    class TransactionsRouteConfig {
        constructor($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {
            // default route
            if(window.location.href.indexOf(clientBaseUrl) > -1)
            {
                var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);        
                let defaultRoute: string = '';
                for (let x of routeMapping) {
                    if (x.enabled != false && localStorageProfile && localStorageProfile.accessibleMenus.indexOf(x.route) > -1) {
                        defaultRoute = x.url;
                        break;  // This will exit the loop once defaultRoute is set
                    }
                }
    
                if(defaultRoute !== '') {        
                    $urlRouterProvider.when("", defaultRoute);
                }
            }
    
            $urlRouterProvider.when("/Transactions/Dividends", "/Transactions/Dividends/Summary");

            $stateProvider.state("Transactions", {
                url: "/Transactions",
                abstract: true,
                views: {
                    "": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.transactionsbase.html",
                        controller: "adminTransactionsHeaderCtrl as headerCtrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONLIST");
                }
            })
            .state("Transactions.EquityTransactions", {
                url: "/EquityTransactions",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.equitytransactions.html",
                        controller: "adminTransactionsListController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.EQUITYTRANSACTIONS");
                }
            })
            .state("Transactions.SecurityTransactions", {
                url: "/SecurityTransactions",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.securitytransactions.html",
                        controller: "adminTransactionsSecurityTransactionsListController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS");
                }
            })
            .state("Transactions.EquityTransactions.NewTransaction", {
                url: "/NewTransaction",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newtransaction.html",
                        controller: "adminTransactionsNewTransactionsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.NEWEQUITYTRANSACTION");
                }
            })
            .state("Transactions.EquityTransactions.Details", {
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
            })
            .state("Transactions.EquityTransactions.Details.DetailsTab", {
                url: "/Detail",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.details.html",
                        controller: "adminTransactionsDetailsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.EXERCISEDETAILS");
                    window.scrollTo(0, 0);
                }
            })
            .state("Transactions.EquityTransactions.Details.OrdersTab", {
                url: "/Order",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl: "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.order.html",
                        controller: "adminTransactionsOrderController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.ORDERDETAILS");
                    window.scrollTo(0, 0);
                }
            })
            .state("Transactions.EquityTransactions.Details.DocumentsTab", {
                url: "/Documents",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.documents.html",
                        controller: "adminTransactionsDocumentsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSACTIONDETAILS.DOCUMENTS");
                }
            })
            .state("Transactions.EquityTransactions.Details.RSEvent", {
                url: "/RSEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            })
            .state("Transactions.EquityTransactions.Details.RSDocuments", {
                url: "/RSDocuments",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsDocuments.html",
                        controller: "adminTransactionsRSDocumentsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS.RSDOCUMENTS");
                }
            })
            .state("Transactions.EquityTransactions.Details.PerformanceEvent", {
                url: "/PerformanceEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            })
            .state("Transactions.EquityTransactions.Details.PIUEvent", {
                url: "/PIUEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            })
            .state("Transactions.EquityTransactions.Details.PPIUEvent", {
                url: "/PPIUEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html",
                        controller: "adminTransactionsRSEventDetailsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.RSEVENTDETAILS");
                }
            })
            .state("Transactions.EquityTransactions.Details.PiuRepurchaseEvent", {
                url: "/PiuRepurchaseEvent",
                views: {
                    "main@Transactions.EquityTransactions.Details": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.piuRepurchaseEventDetails.html",
                        controller: "adminTransactionsPiuRepurchaseEventDetailsController as $ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.PIUREPURCHASEDETAILS");
                }
            })
            .state("Transactions.SecurityTransactions.Details", {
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
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONDETAILS");
                }
            })
            .state("Transactions.SecurityTransactions.NewTransaction", {
                url: "/NewTransaction",
                abstract: true,
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newSecurityTransactionBase.html",
                        controller: "adminTransactionsSecurityTransactionsNewTransactionHeaderController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.NEWTRANSACTION");
                }
            })
            .state("Transactions.SecurityTransactions.NewTransaction.CompleteDetails", {
                url: "/CompleteDetails",
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.NEWTRANSACTION.DETAIL");
                }
            })
            .state("Transactions.SecurityTransactions.NewTransaction.SelectSecurityOwner", {
                url: "/SelectSecurityOwner",
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.NEWTRANSACTION.OWNER");
                }
            })
            .state("Transactions.SecurityTransactions.RepurchaseShares", {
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
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.REPURCHASESHARES");
                }
            })
            .state("Transactions.SecurityTransactions.TransferShares", {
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
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SECURITYTRANSACTIONS.TRANSFERSHARES");
                }
            })
            .state("Transactions.Dividends", {
                url: "/Dividends",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendsBase.html"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS");
                }
            })
            .state("Transactions.Dividends.Summary", {
                url: "/Summary",
                views: {
                    "main@Transactions.Dividends": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividends.html",
                        controller: "adminTransactionsDividendsListController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSUMMARY");
                },
                params: {
                    successfulCreate: null,
                    isPreview: false,
                    identifierName: null 
                }
            })
            .state("Transactions.Dividends.Detail", {
                url: "/Detail",
                views: {
                    "main@Transactions.Dividends": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendsDetailList.html",
                        controller: "adminTransactionsDividendsDetailListController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS.DIVIDENDANDDEUDETAILLIST");
                }
            })
            .state("Transactions.Dividends.Preview", {
                url: "/Preview",
                views: {
                    "main@Transactions.Dividends": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividends.html",
                        controller: "adminTransactionsDividendsListController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSUMMARY");
                },
                params: {
                    successfulPreviewCreate: null,
                    isPreview: true,
                    identifierName: null 
                }
                })
            .state("Transactions.NewDividend", {
                url: "/NewDividend",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.newDividend.html",
                        controller: "adminTransactionsCreateDividend as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS.DIVIDENDANDDEU.NEW");
                }
            })
            .state("Transactions.DividendDetail", {
                url: "/:divOrDe/:grantOrSecurity/:id/Detail",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendDetail.html",
                        controller: "adminTransactionsDividendDetailsController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.DIVIDENDSANDDEUS.DIVIDENDDEUDETAILS");
                }
            })
            .state("Transactions.PreviewDividend", {
                url: "/NewDividend/Preview",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendPreview.html",
                        controller: "adminTransactionsPreviewDividendController as ctrl"
                    }
                },
                params: {
                    dividend: null,
                }
            })
                .state("Transactions.PreviewDetailDividend", {
                    url: "/Dividends/Preview/:id/PreviewDetail",
                    views: {
                        "main@Transactions": {
                            templateUrl:
                                "/EM/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.tmpl.dividendPreview.html",
                            controller: "adminTransactionsPreviewDividendController as ctrl"
                        }
                    },
                    params: {
                        id: null,
                        dividend: null,
                        isSavePreview: false
                    }                
                })           
            .state("Transactions.Warrants", {
                url: "/Warrants",
                abstract: true
            })
            .state("Transactions.Warrants.List", {
                url: "",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.list.html",
                        controller: "adminTransactionsWarrantListController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTLIST");
                }
            })
            .state("Transactions.Warrants.Detail", {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.detail.html",
                        controller: "adminTransactionsWarrantDetailController as ctrl"
                    }
                },
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTDETAILS");
                }
            })
            .state("Transactions.Warrants.NewWarrant", {
                url: "/New",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Warrants/admin.transactions.warrants.tmpl.newWarrantBase.html",
                        controller: "adminTransactionsNewWarrantController as ctrl"
                    }
                }
            })
            .state("Transactions.Warrants.NewWarrant.Details", {
                url: "/CompleteDetails",
                onEnter: () =>  {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTS.NEW.DETAILS");
                }
            })
            .state("Transactions.Warrants.NewWarrant.SelectOwner", {
                url: "/SelectSecurityOwner",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.WARRANTS.NEW.OWNER");
                }
            })
            .state("Transactions.BankingCycleEvents", {
                url: "/BankingCycleEvents",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/BankingCycleEvents/admin.transactions.tmpl.bankingCycleMain.html",
                        controller: "adminTransactionsBankingCycleMainController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.BANKINGCYCLEEVENTS");
                }
            })
            .state("Transactions.PNQVestingEvents", {
                url: "/PNQVestingEvents",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/PnqVestingEvents/admin.transactions.tmpl.pnqVestEventMain.html",
                        controller: "adminTransactionspnqVestEventMainController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.PNQVESTINGEVENTS");
                }
            })
            .state("Transactions.CapControls", {
                url: "/CapControls",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/CapControls/admin.transactions.tmpl.capcontrols.html",
                        controller: "adminTransactionsCapControlsMainController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.CAPCONTROLS");
                }
            })
            .state("Transactions.SeedCapital", {
                url: "/SeedCapital",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/SeedCapital/admin.transactions.seedCapital.list.tmpl.html",
                        controller: "adminTransactionsSeedCapitalListController as seed"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL");
                }
            })
            .state("Transactions.SeedCapital.Details", {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/SeedCapital/admin.transactions.seedCapSecurityTransactionDetails.tmpl.html",
                        controller: "adminTransactionsSeedCapSecurityTransactionsDetailController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.DETAILS");
                }
            })
            .state("Transactions.LongShares", {
                url: "/LongShares",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.longshares.html",
                        controller: "adminTransactionsLongSharesController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.LONGSHARES");
                }
            })
            .state("Transactions.LongShares.Details", {
                url: "/:id/Details",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.longsharesDetails.html",
                        controller: "adminTransactionsLongSharesDetailController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.LONGSHARESDETAILS");
                }
            })
            .state("Transactions.LongShares.NewTransaction",
                {
                onEnter: () => {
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
            })
            .state("Transactions.PerformanceTrueUpEvents", {
                url: "/PerformanceTrueUpEvents",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/PerformanceTrueUpEvents/admin.transactions.tmpl.performanceTrueUp.html",
                        controller: "adminTransactionsPerformanceTrueUpController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.PERFORMANCETRUEUPEVENTS");
                }
            })
            .state("Transactions.TaLetter", {
                url: "/TaLetter",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/TaLetter/taletter.list.tmpl.html",
                        controller: "adminTransactionsTaLetterListController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TALETTERLIST");
                }
            })
            .state("Transactions.TaLetter.Setup", {
                url: "/Setup",
                views: {
                    "main@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/TaLetter/taletter.setup.tmpl.html",
                        controller: "adminTransactionsTaLetterSetupController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TALETTERSETUP");
                }
            });
            $stateProvider.state("Transfers", {
                url: "/Transfers/:id",
                templateUrl: "/EM/Areas/Administration/Angular/Transactions/Transfers/admin.transactions.transfers.tmpl.detail.html",
                controller: "adminTransactionTransferDetailsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSFERS");
                }
            });
            $stateProvider.state("Transactions.TransfersList", {
                url: "/TransfersList",
                views: {
                    "innerview@Transactions": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Transactions/Transfers/admin.transactions.transfers.tmpl.list.html",
                        controller: "adminTransactionsTransfersListController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.TRANSFERSLIST");
                }
            });
        }
    }

    transactionsModule.config(
        [
            '$stateProvider',
            '$urlRouterProvider',
            ($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) =>
                new TransactionsRouteConfig($stateProvider, $urlRouterProvider)
        ]
    );
}
