namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .service("analyticsSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["analyticsGatewaySvc", "gatewaySvc", "$q", "$localStorage", "roleEnum", "$state"];

    function svcFn(analyticsGatewaySvc, gatewaySvc, $q, $localStorage, roleEnum, $state) {
      var me = this;
      me.analyticsGateway = analyticsGatewaySvc;

      me.outcomeScenario = null;

    }

  })();
}
