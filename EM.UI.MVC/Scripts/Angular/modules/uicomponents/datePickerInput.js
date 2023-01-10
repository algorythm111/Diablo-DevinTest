(function () {

    'use strict';

    angular.module("uic").directive('datePickerInput', directiveFunction);

    directiveFunction.$inject = ["$localStorage"];

    function directiveFunction($localStorage) {

        var Controller = function () {

            this.$onInit = () => {

                var vm = this;

                vm.userDateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toLowerCase().replace("mm", "MM") : 'MM/dd/yyyy';

                vm.isOpened = false;
                vm.dateOptions = {
                    showWeeks: false
                };

                vm.toggleOpen = function () {
                    if (!vm.isDisabled && !vm.isReadonly) {
                        vm.isOpened = !vm.isOpened;
                    }
                };
            };

        }

        return {
            restrict: 'E',
            scope: {
                inputId: '@?', // input id for label 'for' attribute
                inputName: '@?', // input name if form validation is needed. 
                isRequired: '=?', // set the input required or not. This could be a boolean value or an expression for ng-required.
                isDisabled: '=?', // set the input disabled or not.
                isReadonly: '=?',
                dateChange: '&?', // set the ng-change function 
                dateModel: '=', // date ng-model
                focusOut: "&?",
                validationMin: '=?',
                validationMax: '=?',
                minDate: '=?',
                maxDate: '=?',
                noButton: '=?', // optional, default to false, to hide the dropdown button, suggested using this for disabled/readonly field.
                customClass: '=?', // optional, default to "", use custom class by passing class name
                restrictYearFormat: '=?',
                inputTabindex: '@?'
            },
            controller: Controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: '/em/Scripts/Angular/modules/uicomponents/datePickerInput.template.html'
        }
    }
})();