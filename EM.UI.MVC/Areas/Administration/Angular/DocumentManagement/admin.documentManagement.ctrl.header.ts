namespace admin.documentManagement {
    (function () {
        interface IDocumentManagementHeaderControllerScope extends ng.IScope {
            localStorage: any,
            accessibleMenus: any
        }

        class DocumentManagementHeaderController implements ng.IController {

            static readonly $inject = [
                "$scope",
                "$localStorage",
            ];

            constructor(
                private $scope: IDocumentManagementHeaderControllerScope,
                private $localStorage: any,
            ) {
                if ($localStorage["userProfileLocal"] == null) {
                    $localStorage["userProfileLocal"] = {};
                }

                this.$scope.localStorage = $localStorage["userProfileLocal"];
                this.$scope.accessibleMenus = this.$scope.localStorage["accessibleMenus"];
            }
        }

        angular.module("admin.documentManagement")
            .controller("adminDocumentManagementHeaderController", DocumentManagementHeaderController);

    })();
}