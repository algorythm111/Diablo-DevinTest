
if (userProfile && userProfile.enablePendo) {
    (function () {
        angular.module("pendo").run(configFn);

        configFn.$inject = ["$localStorage"];

        function configFn($localStorage) {
            
            if ($localStorage["userProfileLocal"]) {
                var profile = $localStorage["userProfileLocal"];
                var visitorInfo = {
                    visitor: {
                        id: profile["userName"],
                        email: profile["userEmail"],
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
                window.pendo.initialize(visitorInfo);
            }
        }
    })();
}