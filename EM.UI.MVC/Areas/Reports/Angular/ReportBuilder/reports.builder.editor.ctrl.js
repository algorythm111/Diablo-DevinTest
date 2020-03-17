(function () {

    angular.module("reports.builder").controller("reportBuilderEditorController", ctrlFn);

    ctrlFn.$inject = ["reportBuilderService", "$q", "validationService", "$scope"];
    function ctrlFn(reportBuilderService, $q, validationService, $scope) {
        var ctrl = this;

        ctrl.wizardActiveStepIndex = -1;
        ctrl.wizardActiveStep = undefined;

        ctrl.isLoading = false;
        ctrl.validationContext = {
            step1Form: true
        };

        ctrl.defaultCategory = { id: 13, name: "USER DEFINED" };

        // Step 1
        ctrl.categories = [ctrl.defaultCategory];
        ctrl.subCategories = [];
        ctrl.buildableReports = [];

        // Step 2
        ctrl.reportDetails = undefined;
        ctrl.lastReportCodeStep = undefined;
        ctrl.reportColumns = [];

        ctrl.interactiveReport = undefined;
        ctrl.interactiveReportPromise = undefined;

        // Model
        ctrl.model = {
            title: undefined,
            categoryId: ctrl.defaultCategory.id,
            subCategoryId: undefined,
            reportCode: undefined,

            // Step 2
            selectedColumns: []
        };

        ctrl.changeReportCode = function() {
            ctrl.stepsCheckDisabled();
        };

        ctrl.stepChanged = function(activeStepIndex, activeStep) {
            ctrl.wizardActiveStepIndex = activeStepIndex;
            ctrl.wizardActiveStep = activeStep;
        };

        ctrl.stepsCheckDisabled = function() {
            ctrl.wizardSteps[1].isDisabled = !ctrl.validationContext.step1Form;
            ctrl.wizardSteps[2].isDisabled = !ctrl.validationContext.step1Form
                || ctrl.lastReportCodeStep !== ctrl.model.reportCode
                || !ctrl.model.selectedColumns
                || ctrl.model.selectedColumns.length === 0;
        };

        ctrl.selectedColumnsChanged = function(selectedColumns) {
            ctrl.model.selectedColumns = selectedColumns;
            ctrl.stepsCheckDisabled();
        };

        ctrl.openInteractiveWindow = function() {
            ctrl.isLoading = true;
            window.reportBuilderModel = undefined;
            ctrl.interactiveReportPromise.then(function() {
                var filteredInteractiveReport = Object.assign({}, ctrl.interactiveReport);
                filteredInteractiveReport.ColumnInformation = ctrl.model.selectedColumns.map(function(selectedColumn, index){
                    var filteredColumnInfo = Object.assign({}, ctrl.interactiveReport.ColumnInformation.find(function(columnInfo){
                       return columnInfo.ColumnHeading === selectedColumn;
                    }));
                    filteredColumnInfo.ShowOnReport = true;
                    return filteredColumnInfo;
                });
                ctrl.interactiveReport.ColumnInformation
                    .filter(function(columnInfo){
                        return ctrl.model.selectedColumns.findIndex(function(selectedColumn){
                            return columnInfo.ColumnHeading === selectedColumn;
                        }) === -1;
                    })
                    .forEach(function(columnInfo){
                        var filteredColumnInfo = Object.assign({}, columnInfo);
                        filteredColumnInfo.ShowOnReport = false;
                        filteredInteractiveReport.ColumnInformation.push(filteredColumnInfo);
                    });
                window.reportBuilderModel = ctrl.model;
                reportBuilderService.createInteractivePopupWindow(filteredInteractiveReport, ctrl.subCategories);
                ctrl.isLoading = false;
            });
        };

        //region Action List

        ctrl.actionList = [
           /* {
                displayName: ""
            },
            {
                displayName: ""
            }*/
        ];

        //endregion Action List


        //region Wizard Steps

        ctrl.wizardSteps = [
            {
                name: "REPORT TITLE",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step1.template.html",
                isDisabled: false,
                onInit: function() {
                    ctrl.isLoading = true;

                    var buildableReportsPromise = reportBuilderService.getBuildableReports()
                        .then(function(buildableReports){
                            ctrl.buildableReports = buildableReports;
                        });

                    var optionsPromise = reportBuilderService.getOptions()
                        .then(function(response){
                            ctrl.subCategories = response.subcategories;
                        });

                    $q.all([buildableReportsPromise, optionsPromise]).then(function(results) {
                        ctrl.isLoading = false;
                    });
                },
                canLeave: function() {
                    return new Promise(function(resolve, reject) {
                        if(!ctrl.validationContext.step1Form) {
                            $scope.$broadcast("step1FormValidation", true);
                        }
                        resolve(ctrl.validationContext.step1Form);
                    });
                }
            },
            {
                name: "SELECT COLUMNS",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step2.template.html",
                isDisabled: false,
                onActivate: function() {
                    if(ctrl.lastReportCodeStep !== ctrl.model.reportCode) {
                        ctrl.lastReportCodeStep = ctrl.model.reportCode;
                        ctrl.model.selectedColumns = [];
                        ctrl.reportDetails = ctrl.interactiveReport = undefined;
                        ctrl.reportColumns = [];
                        ctrl.isLoading = true;

                        var reportDetailsPromise = reportBuilderService.getReportDetails(ctrl.lastReportCodeStep)
                            .then(function(reportDetails) {
                                ctrl.reportDetails = reportDetails;
                                ctrl.reportColumns = reportDetails.availableColumns.map(function(column) { return column.columnHeading });
                            });

                        ctrl.interactiveReportPromise = reportBuilderService.getInteractiveReport(ctrl.model.reportCode)
                            .then(function (interactiveReport) {
                                ctrl.interactiveReport = interactiveReport;
                            });

                        $q.all([reportDetailsPromise]).then(function(results) {
                            ctrl.isLoading = false;
                        });
                    }
                }
            },
            {
                name: "CONFIRM REPORT",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step3.template.html",
                isDisabled: false
            }
        ];

        //endregion Wizard Steps


        //region Validation

        $scope.$watch('ctrl.step1Form.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                ctrl.validationContext.step1Form = value;
            }
            ctrl.stepsCheckDisabled();
        });

        $scope.$on("step1FormValidation", function () {
            validationService.setFormDirty(ctrl.step1Form);
        });

        //endregion Validation

        //region Initialization

        ctrl.init = function() {
        };

        ctrl.init();

        //endregion Initialization

    }

})();
