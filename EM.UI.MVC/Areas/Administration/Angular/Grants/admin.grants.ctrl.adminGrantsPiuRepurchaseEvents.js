"use strict";
var admin;
(function (admin) {
    var grants;
    (function (grants) {
        (function () {
            "use strict";
            angular.module("admin.grants").controller("adminGrantsPiuRepurchaseEvents", [
                "$scope", "$uibModal", "grantService", "uiAlertsService",
                function ($scope, $uibModal, grantService, uiAlertService) { return new PiuRepurchaseController($scope, $uibModal, grantService, uiAlertService); }
            ]);
        })();
        var PiuRepurchaseController = /** @class */ (function () {
            function PiuRepurchaseController($scope, $uibModel, grantService, uiAlertService) {
                this.$scope = $scope;
                this.$uibModel = $uibModel;
                this.grantService = grantService;
                this.uiAlertService = uiAlertService;
                this.isInitialized = false;
                this.isInitialized = true;
            }
            return PiuRepurchaseController;
        }());
    })(grants = admin.grants || (admin.grants = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.grants.ctrl.adminGrantsPiuRepurchaseEvents.js.map