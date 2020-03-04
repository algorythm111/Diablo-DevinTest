(function () {

    angular.module("reports.builder").controller("reportBuilderEditorController", ctrlFn);

    ctrlFn.$inject = ["reportBuilderService", "$q", "uiAlertsService", "validationService", "$scope"];
    function ctrlFn(reportBuilderService, $q, uiAlertsService, validationService, $scope) {
        var ctrl = this;

        ctrl.wizardActiveStepIndex = -1;
        ctrl.wizardActiveStep = undefined;

        ctrl.isLoading = false;
        ctrl.validationContext = {
            step1Form: true,
            step2Form: true
        };

        ctrl.defaultCategory = { id: 13, name: "USER DEFINED" };

        // Step 1
        ctrl.categories = [ctrl.defaultCategory];
        ctrl.subCategories = [];
        ctrl.buildableReports = [];

        // Step 2
        ctrl.reportDetails = undefined;
        ctrl.lastReportCodeStep2 = undefined;
        ctrl.reportColumns = [];

        // Step 3
        ctrl.interactiveReport = undefined;
        ctrl.lastReportCodeStep3 = undefined;

        // Model
        ctrl.model = {
            // Step 1
            title: undefined,
            categoryId: ctrl.defaultCategory.id,
            subCategoryId: undefined,
            reportCode: undefined,

            // Step 2
            selectedColumns: []
        };

        ctrl.stepChanged = function(activeStepIndex, activeStep) {
            ctrl.wizardActiveStepIndex = activeStepIndex;
            ctrl.wizardActiveStep = activeStep;
        };

        ctrl.stepsCheckDisabled = function() {
            ctrl.wizardSteps[1].isDisabled = !ctrl.validationContext.step1Form;
            ctrl.wizardSteps[2].isDisabled = !ctrl.validationContext.step1Form || !ctrl.validationContext.step2Form;
        };

        ctrl.selectedColumnsChanged = function(selectedColumns) {
            ctrl.model.selectedColumns = selectedColumns;
        };

        ctrl.openInteractiveWindow = function() {
            if(ctrl.interactiveReport && ctrl.lastReportCodeStep3 === ctrl.model.reportCode) {
                reportBuilderService.createInteractivePopupWindow(ctrl.interactiveReport);
            }
        };

        //region Action List

        ctrl.actionList = [
            {
                displayName: ""
            },
            {
                displayName: ""
            }
        ];

        //endregion Action List


        //region Wizard Steps

        ctrl.wizardSteps = [
            {
                name: "First step",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step1.template.html",
                isDisabled: false,
                isFullScreen: false,
                onInit: function() {
                    ctrl.isLoading = true;

                    var buildableReportsPromise = reportBuilderService.getBuildableReports()
                        .then(function(buildableReports){
                            ctrl.buildableReports = buildableReports;
                        });

                    $q.all([buildableReportsPromise]).then(function(results) {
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
                name: "Second step",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step2.template.html",
                isDisabled: false,
                isFullScreen: false,
                onActivate: function() {
                    if(ctrl.lastReportCodeStep2 !== ctrl.model.reportCode) {
                        ctrl.lastReportCodeStep2 = ctrl.model.reportCode;
                        ctrl.isLoading = true;

                        var reportDetailsPromise = reportBuilderService.getReportDetails(ctrl.lastReportCodeStep2)
                            .then(function(reportDetails) {
                                ctrl.reportDetails = reportDetails;
                                ctrl.reportColumns = reportDetails.availableColumns.map(function(column) { return column.columnHeading });
                            });

                        $q.all([reportDetailsPromise]).then(function(results) {
                            ctrl.isLoading = false;
                        });
                    }
                },
                canLeave: function() {
                    return new Promise((resolve, reject) => {
                        if(!ctrl.validationContext.step2Form) {
                            $scope.$broadcast("step2FormValidation", true);
                        }
                        resolve(ctrl.validationContext.step2Form);
                    });
                }
            },
            {
                name: "Third step",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step3.template.html",
                isDisabled: false,
                isFullScreen: true,
                onActivate: function() {
                    if(ctrl.lastReportCodeStep3 !== ctrl.model.reportCode) {
                        ctrl.lastReportCodeStep3 = ctrl.model.reportCode;
                        ctrl.isLoading = true;

                        var interactiveReportPromise = reportBuilderService.getInteractiveReport(ctrl.model.reportCode)
                            .then(function (interactiveReport) {
                                ctrl.interactiveReport = interactiveReport;
                            });

                        $q.all([interactiveReportPromise]).then(function(results) {
                            ctrl.isLoading = false;
                        });
                    }
                }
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

        $scope.$watch('ctrl.step2Form.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                ctrl.validationContext.step2Form = value;
            }
            ctrl.stepsCheckDisabled();
        });
        $scope.$on("step2FormValidation", function () {
            validationService.setFormDirty(ctrl.step2Form);
        });

        //endregion Validation

        //region Initialization

        ctrl.init = function() {
            ctrl.isLoading = true;

            var optionsPromise = reportBuilderService.getOptions()
                .then(function(response){
                    ctrl.subCategories = response.subcategories;
                });

            $q.all([optionsPromise])
                .then(function(results) {
                    ctrl.isLoading = false;
                });
        };

        ctrl.init();

        //endregion Initialization

    }

})();
