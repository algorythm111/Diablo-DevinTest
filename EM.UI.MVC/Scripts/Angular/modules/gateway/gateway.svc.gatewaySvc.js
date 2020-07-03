(function () {
	angular.module("gateway")
    .service("gatewaySvc", svcFn);
    
    
    //Injection notation needed for proper minification
	svcFn.$inject = ["tokenSvc","$resource"];
	function svcFn(tokenSvc, $resource) {
		var svc = {};
        

		function pad(number) {
		    if (number < 10) {
		        return '0' + number;
		    }
		    return number;
		}

		Date.prototype.toISOString = function() {
		    return this.getFullYear() +
              '-' + pad(this.getMonth() + 1) +
              '-' + pad(this.getDate()) +
              'T' + pad(this.getHours()) +
              ':' + pad(this.getMinutes()) +
              ':' + pad(this.getSeconds()) +
              '.' + (this.getMilliseconds() / 1000).toFixed(3).slice(2, 5) +
              'Z';
		};

		Date.prototype.toZonelessString = function () {
		    return this.getFullYear() +
              '-' + pad(this.getMonth() + 1) +
              '-' + pad(this.getDate()) +
              'T' + pad(this.getHours()) +
              ':' + pad(this.getMinutes()) +
              ':' + pad(this.getSeconds()) +
              '.' + (this.getMilliseconds() / 1000).toFixed(3).slice(2, 5);
		};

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

	    svc.defaultHeaderAuthStr = function() {
	        return "Bearer " + tokenSvc.getToken();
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

		svc.transformRequestWithFiles = function (data) {
			var formData = new FormData();
			formData.append("model", angular.toJson(data));
			angular.forEach(data, function (value, key) {
				if (key === "documents") {
					angular.forEach(value, function (file, index) {
						formData.append(key + '_' + index, file.fileData)
					});
                }
			});
			return formData;
		};

        /**
         * 
         * @param {} endpointUrl 
         * @returns {} 
         */
	    svc.createResource = function(endpointUrl) {
	        var actions = svc.defaultResourceActions();
	        actions.set = svc.defaultAction();
	        actions.set.method = "POST";

	        var genericResource = $resource(
	            endpointUrl, {}, actions
	        );
	        return genericResource;
	    };

	    svc.createResourceWithParams = function(endpointUrl, params, isArray, stripTrailingSlash, transformResponse) {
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

	    svc.defaultTransformResponse = function() {
	        return function (data, headers) {
	            var response = {};
	            response.data = data;
	            response.headers = headers();
	            return response;
	        };
	    };

	    svc.basicFilePostResource = function(endpointUrl, params) {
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

		svc.createPostWithMultipleFiles = function (endpointUrl, params, isArray, stripTrailingSlash) {
			var actions = svc.defaultResourceActions();
			// no need to include get, puts, delete 
			actions.set = svc.defaultAction();
			actions.set.method = "POST";
			if (isArray) {
				actions.set.isArray = isArray;
			}
			// TRANSFORMER AND DATA
			actions.set.transformRequest = svc.transformRequestWithFiles;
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

		svc.createPutWithMultipleFiles = function (endpointUrl, params, isArray, stripTrailingSlash) {
			var actions = svc.defaultResourceActions();
			// no need to include get, puts, delete 
			actions.set = svc.defaultAction();
			actions.set.method = "PUT";
			if (isArray) {
				actions.set.isArray = isArray;
			}
			// TRANSFORMER AND DATA
			actions.set.transformRequest = svc.transformRequestWithFiles;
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
	}

})();