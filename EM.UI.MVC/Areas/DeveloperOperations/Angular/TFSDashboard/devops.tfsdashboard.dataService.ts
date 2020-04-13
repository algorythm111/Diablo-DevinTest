(function() {
    "use strict";
    angular.module("tfsdashboard").service("tfsDataService", svcFn);

    svcFn.$inject = ["tfsResource"];

    function svcFn(tfsResource) {
        var me = this;
        me.ready = false;

        me.getTfsTeams = function() {
            var resource = tfsResource.createResource("http://tfs15.certent.com:8080/tfs/EM/_apis/projects/aeaf84bc-d6ac-4555-ad37-02f8223e7368/teams");
            var acessTokenPromise = resource.query().$promise;
            return acessTokenPromise;
        };

        me.getWorkItemsBasedOnProjectIterationAndState = function (teamname, iterationPath, state) {
            var resource = tfsResource.createResourceWithParams("http://tfs15.certent.com:8080/tfs/EM/_apis/wit/wiql?api-version=1.0");
            var sql = "Select [System.Id], [System.Title], [System.State] From WorkItems ";
            var where = " Where [System.WorkItemType] in ('Bug', 'User Story') and [System.AreaPath] = 'EM\\" + teamname + "' and [System.IterationPath] = 'EM\\" + teamname + "\\" + iterationPath + "' and [State] = '" + state + "'";
            var acessTokenPromise = resource.set({ query: sql + where }).$promise;
            return acessTokenPromise;
        };

        me.getChangeSets = function() {
            var resource = tfsResource.createResource("http://tfs15.certent.com:8080/tfs/EM/_apis/tfvc/changesets?api-version=1.0");
            return resource.query().$promise;
        }

        me.query = function(url) {
            var resource = tfsResource.createResource(url);
            return resource.query().$promise;
        }

        me.getWorkItemsDetailById = function(id) {
            var resource = tfsResource.createResource("http://tfs15.certent.com:8080/tfs/EM/_apis/wit/workitems?ids="+id);
            var acessTokenPromise = resource.query().$promise;
            return acessTokenPromise;
        }

        me.getTop10Builds = function() {
            var resource = tfsResource.createResource("http://tfs15.certent.com:8080/tfs/EM/aeaf84bc-d6ac-4555-ad37-02f8223e7368/_apis/build/Builds/?$top=10");
            var acessTokenPromise = resource.query().$promise;
            return acessTokenPromise;
        }

        me.getLatestRelease = function() {
            var resource = tfsResource.createResource("http://tfs15.certent.com:8080/tfs/EM/aeaf84bc-d6ac-4555-ad37-02f8223e7368/_apis/release/releases/?$top=1");
            var acessTokenPromise = resource.query().$promise;
            return acessTokenPromise;
        }

        me.getTop10Releases = function() {
            var resource = tfsResource.createResource("http://tfs15.certent.com:8080/tfs/EM/aeaf84bc-d6ac-4555-ad37-02f8223e7368/_apis/release/releases/?$top=10");
            var acessTokenPromise = resource.query().$promise;
            return acessTokenPromise;
        }

        me.getDataByUrl = function(url) {
            var resource = tfsResource.createResource(url);
            var acessTokenPromise = resource.query().$promise;
            return acessTokenPromise;
        }


    }
})();

