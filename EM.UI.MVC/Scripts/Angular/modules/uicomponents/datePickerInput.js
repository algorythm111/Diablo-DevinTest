(function () {

    'use strict';

    angular.module("uic").directive('datePickerInput', directiveFunction);

    directiveFunction.$inject = ["$localStorage"];

    function directiveFunction($localStorage) {

        var Controller = function () {

            var vm = this;

            vm.userDateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toLowerCase().replace("mm", "MM") : 'MM/dd/yyyy';

            vm.isOpened = false;
            vm.dateOptions = {
                showWeeks: false
            };

            vm.toggleOpen = function() {
                if (!vm.isDisabled && !vm.isReadonly) {
                    vm.isOpened = !vm.isOpened;
                }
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
                noButton: '=?', // optional, default to false, to hide the dropdown button, suggested using this for disabled/readonly field.
                customClass: '=?', // optional, default to "", use custom class by passing class name
                restrictYearFormat: '=?',
                inputTabindex: '@?'
            },
            controller: Controller,
            controllerAs: 'vm',
            bindToController: true,
            template: '<div class="date-picker"> ' +
            '<input type="text" class="form-control sdfsdfs input-sm {{vm.customClass}}" id="{{::vm.inputId}}" name="{{::vm.inputName}}" element-modifier="inputValModifier" ng-disabled="vm.isDisabled" ' +
                'uib-datepicker-popup="{{::vm.userDateFormat}}" ' +
                'ng-model="vm.dateModel" ' +
                'is-open="vm.isOpened" ' +
                'show-button-bar="false" ' +
                'datepicker-options="vm.dateOptions" ' +
                'ng-change="vm.dateChange()" ' +
                'ng-required="vm.isRequired" ' +
                'ng-readonly="vm.isReadonly" ' +
                'ng-min="vm.validationMin" ' +
                'ng-max="vm.validationMax" ' +
                'ng-blur="vm.focusOut()" ' +
                'restrict-year-format ="vm.restrictYearFormat" ' +
                'tabindex="{{vm.inputTabindex}}"/> ' +
            '<span ng-if="!vm.noButton" class="date-picker-btn" ng-class="{\'date-picker-btn-readonly\' : vm.isReadonly, \'date-picker-btn-disabled\' : vm.isDisabled}"> ' +
            '<span ng-disabled="vm.isDisabled" ng-click="vm.toggleOpen()" class="glyphicon glyphicon-menu-down" ng-readonly="vm.isReadonly"></span>' +
            '</span>' +
            '</div>'
        }
    }
})();