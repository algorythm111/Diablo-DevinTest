(function () {
    'use strict';

    angular.module('uic').directive('dateRange', dirFn);

    dirFn.$inject = [];
    function dirFn() {

        var directiveTemplateUrl = "/em/Scripts/Angular/modules/uicomponents/dateRange.template.html";

        var Controller = function () {
            this.$onInit = () => {

                //init 
                var vm = this;
                vm.fromId = this.fromId;
                vm.fromName = this.fromName;
                vm.fromDate = this.fromDate;
                vm.toId = this.toId;
                vm.toName = this.toName;
                vm.toDate = this.toDate;
                vm.isDisabled = this.isDisabled;
                vm.isRequired = this.isRequired;
                vm.isReadonly = this.isReadonly;
                if (angular.isUndefined(this.leftText)) {
                    vm.leftText = "From:";
                }
                if (angular.isUndefined(this.rightText)) {
                    vm.rightText = "To:";
                }

            };
        };

        return {
            restrict: 'E',
            scope: {
                fromId: '@?', // from date id
                fromName: '@?', // from date name
                fromDate: '=?', // from date model
                toId: '@?', // to date id
                toName: '@?', // to date name
                toDate: '=?', // to date model
                leftText: '@?', // optional. Text on the left of the first date input, default is 'from'
                rightText: '@?', // optional. Text on the right of the first date input, default is 'to'
                isDisabled: '=?', //optional. To disable the date pickers, default is false;
                isRequired: '=?', // optional. To make the date range required, default is false; If enabled, both dates have to be present.
                isReadonly: '=?' // optional. To make the date range readonly, default is false.
            },
            controller: Controller,
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: directiveTemplateUrl
        }

    };
})();