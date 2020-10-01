namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .service("analyticsGatewaySvc", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
      var me = this;

    }

  })();
}
