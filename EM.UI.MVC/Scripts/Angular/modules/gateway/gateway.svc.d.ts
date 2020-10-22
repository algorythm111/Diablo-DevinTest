interface RequestParams {
    [key: string]: any;
}

interface GatewayService {
    createResource: <TResource>(url: string) => angular.resource.IResource<TResource>
    createResourceWithParams: <TResource>(url: string, params: RequestParams, isArray?: boolean, stripTrailingSlash?: boolean, transformResponse?: boolean) => angular.resource.IResource<TResource>;
    propToArray: (data: Object) => Array<any>;
}
