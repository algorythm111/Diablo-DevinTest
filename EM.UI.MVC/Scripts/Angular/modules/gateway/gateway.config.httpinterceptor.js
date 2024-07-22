(function () {
    'use strict';

    angular
      .module('gateway')
      .config(configFn);

    //Injection notation needed for proper minification
    configFn.$inject = ["$httpProvider"];
    function configFn($httpProvider) {
        $httpProvider.interceptors.push(hInterceptorFn);        
    }

    hInterceptorFn.$inject = ["$q", "$log", "tokenSvc", "$injector", "endpoints", "$window", "$sessionStorage","$filter"];
    function hInterceptorFn($q, $log, tokenSvc, $injector,endpoints, $window, $sessionStorage, $filter) {

        function retryRequest(httpConfig) {
            var $timeout = $injector.get('$timeout');
            return $timeout(function () {
                // Injecting $http manually to avoid a circular dependency at startup
                var $http = $injector.get('$http');
                return $http(httpConfig);
            }, 500);
        }

        var urlContainsString = function(url, str) {
            if (!url || !str) {
                return false;
            }
            url = url.toString().toUpperCase();
            str = str.toString().toUpperCase();
            return (url.indexOf(str)) >= 0;
        };
        var isApiCall = function(url) {
            return urlContainsString(url, "/EM/API");
        };

        return {
            // optional method
            'request': function (config) {
                // do something on success
                var url = config.url;
                if(isApiCall(url)) {
                    $log.debug("REQUEST made to " + url + ":" + angular.toJson(config));
                    config.headers = config.headers || {};
                    config.headers['csrf-token'] = $('meta[name="csrf-token"]').attr('content');
                }
                return config;
            },

            // optional method
            'requestError': function (rejection) {
                // do something on error
                var url = rejection.config.url;
                if (isApiCall(url)){
                    $log.error("REQUEST ERROR to " + url + ": " + angular.toJson(rejection));
                }
                return $q.reject(rejection);
            },


            // optional method
            'response': function (response) {
                var url = response.config.url;
                if (isApiCall(url)) {
                    $log.debug("RESPONSE received from " + url + ":" + angular.toJson(response));
                }
                // do something on success
                return response;
            },

            // optional method
            'responseError': function (rejection) {
                // do something on error
                var url = rejection.config.url;
                var rejectionStr = angular.toJson(rejection)
                if (!$sessionStorage.apiErrors) {
                    $sessionStorage.apiErrors = [];
                }
                var nowStr = $filter('date')(new Date(), 'short');
                $sessionStorage.apiErrors.push({time:nowStr,errResp:rejection});

                if (isApiCall(url)) {
                    $log.error("RESPONSE ERROR from " + url + ":" + rejectionStr);
                    
                    // TODO: Filter 403s to only handle Token failures here
                    if (rejection.status === 403 && !urlContainsString(url, endpoints.token)) {
                        if (angular.toJson(rejection.statusText).indexOf('Session') > -1) {
                            $window.location.href = '/EM/account/login';
                        } else {
                            $window.location.href = '/EM/error/unexpectederror';
                        }

                        // /em/Error/UnexpectedError 
                        /**
                         *  TODO: Make the cookie refresh work from the angular side
                         */
                        /*
                        var tokenPrms = tokenSvc.refreshTokenPrms();
                       tokenPrms.then(function () {
                           var gatewaySvc = $injector.get('gatewaySvc');

                            // Setup request config object for a retry
                            rejection.config.headers.Authorization = gatewaySvc.defaultHeaderAuthStr();
                            // Retry request the config object
                            retryRequest(rejection.config);
                        });
                        */
                    }


                }
                return $q.reject(rejection);
            }
        };
    }
})();


/*
 * Example 403: 
 */
//RESPONSE ERROR from /EM/api/account:{"data":"","status":403,"config":{"method":"GET","transformRequest":[null],"transformResponse":[null],"headers":{"Authorization":"Bearer undefined","Accept":"application/json, text/plain, */*"},"url":"/EM/api/account"},"statusText":"Forbidden"}
// RESPONSE ERROR:{"data":"","status":403,"config":{"method":"POST","transformRequest":[null],"transformResponse":[null],"headers":{"Authorization":"Bearer IBkl9vdGGK5Y3jalNO0hOaiJLXLK7Asy_5owFUa3JehY0UJ8xg-fFHUiav_tpvHDwLKuSUL67eL2GDvd6s9SBerXOl3_fCcouSTDSyaUds3TvGXUEuwmLGaKv6e6hV-kBcwJXe5u3DgD8XXIdx0z_0iQ2i39N7lOS2Ln9pm76TIC82cZFnzaGSGCdoJwCpFrrt_cQweqv90y-Aej4uz0zgtOCpdeyGKnnzzUYH_Oh06JIUQpwSak6aXtWbBdyi3YcfIgHdsyAvY59Kw2AedoESJYXxO1sza8cW6XuA6LjB669GfHuIGs0zFCTpJTNW3J9jZW-VHuzyvo4duDNB2hnfy5wBS0KN3kzJ6bysa617ZGyFHSdmFfit2aYzzBEcjPGOrNvSnWM2HUDvjK_1C-DXJL7rt9f63Hy9yk8WgInbsKhlpFw6TIhMm59EGHuNWn3XFIkzw3IIPc4XayIhCmH8GYBCBSjXSnitEljgMgFerf5hCcVOeQBbK3GZSarryeDpqYjheeq3nzTmg6Y_33qA","Accept":"application/json, text/plain, */*","Content-Type":"application/json;charset=utf-8"},"data":230,"url":"/EM/api/account/role"},"statusText":"Forbidden"}