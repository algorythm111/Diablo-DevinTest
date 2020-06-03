namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailSummaryController", [
            () => new DocumentPackageDetailSummaryController()
        ]);

        class DocumentPackageDetailSummaryController implements ng.IController {
            constructor() { }
        }
    })();
}

