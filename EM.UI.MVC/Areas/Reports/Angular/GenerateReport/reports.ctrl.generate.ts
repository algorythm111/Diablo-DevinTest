(function () {

    angular.module('reports').controller('reportGenerateController', ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "$window", "profileState", "uiGridConstants", "uiAlertsService"];
    function ctrlFn(reportSvc, reportGatewaySvc, $window, profileState, uiGridConstants, uiAlertsService) {
        let vm = this;

        currentContext.set("REPORTS");

        vm.reportService = reportSvc;
        vm.gateway = reportGatewaySvc;
        vm.pageName = "All Reports";
        vm.actionList = [];
        vm.detailRelativeUrl = '';
        vm.roleId = profileState.storage.roleId;
        vm.staticData = [];
        vm.spinnerStatus = { active: false };

        vm.generateReportColumnDefs = [
            {
                field: "category",
                displayName: "CATEGORY",
                visible: true,
                minWidth: 100,
                filter: { type: "select" },
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.category}}</div>"
            },
            {
                field: "subCategory",
                displayName: "SUBCATEGORY",
                visible: true,
                minWidth: 125,
                filter: { type: "select" },
                child: true,
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.subCategory}}</div>"
            },
            {
                field: "reportId",
                displayName: "REPORT ID",
                visible: false,
                minWidth: 50,
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.reportId}}</div>"
            },
            {
                field: "name",
                displayName: "REPORT TITLE",
                visible: true,
                minWidth: 400,
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-title-ellipsis report-text-down-5'>{{row.entity.name}}</div>"
            },
            {
                field: "isCustomizable",
                displayName: "CUSTOMIZABLE",
                width: 150,
                visible: true,
                cellFilter: "friendlyBoolFilter",
                filterCellFiltered: true,
                filter: {
                    term: "1",
                    type: uiGridConstants.filter.SELECT,
                    selectOptions: [{ value: "Yes", label: "Yes" }, { value: "No", label: "No" }]
                }
            },
            {
                field: "isFavorite",
                displayName: "FAVORITE",
                width: 100,
                visible: true,
                cellFilter: "friendlyBoolFilter",
                filterCellFiltered: true,
                filter: {
                    term: "1",
                    type: uiGridConstants.filter.SELECT,
                    selectOptions: [{ value: "Yes", label: "Yes" }, { value: "No", label: "No" }]
                },
                cellTemplate:
                    "<div class='text-center'><i ng-class='{\"ri-star-fill ri-2x\": row.entity.isFavorite, \"ri-star-line ri-2x\": !row.entity.isFavorite }' aria-hidden='true' ng-click='grid.appScope.favoriteClick(row.entity)'></i></div>"
            },
            {
                field: "reportCode",
                displayName: "QUICK LOOK",
                visible: true,
                filteringDisabled: true,
                width: 108,
                cellTemplate:
                    "<div class='text-center'><i ng-class='{\"ri-search-eye-line ri-2x report-icon-not-favorite\": true }' aria-hidden='true' ng-click='grid.appScope.showQuickLook(row.entity)'><a href='#' onclick='grid.appScope.showQuickLook(row.entity)'></a></i></div>"
            }
        ];

        vm.columnDefs = vm.generateReportColumnDefs;

        vm.onclickfunc = function (rowEntity) {
            if (!rowEntity.isAdhocReport) {
                $window.location = "/em/Reports/LaunchLogiReport/" + rowEntity.logiReportId;
            }
            else {
                $window.location = "/em/Reports/LaunchCustomReport/" + rowEntity.logiReportId;
            }
        };

        // things to pass into the directive local scope
        vm.gridScopeObjects = {
            detailClick: function (row) {
                vm.onclickfunc(row.entity);
            },
            favoriteClick: function (item) {
                item.isFavorite = !item.isFavorite;
                vm.gateway.updateLogiFavorite(item);
            },
            showQuickLook: function (item) {
                //This code needs to be updated once NextGen documentation is ready for Quick Look.
            }
        }

        vm.getAllLogiReportsFromDB = function () {
            vm.spinnerStatus.active = true;
            vm.reportService.getLogiLogonSession()
                .then(() => {
                    return vm.reportService.getAllReportsFromManaged();
                })
                .then(() => {
                    return vm.reportService.getAllLogiReports();
                })
                .then((response) => {
                    vm.staticData = angular.copy(response.data);
                })
                .catch((error) => {
                    if (angular.isDefined(error)) {
                        uiAlertsService.danger(error);
                    }
                })
                .finally(() => {
                    vm.spinnerStatus.active = false;
                });
        }

        vm.getAllLogiReportsFromDB();

        ////Getting Logi Symphony Session Info
        //vm.reportService.getLogiLogonSession();

        ////Getting Logi Symphony Session Info
        //vm.reportService.getAllReportsFromManaged();
        //// Data load
        //let dataPromise = vm.reportService.getAllLogiReports();
        //vm.datasourcePromise = dataPromise;
    }

})();
