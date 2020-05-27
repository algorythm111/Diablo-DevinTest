namespace admin.participants {
    (function() {
        angular.module("admin.participants").controller("admin.part.ctrl.piuTaxDistribution", [
            "$scope",
            "participantSvc",
            ($scope, participantSvc) => new PiuTaxDistributionController($scope, participantSvc)]);

        interface IPiuTaxDistributionControllerScope extends ng.IScope {
            piuTaxDistributionsForm: ng.IFormController;
        }

        class PiuTaxDistributionController {
            constructor(
                private $scope: IPiuTaxDistributionControllerScope,
                private participantSvc: IParticipantService) {

            }
        }
    })();
}