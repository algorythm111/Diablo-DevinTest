"use strict";
var settings;
(function (settings) {
    var restrictions;
    (function (restrictions) {
        var RouteConfig = /** @class */ (function () {
            function RouteConfig($stateProvider, $urlRouterProvider) {
                this.$stateProvider = $stateProvider;
                this.$urlRouterProvider = $urlRouterProvider;
            }
            RouteConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
            return RouteConfig;
        }());
        restrictions.RouteConfig = RouteConfig;
        (function () {
            angular.module('settings.restrictions')
                .config(RouteConfig);
        })();
    })(restrictions = settings.restrictions || (settings.restrictions = {}));
})(settings || (settings = {}));
//# sourceMappingURL=setings.restrictions.route.js.map