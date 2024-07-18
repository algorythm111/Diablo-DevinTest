namespace admin.fileManager {
    export class FileManagerService {

        static readonly $inject = ["admin.fileManager.fileManagerGateway"];

        constructor(private readonly gateway: admin.fileManager.FileManagerGateway) { }

        getAuthToken(): string {
            return this.gateway.getAuthToken();
        }

        getCsrfToken(): string {
            return this.gateway.getCsrfToken();
        }
        
        download(data: any): angular.IHttpPromise<string> {
            return this.gateway.download(data);
        }

        checkForMultipleCompanyAccess() {
            return this.gateway.checkForMultipleCompanyAccess();
        }
    }

    (function () {
        angular.module("admin.fileManager")
            .service("admin.fileManager.fileManagerService", FileManagerService);
    })();
}
