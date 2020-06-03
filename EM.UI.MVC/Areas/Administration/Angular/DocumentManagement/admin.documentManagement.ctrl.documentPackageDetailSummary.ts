namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailSummaryController", [
            "setActions",
            "admin.documentManagement.documentPackages.documentPackageService",
            "package",
            (setActions, documentPackageService, existingPackage) => new DocumentPackageDetailSummaryController(setActions, documentPackageService, existingPackage)
        ]);

        class DocumentPackageDetailSummaryController implements ng.IController {
            constructor(
                setActions: (actions: settings.company.contacts.ICallbackAction[]) => void,
                documentPackageService: documentPackages.IDocumentPackageService,
                existingPackage: documentPackages.IPackageDto) {
                setActions([]);
                console.dir(existingPackage);
            }
        }
    })();
}

