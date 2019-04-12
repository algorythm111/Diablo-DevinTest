(function () {
    angular.module('reports').controller('quickLookController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "$location", "reportCode", "reportTitle", "helpUrl"];
    function ctrlFn($uibModalInstance,$location, reportCode, reportTitle, helpUrl) {
        var me = this;
        me.reportCode = reportCode;
        me.reportTitle = reportTitle;
        var beginIndex = helpUrl.lastIndexOf('/');
        var trimmed = helpUrl.substring(beginIndex);
        var endIndex = trimmed.lastIndexOf('.');
        me.modifiedCode = trimmed.substring(1, endIndex).toUpperCase();

        var protocol = $location.protocol();
        var host = $location.host();
        me.imagePath = protocol + "://" + host + "/em/Help/Content/Resources/Images/reports/" + me.modifiedCode + ".png";

        me.ok = function () {
            $uibModalInstance.dismiss('cancel');
        }

    }
})();
