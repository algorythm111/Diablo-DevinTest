(function() {
    'use strict';
    angular.module("uic").directive('wizard', directiveFunction);

    directiveFunction.$inject = ["$localStorage"];
    function directiveFunction($localStorage) {
        var templateUrl = "/em/Scripts/Angular/modules/uicomponents/wizard.template.html";

        var Controller = function($scope, $localStorage) {
            var vm = this;

            //region Conditions

            vm.isEnabledBack = function() {
                if(!vm.activeStep) return true;

                var activeStepIndex = vm._getActiveStepIndex();
                var backStepIndex = activeStepIndex - 1;
                var backStep = vm._getStepByIndex(backStepIndex);

                return backStep && !backStep.isDisabled;
            };

            vm.isEnabledNext = function() {
                if(!vm.activeStep) return true;

                var activeStepIndex = vm._getActiveStepIndex();
                var nextStepIndex = activeStepIndex + 1;
                var nextStep = vm._getStepByIndex(nextStepIndex);

                return nextStep && !nextStep.isDisabled;
            };

            vm.isActiveStep = function(stepIndex) {
                return stepIndex === vm._getActiveStepIndex(stepIndex);
            };

            //endregion Conditions


            //region Actions

            vm.goBack = function() {
                if(vm.activeStep) {
                    var activeStepIndex = vm._getActiveStepIndex();
                    var backStepIndex = activeStepIndex - 1;
                    if(vm.isEnabledBack()) {
                        vm._setActiveStep(backStepIndex);
                        vm.stepBack({ wizardStepIndex: backStepIndex, wizardActiveStep: vm.activeStep});
                    }
                }
            };

            vm.goNext = function() {
                if(vm.activeStep) {
                    var activeStepIndex = vm._getActiveStepIndex();
                    var nextStepIndex = activeStepIndex + 1;
                    if(vm.isEnabledNext()) {
                        vm._setActiveStep(nextStepIndex);
                        vm.stepNext({ wizardStepIndex: nextStepIndex, wizardActiveStep: vm.activeStep});
                    }
                }
            };

            vm.goToStep = function(stepIndex) {
                vm._setActiveStep(stepIndex);
            };

            //endregion Actions


            //region Other

            vm._getStepByIndex = function(stepIndex) {
                return (vm.steps && vm.steps.length > stepIndex && stepIndex >= 0)
                    ? vm.steps[stepIndex] : undefined;
            };

            vm._setActiveStep = function(stepIndex) {
                vm.activeStep = vm._getStepByIndex(stepIndex);
                if(vm.activeStep) {
                    vm.stepChanged({ wizardStepIndex: stepIndex, wizardStep: vm.activeStep });
                }
            };

            vm._getActiveStepIndex = function() {
                return vm.activeStep ? vm.steps.findIndex(step => vm.activeStep === step) : -1;
            };

            //endregion Other


            //region Initialization

            vm._initDefaultStep = function() {
                vm._setActiveStep(0);
            };

            if(!vm.activeStep) {
                vm._initDefaultStep();
            }

            //endregion Initialization
        };

        return {
            scope: {
                title: "@",
                steps: '=',
                activeStep: '=?',
                stepChanged: '&',
                stepBack: '&',
                stepNext: '&'
            },
            transclude: true,
            controller: Controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: templateUrl
        };
    }
})();
