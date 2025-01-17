(function () {
    angular.module("uic").directive("modalAlert", directiveFn);

    directiveFn.$inject = ["modalAlertService", "$confirm", "$state"];

    function directiveFn(modalAlertService, $confirm, $state) {

        return {
            restrict: 'E',
            controller: ["modalAlertService", "$scope", function (modalAlertService, $scope) {

                var vm = this;
                vm.alerts = modalAlertService.alerts;

                $scope.$watch(function () {

                    return modalAlertService.alerts;
                },
                    function (newValue) {
                        vm.alerts = newValue;
                    });
                vm.getIconClass = function (type) {
                    if (type === "warning" || type === "danger") {
                        return "exclamation-triangle";
                    }
                    if (type === "success") {
                        return "check";
                    }
                    if (type === "info") {
                        return "spinner fa-spin";
                    }
                }

                vm.removeThisAlert = function (alertIndex) {

                    modalAlertService.closeAlert(alertIndex);
                }
            }],
            controllerAs: 'formAlertCtrl',
            scope: {

            },

            template: '<div ng-repeat="alert in formAlertCtrl.alerts track by $index" role="alert" class="ng-cloak">' +
                '<div class="alert alert-{{alert.type}}">' +
                '<a href="" class="close" aria-label="close" ng-click="formAlertCtrl.removeThisAlert($index)">&times;</a>' +
                '<i class="fa fa-{{formAlertCtrl.getIconClass(alert.type)}}" aria-hidden="true"></i> {{alert.message}}' +
                '</div>' +
                '</div>'
        }
    }
})();