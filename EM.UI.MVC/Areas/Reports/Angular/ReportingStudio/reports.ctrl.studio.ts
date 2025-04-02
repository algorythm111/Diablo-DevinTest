(function () {

    angular.module("reports").controller("reportingStudioController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "uiAlertsService", "$sessionStorage"];
    function ctrlFn(reportSvc, reportGatewaySvc, uiAlertsService, $sessionStorage) {
        let ctrl = this;
        ctrl.reportService = reportSvc;
        ctrl.gateway = reportGatewaySvc;
        const LogiLogonSession = "LogiLogonSession";
        ctrl.changed = true;

        //For logi session alive
        ctrl.waitingTime = 15 * 60 * 1000;
        ctrl.lastTimeUpdate = new Date();

        const errorOccured = "Error occured. Please try again.";
        //Loading of Logi IFrame.
        reportSvc.isInitialized.initialized = false;
        //Calling api to get Logi session and setting it in session storage.
        let promiseLogiLogonSession = ctrl.reportService.getLogiLogonSession();
        promiseLogiLogonSession.then(function () {
            let promiseGetInfoForLogiReport = ctrl.reportService.getInfoForLogiReport();
            promiseGetInfoForLogiReport.then(function (response) {
                reportSvc.isInitialized.initialized = true;
                if (!ctrl.reportService.isNullOrEmptyOrUndefined(response.logiBaseUrl) &&
                    !ctrl.reportService.isNullOrEmptyOrUndefined($sessionStorage[LogiLogonSession].toString())) {
                    ctrl.listenLogiReport(response.logiBaseUrl);
                } else {
                    uiAlertsService.danger(errorOccured);
                }
            }).catch(function (error) {
                uiAlertsService.danger(error);
            });
        }).catch(function (error) {
            uiAlertsService.danger(error);
        });
        
        document.addEventListener("DOMContentLoaded", function (event) { });
        ctrl.listenLogiReport = function (logiBaseUrl) {
            let embedOptions = {
                dundasBIUrl: logiBaseUrl + "/managed",
                sessionToken: $sessionStorage[LogiLogonSession]
            };

            let dundasApp = dundas.embed.create(document.getElementById('ReportingStudioEmbed'), embedOptions);
            dundasApp.load();
        };
        window.addEventListener("blur", function () {
        setTimeout(() => {
            if (document.activeElement?.tagName === "IFRAME") {
                closeMenus();
            }
        }, 100);
        });

        function closeMenus() {
            // Find all open dropdowns and remove the 'open' class
            let openDropdowns = document.querySelectorAll(".dropdown-menu");
            openDropdowns.forEach(menu => {
                let parent = menu.closest(".dropdown");
                if (parent) {
                    parent.classList.remove("open"); // Remove 'open' class
                }
            });
        }

        //KeepAlive Logi Session
        ctrl.keepAliveLogiSession = setInterval(function () {
            let currTime = new Date();
            if (ctrl.getNextUpdateTime() <= currTime) {
                ctrl.gateway.keepAliveLogiSession()
                    .then(function () {
                        uiAlertsService.clearAlerts();
                        ctrl.lastTimeUpdate = currTime;
                    })
                    .catch(function () {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert('Session Timeout!!');
                    });
            }
        }, ctrl.waitingTime);

        ctrl.getNextUpdateTime = function () {
            return new Date(ctrl.lastTimeUpdate.getTime() + ctrl.waitingTime);
        };
    }
})();
