namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailController", [
            "$state",
            "$window",
            "$timeout",
            ($state, $window, $timeout) => new DocumentPackageDetailController($state, $window, $timeout)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            vm: {
                title: string;
            }
            constructor($state: ng.ui.IStateService,
                $window: ng.IWindowService,
                $timeout: ng.ITimeoutService) {
                let sections = $window.location.href.split('/');
                this.vm = {
                    title: ""
                };

                $timeout(1).then(() => {
                    if ($state.is("DocumentPackageDetail.Template") || $state.is("DocumentPackageDetail.Summary")) {
                        return;
                    }
                    if (this.newPackage(sections)) {
                        this.vm.title = "New Document Package";
                        $state.go("DocumentPackageDetail.Template");
                    }
                    else {
                        this.vm.title = "TODO: GET PACKAGE";
                        $state.go("DocumentPackageDetail.Summary");
                    }
                });
            }

            private newPackage(sections: string[]): boolean {
                let index = sections.lastIndexOf("DocumentPackageDetails");
                if (sections.length == index) {
                    return true; // No id value after details portion indicates new package
                }

                let packageId: number = parseInt(sections[index + 1]);
                if (isNaN(packageId) || packageId <= 0) {
                    return true;
                }

                // Id > 0 so looking for details
                return false;
            }
        }
    })();
}

