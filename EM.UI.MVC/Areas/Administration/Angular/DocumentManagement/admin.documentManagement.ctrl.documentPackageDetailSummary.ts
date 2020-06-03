namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailSummaryController", [
            "setActions",
            (setActions) => new DocumentPackageDetailSummaryController(setActions)
        ]);

        class DocumentPackageDetailSummaryController implements ng.IController {
            constructor(
                setActions: (actions: settings.company.contacts.ICallbackAction[]) => void) {
                setActions([]);
            }
        }
    })();
}

