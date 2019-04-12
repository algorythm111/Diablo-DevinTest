(function() {
    "use strict";

    seedCapitalRouterConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    angular.module("admin.transactions.seedcapital").config(seedCapitalRouterConfig);

    function seedCapitalRouterConfig($stateProvider, $urlRouterProvider) {
        $urlRouterProvider.when("", "/Issuance/Participants");
        $urlRouterProvider.when("/Issuance", "/Issuance/Participants");
        $urlRouterProvider.when("/Convert", "/Convert/Issuance");

        $stateProvider
            .state("Convert", {
                    templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newConversion.header.tmpl.html"
                })
            .state("Convert.Confirm", {
                controller: "newConversionConfirmController",
                controllerAs: "confirm",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.CONVERT.CONFIRM");
                },
                templateUrl:  "/em/areas/administration/angular/transactions/seedcapital/newConversion.confirm.tmpl.html",
                url: "/Convert/Confirm"
            })
            .state("Convert.Details", {
                controller: "newConversionDetailsController",
                controllerAs: "details",
                onEnter: function() {
                    currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.CONVERT.DETAILS");
                },
                templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newConversion.details.tmpl.html",
                url: "/Convert/Details"
            })
            .state("Convert.Issuance", {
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
            .state("Issuance", {
                    templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.header.tmpl.html"
                })
            .state("Issuance.Confirm", {
                    controller: "newIssuanceConfirmController",
                    controllerAs: "confirm",
                    onEnter: function() {
                        currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWISSUANCE.CONFIRM");
                    },
                    templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.confirm.tmpl.html",
                    url: "/Issuance/Confirm"
                })
            .state("Issuance.Details", {
                    controller: "newIssuanceDetailsController",
                    controllerAs: "details",
                    onEnter: function() {
                        currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWISSUANCE.DETAILS");
                    },
                    templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.details.tmpl.html",
                    url: "/Issuance/Details"
                })
            .state("Issuance.Participants", {
                    controller: "newIssuanceParticipantsController",
                    controllerAs: "participants",
                    onEnter: function() {
                        currentContext.set("ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL.NEWISSUANCE.PARTICIPANTS");
                    },
                    templateUrl: "/em/areas/administration/angular/transactions/seedcapital/newIssuance.participants.tmpl.html",
                    url: "/Issuance/Participants"
                });
    }
})();
