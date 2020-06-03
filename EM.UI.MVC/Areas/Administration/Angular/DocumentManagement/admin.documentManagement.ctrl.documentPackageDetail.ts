namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailController", [
            "$state",
            "$window",
            "$timeout",
            ($state, $window, $timeout) => new DocumentPackageDetailController($state, $window, $timeout)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            constructor($state: ng.ui.IStateService,
                $window: ng.IWindowService,
                $timeout: ng.ITimeoutService) {
                let sections = $window.location.href.split('/');
                $timeout(10).then(() => {
                    if (this.newPackage(sections)) {
                        console.log("Template");
                        $state.go("DocumentPackageDetail.Template");
                    }
                    else {
                        console.log("Summary");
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

