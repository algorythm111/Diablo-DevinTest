"use strict";
Date.prototype.toISOString = function () {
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
var pad = function (number) {
    if (number < 10) {
        return '0' + number;
    }
    return number;
};
var GatewayService = /** @class */ (function () {
    function GatewayService(tokenSvc, $resource, $http) {
        this.tokenSvc = tokenSvc;
        this.$resource = $resource;
        this.$http = $http;
    }
    //#region Methods: Public
    //TODO: Refactor this to move  to utils service
    GatewayService.prototype.propToArray = function (data) {
        var retArr = [];
        for (var prop in data) {
            if (data.hasOwnProperty(prop)) {
                retArr.push({ 'id': prop, 'value': data[prop] });
            }
        }
        return retArr;
    };
    GatewayService.prototype.createResource = function (endpointUrl) {
        var actions = this.defaultResourceActions();
        actions.set = this.defaultAction();
        actions.set.method = 'POST';
        var genericResource = this.$resource(endpointUrl, {}, actions);
        return genericResource;
    };
    GatewayService.prototype.createResourceWithParams = function (endpointUrl, params, isArray, stripTrailingSlash, transformResponse) {
        var actions = this.defaultResourceActions();
        if (isArray) {
            actions.query.isArray = isArray;
        }
        actions.set = this.defaultAction();
        actions.set.method = 'POST';
        if (isArray) {
            actions.set.isArray = isArray;
        }
        actions.update = this.defaultAction();
        actions.update.method = 'PUT';
        if (isArray) {
            actions.update.isArray = isArray;
        }
        actions.delete = this.defaultAction();
        actions.delete.method = 'DELETE';
        if (isArray) {
            actions.delete.isArray = isArray;
        }
        if (transformResponse) {
            actions.query.responseType = 'arraybuffer';
            actions.query.transformResponse = this.defaultTransformResponse();
            actions.set.responseType = 'arraybuffer';
            actions.set.transformResponse = this.defaultTransformResponse();
        }
        var stripper = true;
        if (angular.isDefined(stripTrailingSlash)) {
            stripper = stripTrailingSlash;
        }
        var genericResource = this.$resource(endpointUrl, params, actions, { stripTrailingSlashes: stripper });
        return genericResource;
    };
    GatewayService.prototype.basicFilePostResource = function (endpointUrl, params) {
        var actions = this.defaultResourceActions();
        actions.set = this.defaultAction();
        actions.set.method = 'POST';
        actions.set.headers = angular.extend(actions.set
            .headers ||
            {}, { 'Content-Type': 'application/octet-stream' });
        actions.set.transformRequest = [];
        var genericResource = this.$resource(endpointUrl, params, actions);
        return genericResource;
    };
    GatewayService.prototype.createPostWithFile = function (endpointUrl, params, isArray, stripTrailingSlash) {
        var actions = this.defaultResourceActions();
        // no need to include get, puts, delete 
        actions.set = this.defaultAction();
        actions.set.method = 'POST';
        if (isArray) {
            actions.set.isArray = isArray;
        }
        // TRANSFORMER AND DATA
        actions.set.transformRequest = this.transformRequest;
        // required content-type as undefined so the browser will set the correct content type (multipart-formdata)?
        actions.set.headers = angular.extend(actions.set.headers || {}, { 'Content-Type': undefined });
        var stripper = true;
        if (angular.isDefined(stripTrailingSlash)) {
            stripper = stripTrailingSlash;
        }
        var genericResource = this.$resource(endpointUrl, params, actions, { stripTrailingSlashes: stripper });
        return genericResource;
    };
    GatewayService.prototype.createPostWithMultipleFiles = function (endpointUrl, params, isArray, stripTrailingSlash) {
        var actions = this.defaultResourceActions();
        // no need to include get, puts, delete 
        actions.set = this.defaultAction();
        actions.set.method = 'POST';
        if (isArray) {
            actions.set.isArray = isArray;
        }
        // TRANSFORMER AND DATA
        actions.set.transformRequest = this.transformRequestWithFiles;
        // required content-type as undefined so the browser will set the correct content type (multipart-formdata)?
        actions.set.headers = angular.extend(actions.set.headers || {}, { 'Content-Type': undefined });
        var stripper = true;
        if (angular.isDefined(stripTrailingSlash)) {
            stripper = stripTrailingSlash;
        }
        var genericResource = this.$resource(endpointUrl, params, actions, { stripTrailingSlashes: stripper });
        return genericResource;
    };
    GatewayService.prototype.createPutWithMultipleFiles = function (endpointUrl, params, isArray, stripTrailingSlash) {
        var actions = this.defaultResourceActions();
        // no need to include get, puts, delete 
        actions.set = this.defaultAction();
        actions.set.method = 'PUT';
        if (isArray) {
            actions.set.isArray = isArray;
        }
        // TRANSFORMER AND DATA
        actions.set.transformRequest = this.transformRequestWithFiles;
        // required content-type as undefined so the browser will set the correct content type (multipart-formdata)?
        actions.set.headers = angular.extend(actions.set.headers || {}, { 'Content-Type': undefined });
        var stripper = true;
        if (angular.isDefined(stripTrailingSlash)) {
            stripper = stripTrailingSlash;
        }
        var genericResource = this.$resource(endpointUrl, params, actions, { stripTrailingSlashes: stripper });
        return genericResource;
    };
    GatewayService.prototype.createDeleteWithBody = function (endpointUrl, params) {
        var headers = this.defaultHeaderAuth();
        headers['Content-Type'] = 'application/json';
        var data = params;
        return this.$http.delete(endpointUrl, {
            headers: headers,
            data: data
        }).then(function (res) {
            var ok = res.status >= 200 && res.status < 300;
            if (ok) {
                return res.data;
            }
            else {
                throw new Error(res.statusText || 'Bad request');
            }
        });
    };
    //#endregion
    //#region Methods: Private
    GatewayService.prototype.defaultResourceActions = function () {
        var defaults = {
            query: this.defaultAction()
        };
        return defaults;
    };
    GatewayService.prototype.defaultAction = function () {
        return {
            method: 'GET',
            isArray: false,
            headers: this.defaultHeaderAuth()
        };
    };
    GatewayService.prototype.defaultHeaderAuth = function () {
        return { 'Authorization': this.defaultHeaderAuthStr() };
    };
    GatewayService.prototype.defaultHeaderAuthStr = function () {
        return 'Bearer ' + this.tokenSvc.getToken();
    };
    GatewayService.prototype.transformRequest = function (data) {
        var formData = new FormData();
        formData.append('model', angular.toJson(data));
        angular.forEach(data, function (value, key) {
            if (!angular.isUndefined(value) &&
                value != null &&
                !angular.isUndefined(value.theFile) &&
                angular.isElement(value.theFile) &&
                value.theFile !== null)
                formData.append(key.toString(), value.theFile.files[0]);
        });
        return formData;
    };
    GatewayService.prototype.transformRequestWithFiles = function (data) {
        var formData = new FormData();
        formData.append('model', angular.toJson(data));
        angular.forEach(data, function (value, key) {
            if (key.toString() === 'documents') {
                angular.forEach(value, function (file, index) {
                    formData.append(key + '_' + index, file.fileData);
                });
            }
        });
        return formData;
    };
    GatewayService.prototype.defaultTransformResponse = function () {
        return function (data, headers) {
            var response = {};
            response.data = data;
            response.headers = headers();
            return response;
        };
    };
    GatewayService.$inject = [
        'tokenSvc',
        '$resource',
        '$http'
    ];
    return GatewayService;
}());
(function () {
    angular.module('gateway')
        .service('gatewaySvc', GatewayService);
})();
//# sourceMappingURL=gateway.svc.gatewaySvc.js.map