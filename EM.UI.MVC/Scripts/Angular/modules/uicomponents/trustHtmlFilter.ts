namespace uic {

    class TrustHtmlFilter {
        public static readonly $inject: string[] = ['$sce'];
        public static filter($sce: ng.ISCEService) {
            return (input) => {
                return $sce.trustAsHtml(input);
            };
        }
    }

    (function () {
        angular.module('uic').filter('trustHtml', TrustHtmlFilter.filter);
    })();
}


//namespace uic {
//    class CustomConfirmModalController {
//        public static readonly $inject = ['$scope', '$uibModalInstance', 'data'];
//        constructor(private $scope: ng.IScope, private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService, data: any) {

//        }
//    }
//    (function () {
//        angular.module('uic').controller('customConfirmModalController', CustomConfirmModalController);
//    })();
//}
