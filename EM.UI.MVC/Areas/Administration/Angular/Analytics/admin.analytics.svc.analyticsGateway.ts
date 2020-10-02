namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .service("analyticsGatewaySvc", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
      var me = this;

      me.getOutcomeScenarios = function () {
        var resourse = gatewaySvc.createResource('/EM/api/capTableAnalytics/OutcomeScenarios');
        return resourse.query().$promise;
      }
      me.getOutcomeScenario = function (scenarioId) {
        var resourse = gatewaySvc.createResourceWithParams('/EM/api/capTableAnalytics/OutcomeScenarios', { id: scenarioId });
        return resourse.query().$promise;
      }
      me.createOutcomeScenario = function (outcomeScenario) {
        var resourse = gatewaySvc.createResource('/EM/api/capTableAnalytics/OutcomeScenarios');
        return resourse.set(outcomeScenario).$promise;
      }
      me.deleteOutcomeScenario = function (scenarioId) {
        var resourse = gatewaySvc.createResourceWithParams('/EM/api/capTableAnalytics/OutcomeScenarios', { id: scenarioId });
        return resourse.delete().$promise;
      }

    }

  })();
}
