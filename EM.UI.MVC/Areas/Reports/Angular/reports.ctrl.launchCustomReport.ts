(function () {

    angular.module("reports").controller("launchCustomReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$localStorage","$window", "uiAlertsService"];

    function ctrlFn(reportSvc, $window, uiAlertsService) {

        let ctrl = this;
        var url = null;
        let addVisualobserver = null;
        let visualTypeobserver = null;
        let initialLoad = true;

        ctrl.reportService = reportSvc;

        let pathArray = window.location.pathname.split("/");
        let customReportId = pathArray.pop();

        ctrl.reportName = customReportId;
        let tokenTimeout = 0;

        reportSvc.isInitialized.initialized = false
        let promise = reportSvc.getInfoForLogiReport(customReportId);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            ctrl.reportName = response.name;
            url = response.logiBaseUrl + "/discovery";
            tokenTimeout = response.logiTokenTimeout != null ? response.logiTokenTimeout : 300000;
        });
        promise.catch(function (error) {
            if (angular.isDefined(error.data)) {
                uiAlertsService.danger(error);
            }
        });

        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getLogiDataDiscoveryToken().then((result) => { 
                    return {
                        access_token: result.data,
                        expires_in: tokenTimeout,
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
                const htmlElement = document.getElementById('CustomBIReport');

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

        // Loading subcategories for category My Reports 
        reportSvc.getLogiReportCatSubCat(13).then(function (response) {

            let categories: KeyValuePair<number, string>[] = response.data.map(item => ({
                key: item.categoryId,
                value: item.categoryName
            }));

            ctrl.categoryDataSource = categories;
            ctrl.selectedCategory = categories[0];
            ctrl.subCategoryDataSource = response.data[0].reportSubcategories;
            ctrl.selectedSubCategory = null;
        }).catch(function (error) {
            // Handle errors if needed
            console.error('Error in controller:', error);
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

        // Callback function to handle Add Button DOM changes
        function onVisualTypesDOMChange(mutations) {
            for (let mutation of mutations) {
                if (mutation.addedNodes.length) {
                    const dialog = document.querySelector('.bp3-dialog');
                    // Check if the options list or the popup is present
                    var header = dialog.querySelector('h4');
                    var visualTypesList = document.querySelectorAll('.bp3-menu li');
                    if (header && header.textContent.includes('Select Visual Type') && visualTypesList.length > 0) {
                        // Stop observing after options are found
                        visualTypeobserver.disconnect();
                        editVisualTypes();
                        return;
                    }
                }
            }
        }

        function createDashboardFromExistingVisual() {
            var addExistingVisual = document.querySelector('[data-testid="add-visualization-menu-item"]') as HTMLElement;
            addExistingVisual.click();
            visualTypeobserver = observeDOMChanges(onVisualTypesDOMChange);
        }

        function editVisualTypes() {
            var visualTypesList = document.querySelectorAll('.bp3-menu li');

            visualTypesList.forEach(item => {
                if (item.textContent != 'Table') {
                    item.remove();
                }
            });
        }

        function saveReport(report) {
            var logireport = <LogiReport>{
                reportId: null,
                reportCode: null,
                logiReportId: report.id,
                category: ctrl.selectedCategory.value,
                categoryId: ctrl.selectedCategory.key,
                subCategory: ctrl.selectedSubCategory.name,
                subCategoryId: ctrl.selectedSubCategory.id,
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
            let visualizationMenu = document.querySelector('[data-testid="add-visualization-menu"]') as HTMLElement;
            if (visualizationMenu != null)
                visualizationMenu.style.display = "none";
            let arrow = document.querySelector('.bp3-popover-arrow') as HTMLElement;
            if (arrow != null)
                arrow.style.display = "none";
        }
    }
})();
