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
                    var values = [];
                    angular.forEach(element[0].files, function (item) {
                        var value = {
                            // File Name 
                            name: item.name,
                            //File Size 
                            size: item.size,
                            //File URL to view 
                            url: URL.createObjectURL(item),
                            // File Input Value 
                            _file: item
                        };
                        values.push(value);
                    });
                    
                    scope.$apply(function () {
                        if (isMultiple) {
                            modelSetter(scope, element[0].files);
                        } else {
                            modelSetter(scope, values[0]);
                        }
                    });
                    scope.$emit(scope.emitMessage, element[0].files);
                });
            }
        };
    }])

})();