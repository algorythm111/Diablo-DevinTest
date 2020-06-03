namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailSummaryController", [
            "setActions",
            "admin.documentManagement.documentPackages.documentPackageService",
            "package",
            (setActions, documentPackageService, existingPackage) => new DocumentPackageDetailSummaryController(setActions, documentPackageService, existingPackage)
        ]);

        class DocumentPackageDetailSummaryController implements ng.IController {
            vm: {
                package: documentPackages.IPackageDto
            };

            constructor(
                setActions: (actions: settings.company.contacts.ICallbackAction[]) => void,
                documentPackageService: documentPackages.IDocumentPackageService,
                existingPackage: documentPackages.IPackageDto) {

                setActions([]);

                this.vm = {
                    package: existingPackage
                };
            }
        }
    })();
}

