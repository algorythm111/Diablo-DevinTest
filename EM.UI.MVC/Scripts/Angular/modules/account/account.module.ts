module account {
    /**
      * The {@link accountModule} is the root app module for the entire
      * application as this is the first module loaded by AngularJS.
      */
    export const accountModule = angular.module("account",
        [
            "gateway",
            "ngResource",
            "ngStorage",
            "ngAnimate",
            "treasure-overlay-spinner",
            "ui.bootstrap",
            "userprofile",
            "util",
            "uic",
            "ui.router"
        ])
        .config([
            "$locationProvider", "$qProvider",
            ($locationProvider: ng.ILocationProvider, $qProvider: ng.IQProvider): void => {
                // Starting with AngularJS version 1.6, the default client-side hash prefix
                // changed from an empty string to a "!" which means everything to the right
                // of the # in URLs will begin with a bang ("!") character.
                // This breaks all current hard-coded URLs with a client-side prefix in them.
                // The following configuration change resets the hash bang prefix back to en
                // empty string and affects all other modules and route configurations as a 
                // result.
                $locationProvider.hashPrefix("");
                $qProvider.errorOnUnhandledRejections(false);
            }]
        );
}
