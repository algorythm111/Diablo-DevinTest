(function () {

    angular.module("reports").controller("launchLogiReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "$scope", "uiAlertsService", "$sessionStorage"];
    function ctrlFn(reportSvc, reportGatewaySvc, $scope, uiAlertsService, $sessionStorage) {
        let ctrl = this;
        ctrl.reportService = reportSvc;
        ctrl.gateway = reportGatewaySvc;
        const LogiLogonSession = "LogiLogonSession";
        ctrl.allowCatSubcatUpdate = false;

        let currentCategoryId = 0;
        let currentSubcategoryId = 0;
        ctrl.onDropdownChange = onDropdownChange;
        ctrl.changed = true;
        const myReportsCategoryId = 13;
        const updateSuccess = "Updated successfully.";
        const generateReportPageUrl = "/em/Reports/GenerateReport";

        //For logi session alive
        ctrl.waitingTime = 15 * 60 * 1000;
        ctrl.lastTimeUpdate = new Date();

        let pathArray = window.location.pathname.split("/");
        ctrl.logiReportId = pathArray.pop();
        ctrl.reportName = ctrl.reportService.isNullOrEmptyOrUndefined(ctrl.reportName) ? ctrl.logiReportId : ctrl.reportName;
        const errorOccured = "Error occured. Please try again.";
        ctrl.updateCatSubcat = updateCatSubcat;
        //Loading of Logi IFrame.
        reportSvc.isInitialized.initialized = false;
        let promise = ctrl.reportService.getInfoForLogiReport(ctrl.logiReportId);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            ctrl.reportName = ctrl.reportService.isNullOrEmptyOrUndefined(response.name) ? ctrl.logiReportId : response.name;
            ctrl.allowCatSubcatUpdate = !response.isSystemGenerated;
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

            if (!ctrl.reportService.isNullOrEmptyOrUndefined(ctrl.logiReportId) && !ctrl.reportService.isNullOrEmptyOrUndefined(response.logiBaseUrl) &&
                !ctrl.reportService.isNullOrEmptyOrUndefined($sessionStorage[LogiLogonSession].toString())) {
                ctrl.listenLogiReport(ctrl.logiReportId, response.logiBaseUrl);
            } else {
                uiAlertsService.danger(errorOccured);
            }
        }).catch(function (error) {
            if (error.status == "401") {
                window.location.href = generateReportPageUrl;
            }
            else if (angular.isDefined(error.data)) {
                uiAlertsService.danger(error);
            }
        });


        document.addEventListener("DOMContentLoaded", function (event) { });
        ctrl.listenLogiReport = function (logiReportId, logiBaseUrl) {
            let embedOptions = {
                dundasBIUrl: logiBaseUrl + "/managed",
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: logiReportId,
                sessionToken: $sessionStorage[LogiLogonSession],
                viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
                otherUrlParameterOptions: [new dundas.embed.UrlParameterOption("e", "false"),
                new dundas.embed.UrlParameterOption("vo", "viewonly")],
            };

            let dundasApp = dundas.embed.create(document.getElementById('GenerateBIReport'), embedOptions);
            dundasApp.load();
        };

        function updateCatSubcat() {
            let logireport = <LogiReport>{
                reportId: null,
                reportCode: null,
                logiReportId: ctrl.logiReportId,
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
        }

        function onDropdownChange() {
            if (ctrl.selectedSubCategory && ctrl.selectedCategory && (currentSubcategoryId != ctrl.selectedSubCategory.id || currentCategoryId != ctrl.selectedCategory.key)) {
                ctrl.changed = false;
            }
            else {
                ctrl.changed = true;
            }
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
