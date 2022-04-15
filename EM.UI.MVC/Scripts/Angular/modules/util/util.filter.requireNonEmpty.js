(function() {
    angular.module('util').directive('requireNonEmpty',
        function() {
            return {
                require: 'ngModel',
                scope: {
                    requireNonEmpty: '@'
                },
                link: function(scope, elem, attr, ctrl) {
                    ctrl.$validators.requireNonEmpty = function(modelValue, viewValue) {
                        return attr.requireNonEmpty === 'false' ||
                            !angular.isUndefined(modelValue) &&
                            modelValue !== '' &&
                            modelValue !== null &&
                            modelValue === modelValue && // Not NaN
                            !(angular.isArray(modelValue) && modelValue.length === 0);
                    };

                    attr.$observe('requireNonEmpty', function() { ctrl.$validate(); });
                }
            };
        });
})();