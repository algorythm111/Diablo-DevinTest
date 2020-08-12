namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailController", [
            "$timeout",
            "$state",
            "$window",
            ($timeout, $state, $window) => new DocumentPackageDetailController($timeout, $state, $window)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            constructor($timeout: ng.ITimeoutService,
                $state: ng.ui.IStateService,
                $window: ng.IWindowService) {

                let route = $window.location.href;

                $timeout(1).then(() => {
                    if (route.indexOf('#') > 0) {
                        return;
                    }

                    let sections = route.split('/');
                    let index = sections.lastIndexOf("DocumentPackageDetails");

                    if (index == sections.length - 1) {
                        $state.go("DocumentPackageDetail.Template", null, { location: "replace" });
                        return;
                    }

                    if (isNaN(parseInt(sections[index + 1]))) {
                        $state.go("DocumentPackageDetail.Template", null, { location: "replace" });
                    } else {
                        $state.go("DocumentPackageDetail.Summary", null, { location: "replace" });
                    }

                });
            }
        }
    })();
}

