(function () {
    'use strict';

    angular.module('util').factory('convertDateStringSvc', serviceFn);

    serviceFn.$inject = [];

    function serviceFn() {

        return {
            convertToDates: function (data) {
                var modelObj = angular.copy(data);
                if(angular.isDefined(data) && angular.isObject(modelObj) && !angular.isArray(modelObj))
                for (var key in modelObj) {
                    if (modelObj.hasOwnProperty(key)) {
                        var currentProperty = modelObj[key];
                        if (angular.isString(currentProperty)) {
                            var timeAry = currentProperty.split(" ");
                            var datePortion = timeAry[0];
                            if (moment(datePortion, "M/D/YYYY", true).isValid()) {
                                modelObj[key] = new Date(currentProperty);
                            }
                        }
                    }
                }
                return modelObj;
            },

            convertOneDate: function(date) {
                if (angular.isDefined(date)) {
                    return angular.copy(new Date(date));
                }
            }
        }

    };

})();