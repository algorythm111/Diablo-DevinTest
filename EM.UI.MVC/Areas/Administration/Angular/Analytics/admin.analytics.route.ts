namespace admin.analytics {
  (function () {

    angular.module('admin.analytics').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

      //set default state

      // default route
      $urlRouterProvider.when("", "Analytics");

      $stateProvider.state('Analytics', {
        url: '/Analytics',
        templateUrl: '/EM/Areas/Administration/Angular/Analytics/admin.analytics.tmpl.html',
        controller: 'adminAnalyticsController as ctrl',
        onEnter: function () {
          currentContext.set('ADMINISTRATION.ANALYTICS');
        }
      });

    }
  })();
}