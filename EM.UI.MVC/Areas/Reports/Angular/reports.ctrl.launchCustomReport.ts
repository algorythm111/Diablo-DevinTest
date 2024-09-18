(function () {

    angular.module("reports").controller("launchCustomReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$localStorage","$window"];

    function ctrlFn(reportSvc, $localStorage, $window) {

        let ctrl = this;
        var url = null;
        let addVisualobserver = null;
        let initialLoad = true;

        ctrl.reportService = reportSvc;

        let pathArray = window.location.pathname.split("/");
        let customReportId = pathArray.pop();

        reportSvc.isInitialized.initialized = false
        url = $localStorage["LogiDiscoveryURL"];
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            /*getToken: function () {
                // transform for the embed syntax
                return reportSvc.getLogiDataDiscoveryToken().then((result) => { 
                    return {
                        access_token: result.data,
                        expires_in: $localStorage["LogiSessionTimeout"],
                    };
                });
            },*/
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getVddTrustedAccessToken().then((result) => { // getToken function uses the Trusted Access API
                    url = result.logiVddUrl;
                    return {
                        access_token: result.trustedAccessToken,
                        expires_in: result.expiringIn,
                    };
                });
            },
        },
            url,

        );
        var reportConfig = {
            "dashboardId": customReportId,
            "header": {
                "showActions": true,
                "showTitle": true,
                "visible": true
            }
        };
        getEmbedManagerPromise.then((embedManager) => {
            embedManager.createComponent("dashboard", reportConfig).then(component => {
                // Select the HTML element where the component will be rendered
                const htmlElement = document.getElementById('GenerateBIReport');

                // Render the component into the selected HTML element with specified dimensions
                component.render(htmlElement, { width: '100%', height: '100%' });
   
                component.addEventListener("composer-dashboard-ready", (e) => {
                    reportReady();
                });

                component.addEventListener("composer-dashboard-saved", (e) => {
                    saveReport(e.detail.dashboard);
                });

                component.addEventListener("composer-dashboard-deleted", (e) => {
                    deleteReport(e.detail.dashboard);
                });

            }).catch(error => {
                console.error('Error creating or rendering component:', error);
            });
        });

        function reportReady() {
            if (initialLoad) {

                hideVisualizationMenu();

                setTimeout(() => {
                    var addVisualBtn = document.querySelector('[data-testid="dashboard-add-visualization-button"]');
                    if (addVisualBtn) {
                        addVisualBtn.addEventListener("click", (e) => {
                            addVisual();
                        });
                    }
                }, 40);

                initialLoad = false;
            }
        }
        function addVisual() {
            addVisualobserver = observeDOMChanges(onAddEntityDOMChange);
        }

        // Function to observe DOM changes
        function observeDOMChanges(callback) {
            var observer = new MutationObserver(callback);
            var component = document.getElementById('logi-modal-root');
            observer.observe(component, { childList: true, subtree: true });
            return observer;
        }

        // Callback function to handle Add Button DOM changes
        function onAddEntityDOMChange(mutations) {
            for (let mutation of mutations) {
                if (mutation.addedNodes.length) {
                    // Check if the options list or the popup is present
                    var optionsList = document.querySelector('[data-testid="add-visualization-menu"]');
                    if (optionsList) {
                        // Stop observing after options are found
                        addVisualobserver.disconnect();
                        createDashboardFromExistingVisual();
                        return;
                    }
                }
            }
        }

        function createDashboardFromExistingVisual() {
            var addExistingVisual = document.querySelector('[data-testid="add-visualization-menu-item"]') as HTMLElement;
            addExistingVisual.click();
        }

        function saveReport(report) {
            var logireport = <LogiReport>{
                reportId: null,
                reportCode: null,
                logiReportId: report.id,
                category: null,
                categoryId: null,
                subCategory: null,
                subCategoryId: null,
                name: report.name,
                description: report.description,
                storedProcedureName: null,
                tempTable: null,
                companySpecific: null,
                companyId: 0,
                isFavorite: null,
                isDeleted: null,
                isSystemGenerated: false,
                isAdhocReport: true,
                isCustomizable: null,

                role: null,
                userId: null,
            }
            reportSvc.createOrUpdateLogiReport(logireport);
        }

        function deleteReport(report) {
            reportSvc.deleteLogiReport(report.id);
            $window.location = "/em/Reports/GenerateReport";
        }

        function hideVisualizationMenu() {
            var visualizationMenu = document.querySelector('[data-testid="add-visualization-menu"]') as HTMLElement;
            visualizationMenu.style.display = "none";
            var arrow = document.querySelector('.bp3-popover-arrow') as HTMLElement;
            arrow.style.display = "none";
        }
    }
})();
