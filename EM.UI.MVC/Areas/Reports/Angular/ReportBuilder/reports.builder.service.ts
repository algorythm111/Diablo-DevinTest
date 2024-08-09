(function () {
        angular.module("reports.builder").service("reportBuilderService", service);

        service.$inject = ["gatewaySvc", "tokenSvc"];

        function service(gatewaySvc, tokenSvc) {
            var svc = this;

            svc.getOptions = function() {
                return gatewaySvc.createResource("/EM/api/reports/options").query().$promise;
            };

            svc.getBuildableReports = function () {
                return gatewaySvc.createResourceWithParams('/EM/api/reports/builder/buildableReports', {}, true).query().$promise;
            };

            svc.getReportDetails = function (reportCode) {
                return gatewaySvc.createResourceWithParams('/EM/api/reports/builder/reportDetails/:reportCode', { reportCode: reportCode })
                    .query().$promise;
            };

            svc.getInteractiveReport = function (reportCode) {
                return gatewaySvc.createResourceWithParams('/em/Reports/Interactive', null, false)
                    .set({ reportCode: reportCode }).$promise;
            };

            svc.createInteractivePopupWindow = function(data, subcategories) {
                var windowWidth = screen.availWidth - 20;
                var windowHeight = screen.availHeight - 100;
                var windowOptions = "left=20,top=20,status=no,resizable=yes,scrollbars=yes,menubar=yes,toolbar=no,width=" + windowWidth + ",height=" + windowHeight;
                var reportWindow = window.open('/em/Reports/Loader', '_blank', windowOptions);

                window.constructObj = {
                    data: data,
                    token: gatewaySvc.defaultCsrfAuth()['csrf-token'],
                    url: '/em/api/Reports/Interactive',
                    computedColumnUrl: '/em/api/Reports/computedcolumn',
                    deleteCustomColumnUrl: '/em/api/Reports/deletecomputedcolumn',
                    validationUrl: '/em/api/Reports/validateexpression',
                    subcategories: subcategories
                };

                reportWindow.focus();
            };

        }
    }
)();
