"use strict";
(function () {
    'use strict';
    angular
        .module('StyleGuide')
        .config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        // default route
        $urlRouterProvider.when('', 'StyleGuideMain');
        $stateProvider.state('StyleGuideMain', {
            url: '/StyleGuideMain',
            templateUrl: '/EM/Areas/StyleGuide/Angular/StyleGuide.tmpl.main.html'
        });
    }
})();
//# sourceMappingURL=StyleGuide.route.js.map