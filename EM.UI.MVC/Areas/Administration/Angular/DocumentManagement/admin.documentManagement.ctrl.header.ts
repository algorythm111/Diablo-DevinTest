namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement")
            .controller("adminDocumentManagementHeaderController", [
                "$scope",
                "$window",
                "$localStorage",
                "$state",
                ($scope, $window, $localStorage, $state) => new DocumentManagementHeaderController($scope, $window, $localStorage, $state)
            ]);

        interface IDocumentManagementHeaderControllerScope extends ng.IScope {
            localStorage: any,
            accessibleMenus: any
        }

        class DocumentManagementHeaderController implements ng.IController {

            constructor(private $scope: IDocumentManagementHeaderControllerScope,
                private $window: any,
                private $localStorage: any,
                private $state: any) {

                if ($localStorage["userProfileLocal"] == null) {
                    $localStorage["userProfileLocal"] = {};
                }

                this.$scope.localStorage = $localStorage["userProfileLocal"];
                this.$scope.accessibleMenus = this.$scope.localStorage["accessibleMenus"];

                let currentState = $state;

            }

        }

        
    })();
}


//ctrlFn.$inject = ["$scope", "$window", "$localStorage", "$state"];
//function ctrlFn($scope, $window, $localStorage, $state) {
//    var vm = this;

//    if ($localStorage["userProfileLocal"] == null) {
//        $localStorage["userProfileLocal"] = {};
//    }

//    vm.localStorage = $localStorage["userProfileLocal"];
//    vm.accessibleMenus = vm.localStorage["accessibleMenus"];

//    vm.currentState = $state;


//}