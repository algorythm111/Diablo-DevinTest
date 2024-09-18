(function () {

    angular.module("reports").controller("logiCreateReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService", "$window"];

    function ctrlFn(reportSvc, $scope, uiAlertsService, $window) {

        let ctrl = this;
        var url = null;
        var reportRendered = false;
        var dataSource = [];

        ctrl.loadReportBuilder = loadReportBuilder;
        ctrl.DropdownSelected = DropdownSelected;
        ctrl.reportService = reportSvc;
        function loadReportBuilder(form) {
            if (ctrl.selectedCategory != null && ctrl.selectedSubCategory != null && !reportRendered) {
                reportSvc.isInitialized.initialized = false;
                const getEmbedManagerPromise = window.initComposerEmbedManager({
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

                        component.addEventListener("composer-dashboard-deleted", (e) => {
                            deleteReport(e.detail.dashboard);
                        });
                        
                    }).catch(error => {
                        console.error('Error creating or rendering component:', error);
                    });
                });
            }
            else {
                angular.forEach(form.$error.required, function (field) {
                    field.$touched = true;
                });
            }
        }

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
                ctrl.form.category.$touched = true;
                
            }
            else {
                ctrl.form.subcategory.$touched = true;
            }
        }

        function dashboardReady() {
            setTimeout(() => {
                var addVisualBtn = document.querySelector('[data-testid="dashboard-add-visualization-button"]');
                addVisualBtn.addEventListener("click", (e) => {
                    setTimeout(() => {
                        customizeUI(); 
                    }, 30);
                });
                var saveBtn = document.querySelector('[data-testid="dashboard-save-menu-button"]');
                saveBtn.addEventListener("click", (e) => {
                    setTimeout(() => {
                        customizeSavePopup();
                    }, 30);
                });
                
            customizeUI();
            }, 30);
        }
        function customizeUI() {
            var addVisualMenu = document.querySelector('[data-testid="add-visualization-menu"]');
            var visualOptions = addVisualMenu.querySelectorAll('li');
            addVisualMenu.removeChild(visualOptions[1]);

            let parentContainer = document.querySelector('.dashboard-title-control');
            let textElement = parentContainer.querySelector('.bp3-editable-text-content');
            if (textElement && textElement.textContent == 'Untitled dashboard') {
                textElement.textContent = 'testing';
            }
        }

        function customizeSavePopup() {
            var input = document.querySelector('[data-testid="save-name-input"]') as HTMLInputElement;
            if (input && input.value == 'Untitled dashboard') {
                input.value = 'testing';
                //input.setAttribute('value', 'testing');
            }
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

    } 
})();
