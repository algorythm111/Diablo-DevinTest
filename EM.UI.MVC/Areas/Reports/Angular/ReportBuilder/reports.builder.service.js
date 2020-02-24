(function () {
        angular.module("reports.builder").service("reportBuilderService", service);

        service.$inject = ["gatewaySvc"];

        function service(gatewayService) {
            var svc = this;

            svc.getOptions = function() {
                return gatewayService.createResource("/EM/api/reports/options").query().$promise;
            };
        };
    }
)();
