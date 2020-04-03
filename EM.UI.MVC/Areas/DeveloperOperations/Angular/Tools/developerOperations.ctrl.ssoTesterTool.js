"use strict";
(function () {
    'use strict';
    angular.module("devops.tools").controller("devopsSSOTesterToolCtrl", ctrlFn);
    ctrlFn.$inject = ["$scope", "gatewaySvc", "$location"];
    function ctrlFn($scope, gatewaySvc, $location) {
        $scope.samlText = "";
        $scope.postUrl = window.location.origin + "/sys/sso/saml/acs.aspx";
        $("#ssoTesterForm").attr("action", $scope.postUrl);
        $scope.formatText = function () {
            if ($scope.samlText != "") {
                var text = $scope.samlText;
                var data = [];
                for (var i = 0; i < text.length; i++) {
                    data.push(text.charCodeAt(i));
                }
                $scope.samlText = _arrayBufferToBase64(data);
            }
        };
        function _arrayBufferToBase64(buffer) {
            var binary = '';
            var bytes = new Uint8Array(buffer);
            var len = bytes.byteLength;
            for (var i = 0; i < len; i++) {
                binary += String.fromCharCode(bytes[i]);
            }
            return window.btoa(binary);
        }
    }
})();
//# sourceMappingURL=developerOperations.ctrl.ssoTesterTool.js.map