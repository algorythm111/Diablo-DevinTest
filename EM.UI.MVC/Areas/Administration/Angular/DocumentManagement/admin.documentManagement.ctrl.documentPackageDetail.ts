namespace admin.documentManagement {
    (function () {

        class DocumentPackageDetailController implements ng.IController {

            static readonly $inject = [
                "$timeout",
                "$state",
                "$window",
            ];

            constructor(
                $timeout: ng.ITimeoutService,
                $state: ng.ui.IStateService,
                $window: ng.IWindowService
            ) {
                const route = $window.location.href;

                $timeout(1).then(() => {
                    if (route.indexOf('#') > 0) {
                        return;
                    }

                    const sections = route.split('/');
                    const index = sections.lastIndexOf("DocumentPackageDetails");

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

        angular.module("admin.documentManagement")
            .controller("adminDocumentPackageDetailController", DocumentPackageDetailController);
    })();
}

