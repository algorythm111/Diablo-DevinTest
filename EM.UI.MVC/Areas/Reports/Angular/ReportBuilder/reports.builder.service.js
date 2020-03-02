(function () {
        angular.module("reports.builder").service("reportBuilderService", service);

        service.$inject = ["gatewaySvc"];

        function service(gatewayService) {
            var svc = this;

            svc.getOptions = function() {
                return gatewayService.createResource("/EM/api/reports/options").query().$promise;
            };

            svc.getBuildableReports = function () {
                return gatewayService.createResourceWithParams('/EM/api/reports/builder/buildableReports', {}, true).query().$promise;
            };

            svc.getReportDetails = function (reportCode) {
                return gatewayService.createResourceWithParams('/em/api/reports/builder/reportDetails/:reportCode', { reportCode: reportCode })
                    .query().$promise;
            }
        }
    }
)();
