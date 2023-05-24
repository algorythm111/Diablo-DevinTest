(function() {
    'use strict';
    angular.module("uic").directive('wizard', directiveFunction);

    directiveFunction.$inject = [];
    function directiveFunction() {
        var templateUrl = "/em/Scripts/Angular/modules/uicomponents/wizard.template.html";

        var Controller = function($scope) {
            
            this.$onInit = (): void => {
                if (!vm.activeStep) {
                    vm._initDefaultStep();
                }
            };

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
                if(stepIndex !== vm._getActiveStepIndex())
                    vm._setActiveStep(stepIndex);
            };

            //endregion Actions


            //region Other

            vm._getStepByIndex = function(stepIndex) {
                return (vm.steps && vm.steps.length > stepIndex && stepIndex >= 0)
                    ? vm.steps[stepIndex] : undefined;
            };

            vm._setActiveStep = function(stepIndex) {
                var step = vm._getStepByIndex(stepIndex);
                if(vm.activeStep && vm.activeStep.canLeave) {
                    vm.activeStep.canLeave().then(function(canLeave) {
                        if(canLeave) {
                            vm._setActiveStepInternal(stepIndex, step);
                            $scope.$digest();
                        }
                    });
                } else {
                    vm._setActiveStepInternal(stepIndex, step);
                }
            };

            vm._setActiveStepInternal = function(stepIndex, step) {
                vm.activeStep = step;
                if(vm.activeStep) {

                    // Step.onInit()
                    if(!vm.activeStep.onceInitialized && vm.activeStep.onInit) {
                        vm.activeStep.onInit();
                    }
                    vm.activeStep.onceInitialized = true;


                    // Step.onActivate()
                    if(vm.activeStep.onActivate) {
                        vm.activeStep.onActivate();
                    }


                    vm.stepChanged({ wizardStepIndex: stepIndex, wizardStep: step });
                }
            };

            vm._getActiveStepIndex = function() {
                return vm.activeStep ? _.findIndex(vm.steps, function(step) {
                    return vm.activeStep === step;
                }) : -1;
            };

            //endregion Other


            //region Initialization

            vm._initDefaultStep = function() {
                vm._setActiveStep(0);
            };

            //endregion Initialization
        };

        return {
            scope: {
                title: "@",
                steps: '=',
                activeStep: '=?',
                stepChanged: '&',
                stepBack: '&',
                stepNext: '&',
            },

            transclude: true,
            controller: ['$scope', Controller],
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: templateUrl
        };
    }
})();
