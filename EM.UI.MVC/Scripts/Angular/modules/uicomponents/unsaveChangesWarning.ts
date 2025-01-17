/**
 * @ngdoc directive
 * @name uic.directive:ngUnsavedChangesWarning
 * @restrict A
 *
 * @description
 * This directive warns the user about unsaved changes when they attempt to navigate away from the page.
 * It works by checking the `$dirty` state of the form and displaying a confirmation dialog.
 *
 * @example
 * <form name="myForm" ng-submit="submitForm()" ng-unsaved-changes-warning>
 * </form>
 */
angular.module('uic').directive('ngUnsavedChangesWarning', () => {
    return {
        link: ($scope, elem, attrs) => {
            const form = angular.element(elem).controller('form') as ng.IFormController;

            // Handle browser navigation (e.g., back button, closing tab)
            window.onbeforeunload = (event: BeforeUnloadEvent) => {
                if (form.$dirty) {
                    event.preventDefault();
                }
            }

            // Handle state changes (e.g., using Angular UI Router)
            const $stateChangeStartUnbind = $scope.$on('$stateChangeStart', (event, next, current) => {
                if (form.$dirty) {
                    if (!confirm('Leave site? Changes you made may not be saved.')) {
                        event.preventDefault();
                    }
                }
            });

            // Cleanup event listeners on directive destruction
            $scope.$on('$destroy', function () {
                window.onbeforeunload = null;
                $stateChangeStartUnbind();
            });
        }
    };
});