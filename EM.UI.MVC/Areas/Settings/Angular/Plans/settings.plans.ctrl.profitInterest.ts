(function() {
    angular.module("settings.plans")
        .controller("settingsPlansProfitInterestController", [
            "$scope",
            ($scope) => new ProfitInterestController($scope)]);

    interface IProfitInterestControllerScope extends ng.IScope {

    }

    class ProfitInterestController implements ng.IController {

        constructor(private $scope: IProfitInterestControllerScope) {

        }
    }
})();