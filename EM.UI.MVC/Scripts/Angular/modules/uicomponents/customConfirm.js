(function () {
    angular.module('uic').controller('ConfirmModalController', ['$scope', '$uibModalInstance', 'data', function ($scope, $uibModalInstance, data) {
        $scope.data = angular.copy(data);

        $scope.ok = function (closeMessage) {
            $uibModalInstance.close(closeMessage);
        };

        $scope.cancel = function (dismissMessage) {
            if (angular.isUndefined(dismissMessage)) {
                dismissMessage = 'cancel';
            }
            $uibModalInstance.dismiss(dismissMessage);
        };
    }]).value('$confirmModalDefaults', {
        template: '<div class="modal-header"><h3 class="modal-title">{{data.title}}</h3></div>' +
            '<div class="modal-body"><span ng-bind-html="data.text | trustHtml"></span></div>' +
            '<div class="modal-footer">' +
            '<button class="btn btn-primary" ng-click="ok()">{{data.ok}}</button>' +
            '<button class="btn btn-default" ng-click="cancel()">{{data.cancel}}</button>' +
            '</div>',
        controller: 'ConfirmModalController',
        defaultLabels: {
            title: 'Confirm',
            ok: 'OK',
            cancel: 'Cancel'
        }
    }).factory('$customConfirm', ['$uibModal', '$confirmModalDefaults', function ($uibModal, $confirmModalDefaults) {
        return function (data, settings) {
            const defaults = angular.copy($confirmModalDefaults);
            settings = angular.extend(defaults, (settings || {}));

            data = angular.extend({}, settings.defaultLabels, data || {});

            if ('templateUrl' in settings && 'template' in settings) {
                delete settings.template;
            }

            settings.resolve = {
                data: function () {
                    return data;
                }
            };

            return $uibModal.open(settings).result;
        };
    }]).directive('confirm', ['$customConfirm', '$timeout', function ($customConfirm, $timeout) {
        return {
            priority: 1,
            restrict: 'A',
            scope: {
                confrimIf: '=',
                ngClick: '&',
                confirm: '@',
                confirmSettings: '=',
                confirmTitle: '@',
                confirmOk: '@',
                confirmCancel: '@'
            },
            link: function (scope, element) {
                function onSuccess() {
                    const rawEl = element[0];
                    if (["checkbox", "radio"].indexOf(rawEl.type) !== -1) {
                        const model = element.data('$ngModelController');
                        if (model) {
                            model.$setViewValue(!rawEl.checked);
                            model.$render();
                        } else {
                            rawEl.checked = !rawEl.checked;
                        }
                    }
                    scope.ngClick();
                }

                element.unbind('click').bind('click', function ($event) {
                    $event.preventDefault();

                    $timeout(function () {

                        if (angular.isUndefined(scope.confirmIf) || scope.confirmIf) {
                            var data = { text: scope.confirm };
                            if (scope.confirmTitle) {
                                data.title = scope.confirmTitle;
                            }
                            if (scope.confirmOk) {
                                data.ok = scope.confirmOk;
                            }
                            if (scope.confirmCancel) {
                                data.cancel = scope.confirmCancel;
                            }
                            $customConfirm(data, scope.confirmSettings || {}).then(onSuccess);
                        } else {
                            scope.$apply(onSuccess);
                        }

                    });

                });
            }
        };
    }]);
})();