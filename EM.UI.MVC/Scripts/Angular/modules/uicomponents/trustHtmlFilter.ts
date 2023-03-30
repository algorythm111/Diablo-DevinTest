namespace uic {
    (function () {
        angular.module('uic').filter('trustHtml', TrustHtmlFilter);

        TrustHtmlFilter.$inject = ['$sce'];

        function TrustHtmlFilter($sce: ng.ISCEService): Function {
            return (input) => {
                return $sce.trustAsHtml(input);
            };
        }
    })();
}
