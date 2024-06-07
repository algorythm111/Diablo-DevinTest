namespace admin.fileManager {
    export class FileManagerGateway {

        static readonly $inject = ["gatewaySvc"];

        constructor(private gatewaySvc: GatewayService) { }

        getAuthToken(): string {
            let authHeader = this.gatewaySvc.defaultHeaderAuth();
            return authHeader.Authorization;
        }

        getCsrfToken(): string {
            let authHeader = this.gatewaySvc.defaultCsrfAuth();
            return authHeader["csrf-token"];
        }


        download(data: any): angular.IHttpPromise<string> {
            const downloadRequest = this.gatewaySvc.createResourceWithParams("/EM/api/filemanager/Download", {}, false, false, true);
            const promise = downloadRequest.set(data).$promise;
            return promise;
        }

        checkForMultipleCompanyAccess() {
            const request = this.gatewaySvc.createResource("/EM/api/account/checkForMultipleCompanyAccess");
            return request.query().$promise;
        }
    }
    (() => {
        angular.module("admin.fileManager")
            .service("admin.fileManager.fileManagerGateway", FileManagerGateway);
    })();
}
