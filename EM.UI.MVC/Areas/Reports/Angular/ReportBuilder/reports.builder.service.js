(function () {
        angular.module("reports.builder").service("reportBuilderService", service);

        service.$inject = ["gatewaySvc", "tokenSvc"];

        function service(gatewayService, tokenSvc) {
            var svc = this;

            svc.getOptions = function() {
                return gatewayService.createResource("/EM/api/reports/options").query().$promise;
            };

            svc.getBuildableReports = function () {
                return gatewayService.createResourceWithParams('/EM/api/reports/builder/buildableReports', {}, true).query().$promise;
            };

            svc.getReportDetails = function (reportCode) {
                return gatewayService.createResourceWithParams('/EM/api/reports/builder/reportDetails/:reportCode', { reportCode: reportCode })
                    .query().$promise;
            };

            svc.getInteractiveReport = function (reportCode) {
                return gatewayService.createResourceWithParams('/em/Reports/Interactive', null, false)
                    .set({ reportCode: reportCode }).$promise;
            };

            svc.createInteractivePopupWindow = function(data) {
                var windowWidth = screen.availWidth - 20;
                var windowHeight = screen.availHeight - 100;
                var windowOptions = "left=20,top=20,status=no,resizable=yes,scrollbars=yes,menubar=yes,toolbar=no,width=" + windowWidth + ",height=" + windowHeight;
                var reportWindow = window.open('/em/Reports/Loader', '_blank', windowOptions);

                window.constructObj = {
                    data: data,
                    token: tokenSvc.getToken(),
                    url: '/em/api/Reports/Interactive',
                    computedColumnUrl: '/em/api/Reports/computedcolumn',
                    deleteCustomColumnUrl: '/em/api/Reports/deletecomputedcolumn',
                    validationUrl: '/em/api/Reports/validateexpression',
                    subcategories: []
                };
                console.log(window.constructObj);
                reportWindow.focus();
            };

        }
    }
)();
