(function () {
    'use strict';

    angular.module("uic").directive('ngFileModel', ['$parse', function ($parse) {
        return {
            restrict: 'A',
            scope: {
                emitMessage: "@emitMessage"
            },
            link: function (scope, element, attrs) {
                var model = $parse(attrs.ngFileModel);
                var isMultiple = attrs.multiple;
                var modelSetter = model.assign;
                element.bind('change', function () {                    
                    scope.$apply(function () {
                        if (isMultiple) {
                            modelSetter(scope, element[0].files);
                        } else {
                            modelSetter(scope, element[0].files);
                        }
                    });
                    scope.$emit(scope.emitMessage, element[0].files);
                    element.val(null);  // clear input
                });
            }
        };
    }])

})();