interface IDeveloperOperationsRootScope extends ng.IRootScopeService {
    progress: boolean;
}

angular.module('developeroperations').run(["$rootScope", "$http", function($rootScope: IDeveloperOperationsRootScope, $http: ng.IHttpService) {
    (<ng.IHttpRequestTransformer[]>$http.defaults.transformRequest).push(function (data) {
        $rootScope.progress = true;
        return data;
    });
    (<ng.IHttpRequestTransformer[]>$http.defaults.transformResponse).push(function (data) {
        $rootScope.progress = false;
        return data;
    });
}]);
