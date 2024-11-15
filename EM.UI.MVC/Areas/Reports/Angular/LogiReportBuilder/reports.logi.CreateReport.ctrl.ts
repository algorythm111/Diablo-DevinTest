(function () {

    angular.module("reports").controller("logiCreateReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$localStorage", "$window"];

    function ctrlFn(reportSvc, $localStorage, $window) {

        let ctrl = this;
        let url = null;
        let addVisualobserver = null;
        let visualTypeobserver = null;
        let contextMenuVisualObserver = null;
        let observingContextMenu = false;
        let initialLoad = true;
        const myReportsCategoryId = 13;
        
        ctrl.reportService = reportSvc;

        reportSvc.isInitialized.initialized = false
        url = $localStorage["LogiDiscoveryURL"];
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getLogiDataDiscoveryToken().then((result) => { // getToken function uses the Trusted Access API
                    return {
                        access_token: result.data,
                        expires_in: $localStorage["LogiTokenTimeout"],
                    };
                });
            },
        },
            url,

        );
        getEmbedManagerPromise.then((embedManager) => {
            // Adding the below line to refresh the embed manager everytime we are into create report page to ensure we get the correct list of datasources.
            embedManager.refresh();
            embedManager.createComponent("dashboard", {}).then(component => {
                // Select the HTML element where the component will be rendered
                const htmlElement = document.getElementById('CustomizeBIReport');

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
        reportSvc.getLogiReportCatSubCat(myReportsCategoryId).then(function (response) {

            let categories : KeyValuePair<number, string>[] = response.data.map(item => ({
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

                hideVisualMenu()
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
            addVisualobserver = observeDOMChanges(onAddVisualDOMChange);
        }

        // hiding visual menu on first load as it directly pops up when dashboard is ready.
        function hideVisualMenu() {

            var visualizationMenu = document.querySelector('[data-testid="add-visualization-menu"]') as HTMLElement;
            visualizationMenu.style.display = "none";
            var arrow = document.querySelector('.bp3-popover-arrow') as HTMLElement;
            arrow.style.display = "none";
        }

        // Function to observe DOM changes
        function observeDOMChanges(callback) {
            var observer = new MutationObserver(callback);
            var component = document.getElementById('logi-modal-root');
            observer.observe(component, { childList: true, subtree: true });
            return observer;
        }

        // Callback function to handle Add Button DOM changes
        function onAddVisualDOMChange(mutations) {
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
            initialLoad = true;
            setTimeout(() => { reportReady(); }, 60);
        }

        function deleteReport(report) {
            reportSvc.deleteLogiReport(report.id);
            $window.location = "/em/Reports/GenerateReport";
        }

    }
})();
