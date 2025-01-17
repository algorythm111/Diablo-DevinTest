"use strict";
if (window.pendo) {
    (function () {
        var PendoInitialization = /** @class */ (function () {
            function PendoInitialization($localStorage, profileState) {
                if (PendoInitialization.initialized)
                    return;
                var profile = $localStorage["userProfileLocal"];
                if (profile) {
                    profileState.getUserSession().then(function (userSession) {
                        var visitorInfo = PendoInitialization.getVisitorInfo(profile, userSession);
                        window.pendo.initialize(visitorInfo);
                        PendoInitialization.initialized = true;
                    });
                }
            }
            PendoInitialization.getVisitorInfo = function (profile, userSession) {
                return {
                    visitor: {
                        id: userSession.loginId,
                        email: userSession.userEmail,
                        role: profile["roleName"]
                    },
                    account: {
                        id: profile["companyId"],
                        companyName: profile["companyName"],
                        brokerId: profile["brokerId"],
                        pptPortalChoice: profile["participantPortalChoice"],
                        state: profile["companyState"],
                        city: profile["companyCity"],
                        publiclyTraded: profile["publiclyTradedFlag"] ? "Y" : "N"
                    }
                };
            };
            PendoInitialization.initialized = false;
            PendoInitialization.$inject = [
                "$localStorage",
                "profileState"
            ];
            return PendoInitialization;
        }());
        angular.module("pendo").run(PendoInitialization);
    })();
}
//# sourceMappingURL=pendo.svc.js.map