namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailController", [
            "$timeout",
            "$state",
            ($timeout, $state) => new DocumentPackageDetailController($timeout, $state)
        ]);

        class DocumentPackageDetailController implements ng.IController {
            constructor($timeout: ng.ITimeoutService,
                $state: ng.ui.IStateService) {

                $timeout(1).then(() => {
                    if ($state.is("DocumentPackageDetail.Summary") || $state.is("DocumentPackageDetail.Template")) {
                        return;
                    }

                    $state.go("DocumentPackageDetail.Template");
                });
            }
        }
    })();
}

