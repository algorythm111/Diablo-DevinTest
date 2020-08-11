namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailContainerController", [
            "$timeout",
            "getActions",
            "$rootScope",
            "package",
            "$state",
            ($timeout, getActions, $rootScope, existingPackage, $state) => new DocumentPackageDetailController($timeout, getActions, $rootScope, existingPackage, $state)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            vm: {
                title: string;
                newPackage: boolean;
                actions: uic.types.ICallbackAction[],
                showPackageSummaryTab: boolean
            }

            constructor($timeout: ng.ITimeoutService,
                getActions: () => uic.types.ICallbackAction[],
                $rootScope: ng.IRootScopeService,
                existingPackage: documentPackages.IPackageDto,
                $state: ng.ui.IStateService) {
                this.vm = {
                    title: "",
                    newPackage: existingPackage === null,
                    actions: [],
                    showPackageSummaryTab: existingPackage?.packageTypeDetails.enum !== admin.documentManagement.documentPackages.PackageType.Distribution &&
                                           existingPackage?.packageTypeDetails.enum !== admin.documentManagement.documentPackages.PackageType.CertificateRepresentation
                };

                $timeout(1).then(() => {
                    this.vm.actions = getActions();
                    if (this.vm.newPackage) {
                        this.vm.title = "New Document Package";
                    }
                    else {
                        this.vm.title = existingPackage.name;
                    }

                    if (!this.vm.showPackageSummaryTab) {
                        $state.go("DocumentPackageDetail.Template");
                    }
                });
                $rootScope.$on("$stateChangeSuccess", () => {
                    this.vm.actions = getActions();
                });
            }
        }
    })();
}

