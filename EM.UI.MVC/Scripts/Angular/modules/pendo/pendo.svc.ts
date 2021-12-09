if (window.pendo) {
    (function () {

        class PendoInitialization {

            private static initialized = false;

            static readonly $inject = [
                "$localStorage",
                "profileState"
            ];

            constructor(
                $localStorage: Storage,
                profileState: ProfileState
            ) {
                if (PendoInitialization.initialized) return;

                var profile = $localStorage["userProfileLocal"] as UserProfileLocalStorage;
                if (profile) {
                    profileState.getUserSession().then(userSession => {
                        var visitorInfo = PendoInitialization.getVisitorInfo(profile, userSession);
                        window.pendo.initialize(visitorInfo);
                        PendoInitialization.initialized = true;
                    });
                }
            }

            private static getVisitorInfo(profile: UserProfileLocalStorage, userSession: UserSession) {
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
                }
            }
        }

        angular.module("pendo").run(PendoInitialization);

    })();
}