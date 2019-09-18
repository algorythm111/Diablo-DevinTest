(function() {
    "use strict";

    function SeedCapitalRouterConfig($stateProvider, $urlRouterProvider, seedCapitalConstants) {
        var routeNames = seedCapitalConstants.routeNames;

        $urlRouterProvider.when("", routeNames.issuanceParticipants);
        $urlRouterProvider.when(routeNames.detailsRoot, routeNames.detailsProfile);
        $urlRouterProvider.when(routeNames.issuanceRoot, routeNames.issuanceParticipants);
        $urlRouterProvider.when(routeNames.conversionRoot, routeNames.conversionIssuances);

        $stateProvider
            .state(routeNames.detailsRoot, {
                controller: "transactionDetailsHeaderController",
                controllerAs: "header",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.DETAILS");
                },
                name: routeNames.detailsRoot,
                resolve: {
                    issuancePromise: function($stateParams, seedCapitalGateway) {
                        var issuanceId = Number($stateParams.id);
                        return seedCapitalGateway.getIssuanceDetailsPromise(issuanceId);
                    },
                    optionsPromise: function(seedCapitalGateway) {
                        return seedCapitalGateway.getIssuanceOptionsPromise();
                    },
                    paymentsCount: function(seedCapitalGateway) {
                        return seedCapitalGateway.getPaymentsCountPromise();
                    },
                    issuanceId: function($stateParams) {
                        return $stateParams.id;
                    },
                    seedCapitalGateway: "seedCapitalGateway"
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/transaction.details.header.tmpl.html",
                url: "/Details/{id:[0-9]+}"
            })    
            .state(routeNames.detailsPayments, {
                controller: "transactionDetailsPaymentsController",
                controllerAs: "payments",
                name: routeNames.detailsPayments,
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/transaction.details.payments.tmpl.html",
                url: "/Payments"
            })
            .state(routeNames.detailsProfile, {
                controller: "transactionDetailsProfileController",
                controllerAs: "profile",
                name: routeNames.detailsProfile,
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/transaction.details.profile.tmpl.html",
                url: "/Profile"
            });

        $stateProvider
            .state(routeNames.conversionRoot, {
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newConversion.header.tmpl.html"
            })
            .state(routeNames.conversionConfim, {
                controller: "newConversionConfirmController",
                controllerAs: "confirm",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.CONVERT.CONFIRM");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newConversion.confirm.tmpl.html",
                url: "/Convert/Confirm"
            })
            .state(routeNames.conversionDetails, {
                controller: "newConversionDetailsController",
                controllerAs: "details",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.CONVERT.DETAILS");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newConversion.details.tmpl.html",
                url: "/Convert/Details"
            })
            .state(routeNames.conversionIssuances, {
                controller: "newConversionIssuancesController",
                controllerAs: "issuances",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.CONVERT.ISSUANCES");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newConversion.issuances.tmpl.html",
                url: "/Convert/Issuance"
            });

        // new issuance routes
        $stateProvider
            .state(routeNames.issuanceRoot, {
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.header.tmpl.html"
            })
            .state(routeNames.issuanceConfirm, {
                controller: "newIssuanceConfirmController",
                controllerAs: "confirm",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWISSUANCE.CONFIRM");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.confirm.tmpl.html",
                url: "/Issuance/Confirm"
            })
            .state(routeNames.issuanceDetails, {
                controller: "newIssuanceDetailsController",
                controllerAs: "details",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWISSUANCE.DETAILS");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.details.tmpl.html",
                url: "/Issuance/Details"
            })
            .state(routeNames.issuanceParticipants, {
                controller: "newIssuanceParticipantsController",
                controllerAs: "participants",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWISSUANCE.PARTICIPANTS");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.participants.tmpl.html",
                url: "/Issuance/Participants"
            });

        // new payments routes
        $stateProvider
            .state(routeNames.newPayments, {
                controller: "transactionDetailsNewPaymentsController",
                controllerAs: "payments",
                name: routeNames.newPayments,
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWPAYMENTS");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/transaction.details.newpayments.tmpl.html",
                url: "/NewPayments"
            });

        // all seed capital payments list page
        $stateProvider.state(routeNames.payments, {
            controller: "transactionPaymentsController",
            controllerAs: "payments",
            name: routeNames.payments,
            onEnter: function() {
                currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.PAYMENTS");
            },
            templateUrl: "/em/areas/administration/angular/transactions/seedcapital/transaction.payments.tmpl.html",
            url: "/Payments"
        });
    }

    SeedCapitalRouterConfig.$inject = ["$stateProvider", "$urlRouterProvider", "seedCapitalConstants"];
    angular.module("admin.transactions.seedcapital").config(SeedCapitalRouterConfig);
})();
