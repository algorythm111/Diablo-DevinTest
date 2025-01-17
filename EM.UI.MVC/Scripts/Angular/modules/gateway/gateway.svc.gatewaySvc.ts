Date.prototype.toISOString = function () {
  return this.getFullYear() +
    '-' + pad(this.getMonth() + 1) +
    '-' + pad(this.getDate()) +
    'T' + pad(this.getHours()) +
    ':' + pad(this.getMinutes()) +
    ':' + pad(this.getSeconds()) +
    '.' + (this.getMilliseconds() / 1000).toFixed(3).slice(2, 5) +
    'Z';
}

Date.prototype.toZonelessString = function () {
  return this.getFullYear() +
    '-' + pad(this.getMonth() + 1) +
    '-' + pad(this.getDate()) +
    'T' + pad(this.getHours()) +
    ':' + pad(this.getMinutes()) +
    ':' + pad(this.getSeconds()) +
    '.' + (this.getMilliseconds() / 1000).toFixed(3).slice(2, 5);
}

const pad = (number) => {
  if (number < 10) {
    return '0' + number;
  }
  return number;
}

class GatewayService {

  public static $inject = [
    'tokenSvc',
    '$resource',
    '$http'
  ];

  constructor(
    private tokenSvc: ITokenService,
    private $resource: any,
    private $http: ng.IHttpService
  ) {
  }

  //#region Methods: Public
  //TODO: Refactor this to move  to utils service
  propToArray(data: Object): any {
    const retArr = [];
    for (const prop in data) {
      if (data.hasOwnProperty(prop)) {
        retArr.push({ 'id': prop, 'value': data[prop] });
      }
    }
    return retArr;
  }

  createResource(endpointUrl: string) {
    const actions = this.defaultResourceActions();
    actions.set = this.defaultAction();
    actions.set.method = 'POST';

    const genericResource = this.$resource(
      endpointUrl, {}, actions
    );
    return genericResource;
  }

  createResourceWithParams(endpointUrl: string, params?: any, isArray?: boolean, stripTrailingSlash?: boolean, transformResponse?: boolean) {
    const actions = this.defaultResourceActions();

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


    let stripper = true;
    if (angular.isDefined(stripTrailingSlash)) {
      stripper = stripTrailingSlash;
    }

    const genericResource = this.$resource(
      endpointUrl, params, actions, { stripTrailingSlashes: stripper }
    );
    return genericResource;
  }

  basicFilePostResource(endpointUrl: string, params: any) {
    const actions = this.defaultResourceActions();
    actions.set = this.defaultAction();
    actions.set.method = 'POST';
    actions.set.headers = angular.extend(actions.set
      .headers ||
      {},
      { 'Content-Type': undefined }); 
    actions.set.transformRequest = [];
    const genericResource = this.$resource(
      endpointUrl,
      params,
      actions
    );
    return genericResource;

    }

  basicUint8FilePostResource(endpointUrl: string, params: any) {
      const actions = this.defaultResourceActions();
      actions.set = this.defaultAction();
      actions.set.method = 'POST';
      actions.set.headers = angular.extend(actions.set
          .headers ||
          {},
          { 'Content-Type': undefined });
      actions.set.transformRequest = this.transformRequestWithUint8File;
      const genericResource = this.$resource(
          endpointUrl,
          params,
          actions
      );
      return genericResource;
  }

  createPostWithFile(endpointUrl: string, params: any, isArray: boolean, stripTrailingSlash: boolean) {
    const actions = this.defaultResourceActions();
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

    let stripper = true;
    if (angular.isDefined(stripTrailingSlash)) {
      stripper = stripTrailingSlash;
    }

    const genericResource = this.$resource(
      endpointUrl, params, actions, { stripTrailingSlashes: stripper }
    );
    return genericResource;
  }

  createPostWithMultipleFiles(endpointUrl: string, params?: any, isArray?: boolean, stripTrailingSlash?: boolean) {
    const actions = this.defaultResourceActions();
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

    let stripper = true;
    if (angular.isDefined(stripTrailingSlash)) {
      stripper = stripTrailingSlash;
    }

    const genericResource = this.$resource(
      endpointUrl, params, actions, { stripTrailingSlashes: stripper }
    );
    return genericResource;
  }

  createPutWithMultipleFiles(endpointUrl: string, params?: any, isArray?: boolean, stripTrailingSlash?: boolean) {
    const actions = this.defaultResourceActions();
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

    let stripper = true;
    if (angular.isDefined(stripTrailingSlash)) {
      stripper = stripTrailingSlash;
    }

    const genericResource = this.$resource(
      endpointUrl, params, actions, { stripTrailingSlashes: stripper }
    );
    return genericResource;
  }

  createDeleteWithBody(endpointUrl: string, params: any) {
    const headers = this.defaultHeaderAuth();
    headers['Content-Type'] = 'application/json';
    const data = params;
    return this.$http.delete<ISaveResult>(endpointUrl, {
      headers,
      data
    }).then(res => {
      const ok = res.status >= 200 && res.status < 300;
      if (ok) {
        return res.data;
      } else {
        throw new Error(res.statusText || 'Bad request');
      }
    });
  }
  //#endregion

  //#region Methods: Private
  defaultResourceActions() {
    const defaults = {
      query: this.defaultAction()
      };
      return defaults as ng.resource.IActionHash;
  }

  defaultAction() {
    return {
      method: 'GET',
      isArray: false,
      headers: this.defaultHeaderAuth()
    } as ng.resource.IActionDescriptor;
  }

  defaultHeaderAuth() {
    return { /* 'Authorization': this.defaultHeaderAuthStr() */ } as any;
    }

    defaultCsrfAuth() {
        return { 'csrf-token':document.querySelector('meta[name="csrf-token"]')?.getAttribute('content')}
    }

  defaultHeaderAuthStr() {
    return 'Bearer ' + this.tokenSvc.getToken();
  }

  transformRequest(data) {
    const formData = new FormData();
    formData.append('model', angular.toJson(data));
    angular.forEach(data, (value, key) => {
      if (!angular.isUndefined(value) &&
        value != null &&
        !angular.isUndefined(value.theFile) &&
        angular.isElement(value.theFile) &&
        value.theFile !== null)
        formData.append(key.toString(), value.theFile.files[0]);
    });

    return formData;
    }

  transformRequestWithUint8File(data) {
      const formData = new FormData();
      const model = angular.copy(data);

      angular.forEach(data, (value, key) => {
          if (value instanceof Uint8Array) {
              const blob = new Blob([value], { type: 'application/octet-stream' });
              formData.append(key.toString(), blob);
              delete model[key];
          }
      });

      formData.append('model', angular.toJson(model));
      return formData;
  }

  transformRequestWithFiles(data) {
    const formData = new FormData();
    formData.append('model', angular.toJson(data));
    angular.forEach(data, (value, key) => {
      if (key.toString() === 'documents') {
        angular.forEach(value, function (file, index) {
          formData.append(key + '_' + index, file.fileData)
        });
      }
    });
    return formData;
  }

  defaultTransformResponse() {
    return (data, headers) => {
      const response = {} as any;
      response.data = data;
      response.headers = headers();
      return response;
    };
  }
  //#endregion
}

(function () {
  angular.module('gateway')
    .service('gatewaySvc', GatewayService);

})();