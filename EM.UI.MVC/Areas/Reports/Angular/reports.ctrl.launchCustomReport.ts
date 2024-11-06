(function () {

    angular.module("reports").controller("launchCustomReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$window", "uiAlertsService"];

    function ctrlFn(reportSvc, $window, uiAlertsService) {

        let ctrl = this;
        let url = null;
        let addVisualobserver = null;
        let visualTypeobserver = null;
        let contextMenuVisualObserver = null;
        let observingContextMenu = false;
        let initialLoad = true;
        let currentCategoryId = 0;
        let currentSubcategoryId = 0;
        const myReportsCategoryId = 13;
        const updateSuccess = 'Updated successfully.';

        ctrl.reportService = reportSvc;
        ctrl.onDropdownChange = onDropdownChange;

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
            currentCategoryId = response.categoryId;
            currentSubcategoryId = response.subCategoryId;
            // Loading subcategories for category My Reports 
            reportSvc.getLogiReportCatSubCat(myReportsCategoryId).then(function (response) {

                let categories: KeyValuePair<number, string>[] = response.data.map(item => ({
                    key: item.categoryId,
                    value: item.categoryName
                }));

                ctrl.categoryDataSource = categories;
                ctrl.selectedCategory = categories[0];
                ctrl.subCategoryDataSource = response.data[0].reportSubcategories;
                ctrl.subCategoryDataSource.forEach(item => {
                    if (item.id === currentSubcategoryId) {
                        ctrl.selectedSubCategory = item;
                    }
                });
            }).catch(function (error) {
                // Handle errors if needed
                console.error('Error in controller:', error);
            });
        });
        promise.catch(function (error) {
            if (angular.isDefined(error.data)) {
                console.log(error);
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
                    const report = document.querySelector('[data-testid="dashboard"]');
                    if (report) {
                        report.addEventListener('contextmenu', (e) => {
                            if (!observingContextMenu) {
                                contextMenuVisualObserver = observeDOMChanges(onContextMenuVisualTypesDOMChange);
                                observingContextMenu = true;
                            }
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

        // Callback function to handle Visual Types DOM changes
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
                        var backButton = document.querySelector('[data-testid="back"]');
                        if (backButton) {
                            backButton.removeEventListener("click", (e) => {
                                visualTypeobserver = observeDOMChanges(onVisualTypesDOMChange);
                            });
                            backButton.addEventListener("click", (e) => {
                                visualTypeobserver = observeDOMChanges(onVisualTypesDOMChange);
                            });
                        }
                        return;
                    }
                }
            }
        }

        // Callback function to handle Context Menu Visual Types DOM changes
        // This will handle observing dom changes to eliminate visual types other than table when revisualizing report using context menu.
        function onContextMenuVisualTypesDOMChange(mutations) {
            for (let mutation of mutations) {
                if (mutation.addedNodes.length) {
                    const dialog = document.querySelector('[data-testid="vis-type-menu-item-RAW_DATA_TABLE"]');
                    // Check if the options list or the popup is present
                    if (dialog) {
                        // Stop observing after options are found
                        contextMenuVisualObserver.disconnect();
                        observingContextMenu = false;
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
            let visualizationMenu = document.querySelector('[data-testid="add-visualization-menu"]') as HTMLElement;
            if (visualizationMenu != null)
                visualizationMenu.style.display = "none";
            let arrow = document.querySelector('.bp3-popover-arrow') as HTMLElement;
            if (arrow != null)
                arrow.style.display = "none";
        }

        function onDropdownChange() {
            const saveBtn = document.querySelector('[data-testid="dashboard-save-menu-button"]') as HTMLElement;
            if (ctrl.selectedSubCategory && ctrl.selectedCategory && (currentSubcategoryId != ctrl.selectedSubCategory.id || currentCategoryId != ctrl.selectedCategory.key) && saveBtn && saveBtn.hasAttribute('disabled')) {
                saveBtn.removeAttribute('disabled');
                saveBtn.classList.remove('bp3-disabled');
                saveBtn.addEventListener("click", updateCatSubcat);
            }
            else {
                saveBtn.setAttribute('disabled', '');
                saveBtn.classList.add('bp3-disabled');
                saveBtn.removeEventListener("click", updateCatSubcat);
            }
        }

        function updateCatSubcat() {
            var logireport = <LogiReport>{
                reportId: null,
                reportCode: null,
                logiReportId: customReportId,
                category: ctrl.selectedCategory.value,
                categoryId: ctrl.selectedCategory.key,
                subCategory: ctrl.selectedSubCategory.name,
                subCategoryId: ctrl.selectedSubCategory.id,
                name: ctrl.reportName,
                description: null,
                storedProcedureName: null,
                tempTable: null,
                companySpecific: null,
                companyId: 0,
                isFavorite: null,
                isDeleted: null,
                isSystemGenerated: false,
                isAdhocReport: false,
                isCustomizable: true,

                role: null,
                userId: null,
            }
            reportSvc.updateCustomReportCatSubcat(logireport).then(function (response) {
                uiAlertsService.success(updateSuccess);
                currentCategoryId = logireport.categoryId;
                currentSubcategoryId = logireport.subCategoryId;
            }).catch(function (error) {
                if (angular.isDefined(error.data)) {
                    uiAlertsService.danger(error);
                }
            });

            const saveBtn = document.querySelector('[data-testid="dashboard-save-menu-button"]') as HTMLElement;
            if (saveBtn) {
                saveBtn.setAttribute('disabled','');
                saveBtn.classList.add('bp3-disabled');
                saveBtn.removeEventListener("click", updateCatSubcat);
            }

        }
    }
})();
