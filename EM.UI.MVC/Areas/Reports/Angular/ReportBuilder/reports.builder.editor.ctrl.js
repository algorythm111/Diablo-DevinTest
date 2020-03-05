(function () {

    angular.module("reports.builder").controller("reportBuilderEditorController", ctrlFn);

    ctrlFn.$inject = ["reportBuilderService", "$q", "uiAlertsService", "validationService", "$scope"];
    function ctrlFn(reportBuilderService, $q, uiAlertsService, validationService, $scope) {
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
            ctrl.interactiveReportPromise.then(() => {
                var filteredInteractiveReport = Object.assign({}, ctrl.interactiveReport);
                filteredInteractiveReport.ColumnInformation = ctrl.interactiveReport.ColumnInformation.map(function(columnInfo){
                    var filteredColumnInfo = Object.assign({}, columnInfo);
                    filteredColumnInfo.ShowOnReport = !!ctrl.model.selectedColumns.find(function (selectedColumn) {
                        return selectedColumn === columnInfo.ColumnHeading;
                    });
                    return filteredColumnInfo;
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
                name: "Main",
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
                    return new Promise((resolve, reject) => {
                        if(!ctrl.validationContext.step1Form) {
                            $scope.$broadcast("step1FormValidation", true);
                        }
                        resolve(ctrl.validationContext.step1Form);
                    });
                }
            },
            {
                name: "Columns",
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
                name: "Customization",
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
