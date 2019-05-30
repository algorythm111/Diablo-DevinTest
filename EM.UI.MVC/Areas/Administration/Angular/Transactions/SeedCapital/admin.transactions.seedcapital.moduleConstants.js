(function() {
    "use strict";

    angular.module("admin.transactions.seedcapital").constant("seedCapitalConstants", {
        /**
         * defines the various route/state name values.
         */
        routeNames: {
            conversionConfim: "Convert.Confirm",
            conversionDetails: "Convert.Details",
            conversionIssuances: "Convert.Issuance",
            conversionRoot: "Convert",
            detailsPayments: "Details.Payments",
            detailsProfile: "Details.Profile",
            detailsRoot: "Details",
            issuanceConfirm: "Issuance.Confirm",
            issuanceDetails: "Issuance.Details",
            issuanceParticipants: "Issuance.Participants",
            issuanceRoot: "Issuance"
        }
    });
})();
