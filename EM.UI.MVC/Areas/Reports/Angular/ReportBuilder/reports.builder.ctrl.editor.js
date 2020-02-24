(function () {

    angular.module("reports.builder").controller("reportBuilderEditorController", ctrlFn);

    ctrlFn.$inject = ["reportBuilderService"];
    function ctrlFn(reportBuilderService) {
        var ctrl = this;

        ctrl.isLoading = false;

        ctrl.defaultCategory = { id: 13, name: "USER DEFINED" };

        ctrl.categories = [ctrl.defaultCategory];
        ctrl.subCategories = [];

        ctrl.activeStep = undefined;
        ctrl.activeStepIndex = -1;

        ctrl.model = {
            categoryId: ctrl.defaultCategory.id
        };

        ctrl.stepChanged = function(activeStepIndex, activeStep) {
            ctrl.activeStepIndex = activeStepIndex;
            ctrl.activeStep = activeStep;
        };
        
        //region Action List

        ctrl.actionList = [
            {
                displayName: "Create Participant Report"
            },
            {
                displayName: "Create Grants Report"
            }
        ];

        //endregion Action List


        //region Wizard Steps

        ctrl.wizardSteps = [
            {
                name: "First step",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step1.template.html",
                isDisabled: false,
                isFullScreen: false
            },
            {
                name: "Second step",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step2.template.html",
                isDisabled: false,
                isFullScreen: false
            },
            {
                name: "Third step",
                template: "/em/Areas/Reports/Angular/ReportBuilder/reports.builder.step3.template.html",
                isDisabled: false,
                isFullScreen: true
            }
        ];

        //endregion Wizard Steps


        //region Initialization

        ctrl.init = function() {
            ctrl.isLoading = true;
            reportBuilderService.getOptions()
                .then(function(response){
                    ctrl.subCategories = response.subcategories;
                    ctrl.isLoading = false;
                });
        };

        ctrl.init();

        //endregion Initialization

    }

})();
