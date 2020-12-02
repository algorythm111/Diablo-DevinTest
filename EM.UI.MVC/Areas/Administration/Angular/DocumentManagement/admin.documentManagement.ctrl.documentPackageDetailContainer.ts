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
                packageType: string;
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
                    packageType: "",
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
                        if ($state.params !== null && $state.params.packageType !== null && $state.params.packageType !== "undefined" && $state.params.packageType === "StandAlone") {
                            this.vm.title = "New Document";
                        }                        
                    }
                    else {
                        this.vm.title = existingPackage.name;
                        this.vm.packageType = existingPackage?.packageType;
                        if (existingPackage?.packageType !== null && existingPackage?.packageType === "StandAlone") {
                            this.vm.title = "View Document Details";
                        }                        
                    }

                    if (!this.vm.showPackageSummaryTab) {
                        $state.go("DocumentPackageDetail.Template", null, { location: "replace" });
                    }
                });
            }
        }
    })();
}

