"use strict";
var admin;
(function (admin) {
    var participants;
    (function (participants) {
        (function () {
            angular.module("admin.participants").controller("admin.part.ctrl.piuTaxDistribution", [
                "$scope",
                "participantSvc",
                function ($scope, participantSvc) { return new PiuTaxDistributionController($scope, participantSvc); }
            ]);
            var PiuTaxDistributionController = /** @class */ (function () {
                function PiuTaxDistributionController($scope, participantSvc) {
                    this.$scope = $scope;
                    this.participantSvc = participantSvc;
                }
                return PiuTaxDistributionController;
            }());
        })();
    })(participants = admin.participants || (admin.participants = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.part.ctrl.piuTaxDistribution.js.map