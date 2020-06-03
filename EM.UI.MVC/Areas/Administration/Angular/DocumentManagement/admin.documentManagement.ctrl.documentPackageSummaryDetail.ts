namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageSummaryDetailController", [
            () => new DocumentPackageSummaryDetailController()
        ]);

        class DocumentPackageSummaryDetailController implements ng.IController {
            constructor() { }
        }
    })();
}

