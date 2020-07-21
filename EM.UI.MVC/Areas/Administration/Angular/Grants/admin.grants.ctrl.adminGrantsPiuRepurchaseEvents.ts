namespace admin.grants {
    (function() {
        "use strict";

        angular.module("admin.grants").controller("adminGrantsPiuRepurchaseEvents", [
            "$scope", "$uibModal", "grantService", "uiAlertsService",
            ($scope, $uibModal, grantService, uiAlertService) => new PiuRepurchaseController($scope, $uibModal, grantService, uiAlertService)
        ])
    })();

    class PiuRepurchaseController implements ng.IController {

        isInitialized: boolean = false;

        constructor(
            private $scope: ng.IScope,
            private $uibModel: ng.ui.bootstrap.IModalService,
            private grantService: unknown,
            private uiAlertService: IUiAlertsService) {

            this.isInitialized = true;
        }
    }
}