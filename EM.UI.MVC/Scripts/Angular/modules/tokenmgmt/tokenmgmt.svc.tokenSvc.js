(function () {
    angular.module("tokenmgmt")
    .factory("tokenSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["$cookies", "$sessionStorage","$log", "$injector", "$q"];
    function svcFn($cookies, $sessionStorage,$log, $injector, $q) {
        var tokenHandler = {};

        tokenHandler.getToken = function () {
            var token = $cookies.get("Access");
            if (token !== undefined && token !== null) {
                token = token.replace("AccessToken=", "");
                token = (token.split('&'))[0];

                // if the cookie is populated, assume MVC did it right and store it as a backup
                $sessionStorage.accessToken = token;
            } else {
                // if cookie failed, try to grab the last token from storage.
                token = $sessionStorage.accessToken;
            }
            return token;
        };

        tokenHandler.getRefreshToken = function () {
            var token = $cookies.get("Refresh");
            if (token !== undefined && token!==null) {
                token = token.replace("RefreshToken=", "");
                // if the cookie is populated, assume MVC did it right and store it as a backup
                $sessionStorage.refreshToken = token;
            } else {
                // if cookie failed, try to grab the last token from storage.
                token = $sessionStorage.refreshToken;
            }
            return token;
        };


        tokenHandler.setCookieToken = function(accessToken, refreshToken, expires) {
            var tokenStr = "AccessToken:" + accessToken;
            $cookies.put("Access", tokenStr, { path: "/" });

            tokenStr = "Refresh:" + refreshToken;
            $cookies.put("Refresh", tokenStr, { path: "/" });
        };

        tokenHandler.refreshTokenPrms = function() {
            var defer = $q.defer();

            // Injecting gatewaySvc manually to avoid a circular dependency at startup
            var gatewaySvc = $injector.get('gatewaySvc');
            var endpoints = $injector.get('endpoints');

            var tokenRsc = gatewaySvc.createResource(endpoints.token);
            var param = "refresh_token=" + tokenHandler.getRefreshToken() + "&grant_type=refresh_token";
            var prms = tokenRsc.set(param).$promise;
            prms.then(function(result) {
                // Set the new token
                tokenHandler.setCookieToken(result.access_token, result.refresh_token, new Date(result.expires_in));
                defer.resolve(result);
            });
            return defer.promise;
        };



        return tokenHandler;
    }

})();