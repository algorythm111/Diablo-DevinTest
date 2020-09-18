namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailContainerController", [
            "$timeout",
            "detailActions",
            "package",
            "$state",
            ($timeout, detailActions, existingPackage, $state) => new DocumentPackageDetailController($timeout, detailActions, existingPackage, $state)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            vm: {
                title: string;
                newPackage: boolean;
                actions: uic.types.ICallbackAction[],
                showPackageSummaryTab: boolean
            }

            constructor($timeout: ng.ITimeoutService,
                detailActions: uic.types.ICallbackAction[],
                existingPackage: documentPackages.IPackageDto,
                $state: ng.ui.IStateService) {
                this.vm = {
                    title: "",
                    newPackage: existingPackage === null,
                    actions: [],
                    showPackageSummaryTab: existingPackage?.packageTypeDetails.enum !== admin.documentManagement.documentPackages.PackageType.Distribution &&
                        existingPackage?.packageTypeDetails.enum !== admin.documentManagement.documentPackages.PackageType.CertificateRepresentation &&
                        existingPackage?.packageTypeDetails.enum !== admin.documentManagement.documentPackages.PackageType.StandAlone
                };

                this.vm.actions = detailActions;

                $timeout(1).then(() => {
                    if (this.vm.newPackage) {
                        this.vm.title = "New Document Package";
                    }
                    else {
                        this.vm.title = existingPackage.name;
                    }

                    if (!this.vm.showPackageSummaryTab) {
                        $state.go("DocumentPackageDetail.Template", null, { location: "replace" });
                    }
                });
            }
        }
    })();
}

