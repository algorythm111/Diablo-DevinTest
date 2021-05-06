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
