(function () {

    angular.module("reports").controller("logiCreateReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$localStorage"];

    function ctrlFn(reportSvc, $localStorage) {

        let ctrl = this;
        var url = null;
        var reportRendered = false;
        var dataSource = [];
        let addVisualobserver = null;
        let initialLoad = true;
        let reportName = null;

        ctrl.DropdownSelected = DropdownSelected;
        ctrl.reportService = reportSvc;

        reportSvc.isInitialized.initialized = false
        url = $localStorage["LogiDiscoveryURL"];
        const getEmbedManagerPromise = window.initComposerEmbedManager({
            getToken: function () {
                // transform for the embed syntax
                return reportSvc.getLogiDataDiscoveryToken().then((result) => { // getToken function uses the Trusted Access API
                    return {
                        access_token: result.data,
                        expires_in: $localStorage["LogiSessionTimeout"],
                    };
                });
            },
        },
            url,

        );
        getEmbedManagerPromise.then((embedManager) => {
            embedManager.createComponent("dashboard", {}).then(component => {
                // Select the HTML element where the component will be rendered
                const htmlElement = document.getElementById('CustomizeBIReport');

                // Render the component into the selected HTML element with specified dimensions
                component.render(htmlElement, { width: '100%', height: '100%' });
                reportRendered = true;
                component.addEventListener("composer-dashboard-ready", (e) => {
                    dashboardReady();
                });

                component.addEventListener("composer-dashboard-saved", (e) => {
                    saveReport(e.detail.dashboard);
                });
            }).catch(error => {
                console.error('Error creating or rendering component:', error);
            });
        });

        document.addEventListener("DOMContentLoaded", function (event) { });

        // Data load
        reportSvc.getLogiReportCatSubCat().then(function (response) {

            let categories : KeyValuePair<number, string>[] = response.data.map(item => ({
                key: item.categoryId,
                value: item.categoryName
            }));

            dataSource = response.data;

            ctrl.categoryDataSource = categories;
            ctrl.selectedCategory = null;
        }).catch(function (error) {
            // Handle errors if needed
            console.error('Error in controller:', error);
        });

        function DropdownSelected(dropdown) {
            console.log(ctrl.selectedCategory);
            if (dropdown == 'category') {
                dataSource.forEach(item => {
                    if (item.categoryId == ctrl.selectedCategory.key) {
                        ctrl.subCategoryDataSource = item.reportSubcategories;
                        ctrl.selectedSubCategory = null;
                    }
                });
            }
        }

        function dashboardReady() {
            if (initialLoad) {
                
                var visualizationMenu = document.querySelector('[data-testid="add-visualization-menu"]') as HTMLElement;
                visualizationMenu.style.display = "none";
                var arrow = document.querySelector('.bp3-popover-arrow') as HTMLElement;
                arrow.style.display = "none";

                setTimeout(() => {
                    var addVisualBtn = document.querySelector('[data-testid="dashboard-add-visualization-button"]');
                    if (addVisualBtn) {
                        addVisualBtn.addEventListener("click", (e) => {
                            addVisual();
                        });
                    }
                    var saveBtn = document.querySelector('[data-testid="dashboard-save-menu-button"]');
                    if (saveBtn) {
                        saveBtn.addEventListener("click", (e) => {
                            setTimeout(() => {
                                customizeSavePopup();
                            }, 30);
                        });
                    }
                }, 40);

                const now = new Date();
                reportName = now.toISOString() + '- Report';
                let parentContainer = document.querySelector('.dashboard-title-control');
                let textElement = parentContainer.querySelector('.bp3-editable-text-content');
                if (textElement && textElement.textContent == 'Untitled dashboard') {
                    textElement.textContent = reportName;
                }

                initialLoad = false;
            } 
        }
        function addVisual() {
            addVisualobserver = observeDOMChanges(onAddEntityDOMChange);
        }
        function customizeSavePopup() {
            var input = document.querySelector('[data-testid="save-name-input"]') as HTMLInputElement;
            if (input && input.value == 'Untitled dashboard') {
                input.value = reportName;
                //input.setAttribute('value', 'testing');
            }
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
            console.log(report.id);
            initialLoad = true;
            setTimeout(() => { dashboardReady(); }, 60);
        }

    }
})();
