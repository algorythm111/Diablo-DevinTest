namespace admin.analytics {
  (function () {

    angular.module('admin.analytics').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

      //set default state

      // default route
      $urlRouterProvider.when("", "OutcomeScenarios");

      $stateProvider.state('OutcomeScenarios', {
        url: '/OutcomeScenarios',
        templateUrl: '/EM/Areas/Administration/Angular/Analytics/admin.analytics.outcome-scenarios.tmpl.html',
        controller: 'adminAnalyticsOutcomeScenariosController as ctrl',
        onEnter: function () {
          currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
        }
      });

    }
  })();
}