namespace settings.restrictions {
    export class RouteConfig {

        static readonly $inject = ["$stateProvider", "$urlRouterProvider"];
        constructor(
            private $stateProvider,
            private $urlRouterProvider
        ) { }
    }

    (function () {
        angular.module('settings.restrictions')
            .config(RouteConfig);
    })();
}