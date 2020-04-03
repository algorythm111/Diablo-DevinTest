"use strict";
angular.module('developeroperations').run(["$rootScope", "$http", function ($rootScope, $http) {
        $http.defaults.transformRequest.push(function (data) {
            $rootScope.progress = true;
            return data;
        });
        $http.defaults.transformResponse.push(function (data) {
            $rootScope.progress = false;
            return data;
        });
    }]);
//# sourceMappingURL=developerOperationsDisabledButton.js.map