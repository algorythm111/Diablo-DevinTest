(function() {
    angular.module("uic").directive("formAlert", directiveFn);

    directiveFn.$inject = ["uiAlertsService", "$confirm", "$state"];

    function directiveFn(uiAlertsService, $confirm, $state) {
        
        return {
            restrict: 'E',
            controller: ["uiAlertsService", "$scope", function(uiAlertsService, $scope) {

                var vm = this;
                vm.alerts = uiAlertsService.alerts;

                $scope.$watch(function () {
                    
                        return uiAlertsService.alerts;
                    },
                    function (newValue) {
                        vm.alerts = newValue;
                    });
                vm.getIconClass = function(type) {
                    if (type === "warning" || type === "danger") {
                        return "exclamation-triangle";
                    }
                    if (type === "success") {
                        return "check";
                    }
                    if (type === "info") {
                        return "spinner fa-spin";
                    }
                };

                vm.removeThisAlert = function (alertIndex) {
                   
                    uiAlertsService.closeAlert(alertIndex);
                }
            }],
            controllerAs: 'formAlertCtrl',
            scope : {
                
            },
            
            link: function ($scope, elem, attrs) {
                var stopStateChangeOnUnsavedChanges = $scope.$on('$stateChangeStart', function (event, next, current) {

                    var forms = $('div[ng-form]');
                    if (forms && forms.length > 0) {
                        [].forEach.call(forms, function (form) {
                            var formName;
                            [].forEach.call(form.attributes, function (attribute) {
                                if (attribute.name === "ng-form") {
                                    formName = attribute.nodeValue;
                                }
                            });
                            var scopeOfForm = angular.element(form).scope();
                            if (scopeOfForm[formName] && scopeOfForm[formName].$dirty && scopeOfForm['stopNavigationOnUnsavedChanges']) {

                                window.onbeforeunload = function () {
                                    return "";
                                }

                                event.preventDefault();
                                $confirm({ text: 'There are unsaved changes, continue?' },
                                    { size: 'sm' })
                                    .then(function () {
                                        stopStateChangeOnUnsavedChanges();
                                        $state.go(next);
                                    }, function () {
                                        event.preventDefault();
                                    });
                            }
                        });
                    }
                });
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