(function() {

    interface ITfsResourceService {
        defaultResourceActions: () => ng.resource.IActionHash;
        defaultAction: () => ng.resource.IActionDescriptor;
        defaultHeaderAuth: () => { Authorization: string };
        defaultHeaderAuthStr: () => string;
        propToArray: (data: object) => any[];
        transformRequest: (data: object) => FormData;
        createResource: (endpointUrl: string) => ng.resource.IResourceClass<any>;
        createResourceWithParams: (endpointUrl: string, params: any, isArray: boolean, stripTrailingSlash: boolean, transformResponse: boolean) => ng.resource.IResourceClass<any>;
        defaultTransformResponse: () => ng.IHttpResponseTransformer;
        basicFilePostResource: (endpointUrl: string, params: any) => ng.resource.IResourceClass<any>;
        createPostWithFile: (endpointUrl: string, params: any, isArray: boolean, stripTrailingSlash: boolean) => ng.resource.IResourceClass<any>;
    }

    "use strict";
    angular.module("tfsdashboard").service("tfsResource", svcFn);

    svcFn.$inject = ["gatewaySvc", "$resource"];

    function svcFn(gatewaySvc, $resource: ng.resource.IResourceService) {
        var svc = {} as ITfsResourceService;

        function getToken() {
            var resource = gatewaySvc.createResource("/EM/api/PerformanceMonitor/tfstoken");
            var acessTokenPromise = resource.query().$promise;
            //acessTokenPromise.then(function (result) {
            //    console.log(result);
            //});
            return acessTokenPromise;
        }

        function pad(number) {
            if (number < 10) {
                return '0' + number;
            }
            return number;
        }

        svc.defaultResourceActions = function () {
            var defaults = {
                query: svc.defaultAction()
            };
            return defaults;
        };

        svc.defaultAction = function () {
            return {
                method: "GET",
                isArray: false,
                headers: svc.defaultHeaderAuth()
            };
        };

        svc.defaultHeaderAuth = function () {
            return { "Authorization": svc.defaultHeaderAuthStr() };
        };

        svc.defaultHeaderAuthStr = function () {
            //var token = getToken().then(function(result) {
            //    return "Basic " + result.data;
            //});

            return "Basic " + "Z3NpbmdoOm9qNWZldmtqNGJwajdnNm5id3pmbHFhcnFrc2JzbTRjc3M3MjVraDJlNzZqNG41ZWJwNHE=";
        };

        svc.propToArray = function (data) {
            var retArr = [];
            for (var prop in data) {
                if (data.hasOwnProperty(prop)) {
                    retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            return retArr;
        };

        svc.transformRequest = function (data) {
            var formData = new FormData();
            formData.append("model", angular.toJson(data));
            angular.forEach(data, function (value, key) {
                if (!angular.isUndefined(value) &&
	                value != null &&
	                !angular.isUndefined(value.theFile) &&
	                angular.isElement(value.theFile) &&
	                value.theFile !== null)
                    formData.append(key, value.theFile.files[0]);
            });

            return formData;
        };

        /**
         * 
         * @param {} endpointUrl 
         * @returns {} 
         */
        svc.createResource = function (endpointUrl) {
            var actions = svc.defaultResourceActions();
            actions.set = svc.defaultAction();
            actions.set.method = "POST";

            var genericResource = $resource(
	            endpointUrl, {}, actions
	        );
            return genericResource;
        };

        svc.createResourceWithParams = function (endpointUrl, params, isArray, stripTrailingSlash, transformResponse) {
            var actions = svc.defaultResourceActions();

            if (isArray) {
                actions.query.isArray = isArray;
            }

            actions.set = svc.defaultAction();
            actions.set.method = "POST";
            if (isArray) {
                actions.set.isArray = isArray;
            }
            actions.update = svc.defaultAction();
            actions.update.method = "PUT";
            if (isArray) {
                actions.update.isArray = isArray;
            }

            actions.delete = svc.defaultAction();
            actions.delete.method = "DELETE";
            if (isArray) {
                actions.delete.isArray = isArray;
            }

            if (transformResponse) {

                actions.query.responseType = "arraybuffer";
                actions.query.transformResponse = svc.defaultTransformResponse();

                actions.set.responseType = "arraybuffer";
                actions.set.transformResponse = svc.defaultTransformResponse();
            }


            var stripper = true;
            if (angular.isDefined(stripTrailingSlash)) {
                stripper = stripTrailingSlash;
            }

            var genericResource = $resource(
                endpointUrl, params, actions, { stripTrailingSlashes: stripper }
	        );
            return genericResource;
        };

        svc.defaultTransformResponse = function () {
            return function(data, headers) {
                var response = {} as { data: any, headers: { [name: string]: string } };
                response.data = data;
                response.headers = headers();
                return response;
            };
        };

        svc.basicFilePostResource = function (endpointUrl, params) {
            var actions = svc.defaultResourceActions();
            actions.set = svc.defaultAction();
            actions.set.method = "POST";
            actions.set.headers = angular.extend(actions.set
	            .headers ||
	            {},
	            { "Content-Type": "application/octet-stream" });
            actions.set.transformRequest = [];
            var genericResource = $resource(
	            endpointUrl,
	            params,
	            actions
	        );
            return genericResource;

        };

        svc.createPostWithFile = function (endpointUrl, params, isArray, stripTrailingSlash) {
            var actions = svc.defaultResourceActions();
            // no need to include get, puts, delete 
            actions.set = svc.defaultAction();
            actions.set.method = "POST";
            if (isArray) {
                actions.set.isArray = isArray;
            }
            // TRANSFORMER AND DATA
            actions.set.transformRequest = svc.transformRequest;
            // required content-type as undefined so the browser will set the correct content type (multipart-formdata)?
            actions.set.headers = angular.extend(actions.set.headers || {}, { "Content-Type": undefined });

            var stripper = true;
            if (angular.isDefined(stripTrailingSlash)) {
                stripper = stripTrailingSlash;
            }

            var genericResource = $resource(
                endpointUrl, params, actions, { stripTrailingSlashes: stripper }
	        );
            return genericResource;
        };

        return svc;
    };

})();