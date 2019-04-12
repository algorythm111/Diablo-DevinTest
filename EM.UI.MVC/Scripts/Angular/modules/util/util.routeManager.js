(function() {
    angular.module("util").run(runFn);

    runFn.$inject = ["$rootScope", "$location", "$localStorage", "gatewaySvc", "$q"];
    function runFn($rootScope, $location, $localStorage, gatewaySvc, $q) {
        $rootScope.$on("$stateChangeSuccess", function (event, toState, toParams, fromState, fromParams) {
            var promise = gatewaySvc.createResource("/em/api/account/log");
            promise.set({ url: $location.absUrl(), userAgent: navigator.userAgent, reportCode: null });
        });

        $rootScope.$on("$stateChangeStart", function (event, toState, toParams, fromState, fromParams) {
            if (toState.onEnter) {
                toState.onEnter(); // do this to get the currentContext set up.
                if ($localStorage.userProfileLocal.accessibleMenus.indexOf(currentContext.get()) < 0) {
                    event.preventDefault();
                    window.location.href = "/em/error/unauthorized";
                }
            } // If there is no onEnter method we don't know what the current state maps to.
        });
    }
})();