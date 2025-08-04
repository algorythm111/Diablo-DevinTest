(() => {
    class hInterceptorFn implements ng.IHttpInterceptor {

        constructor(
            private readonly $log: ng.ILogService,
            private readonly $q: ng.IQService,
            private readonly $window: ng.IWindowService,
            private readonly endpoints,
        ) {
        }

        /**
         * Interceptors get called with a http config object. The function is free to modify the config object 
         * or create a new one. The function needs to return the config object directly, or a promise containing 
         * the config or a new config object.
         * @param config
         * @returns
         */
        request = (config: ng.IRequestConfig): ng.IRequestConfig | IPromise<ng.IRequestConfig> => {
            const url = config.url;
            if (this.isApiCall(url)) {
                this.$log.debug("REQUEST made to " + url + ": " + angular.toJson(config));
                config.headers = config.headers || {};

                // TODO must not query DOM from interceptor. Create a directive instead?
                config.headers['csrf-token'] = $('meta[name="csrf-token"]').attr('content');
            }
            return config;
        };

        /**
         * Interceptor gets called when a previous interceptor threw an error or resolved with a rejection.
         * @param rejection
         * @returns
         */
        requestError = (rejection: any): ng.IRequestConfig | IPromise<ng.IRequestConfig> => {
            const url = rejection.config?.url as string;
            if (this.isApiCall(url)) {
                this.$log.error("REQUEST ERROR to " + url + ": " + angular.toJson(rejection));
            }

            return this.$q.reject(rejection);
        };

        /**
         * Interceptors get called with http response object. The function is free to modify the response object
         * or create a new one. The function needs to return the response object directly, or as a promise containing
         * the response or a new response object.
         * @param response
         * @returns
         */
        response = <T>(response: ng.IHttpResponse<T>): IPromise<ng.IHttpResponse<T>> | ng.IHttpResponse<T> => {
            const url = response.config?.url;
            if (this.isApiCall(url)) {
                this.$log.debug("RESPONSE received from " + url + ": " + angular.toJson(response));
            }

            return response;
        };

        /**
         * Interceptor gets called when a previous interceptor threw an error or resolved with a rejection.
         * @param rejection
         * @returns
         */
        responseError = <T>(rejection: any): IPromise<ng.IHttpResponse<T>> | ng.IHttpResponse<T> => {
            const url = rejection.config?.url as string;
            if (this.isApiCall(url)) {
                this.$log.error("RESPONSE ERROR from " + url + ": " + angular.toJson(rejection));

                // TODO: the below code cause problems, need to revise
                // TODO: Filter 403s to only handle Token failures here
                if (rejection.status === 403 && !this.isAzureResponse(rejection) && !this.urlContainsString(url, this.endpoints.token)) {
                    if (angular.toJson(rejection.statusText).indexOf('Session') > -1) {
                        this.$window.location.href = '/EM/account/login';
                    } else {
                        this.$window.location.href = '/EM/error/unexpectederror';
                    }
                }
            }

            return this.$q.reject(rejection);
        };

        private urlContainsString = (url: string, str: string) => {
            if (!url || !str) {
                return false;
            }
            url = url.toString().toUpperCase();
            str = str.toString().toUpperCase();
            return (url.indexOf(str)) >= 0;
        };

        private isApiCall = (url: string) => {
            return this.urlContainsString(url, "/EM/API");
        };

        private isAzureResponse = (response: ng.IHttpResponse<any>) => {
            const serverHeader = angular.isFunction(response?.headers) && response.headers('Server');
            return typeof serverHeader === 'string' && serverHeader.includes('Azure');
        }
    }

    // register the interceptor as a service
    angular.module('gateway')
        .factory('hInterceptorFn', [
            "$log", "$q", "$window", "endpoints",
            ($log, $q, $window, endpoints) => new hInterceptorFn($log, $q, $window, endpoints)])
        .config(["$httpProvider", ($httpProvider: ng.IHttpProvider) => {
            $httpProvider.interceptors.push('hInterceptorFn');
        }]);
})();
