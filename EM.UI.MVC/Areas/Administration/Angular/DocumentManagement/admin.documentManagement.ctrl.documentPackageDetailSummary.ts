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
                loading: boolean
            };

            constructor(
                setActions: (actions: settings.company.contacts.ICallbackAction[]) => void,
                documentPackageService: documentPackages.IDocumentPackageService,
                existingPackage: documentPackages.IPackageDto) {

                setActions([]);

                this.vm = {
                    package: null,
                    loading: true
                };

                documentPackageService.getPackageSummary(existingPackage.id)
                    .then(p => this.vm.package = p.data)
                    .finally(() => this.vm.loading = false);
            }
        }
    })();
}

