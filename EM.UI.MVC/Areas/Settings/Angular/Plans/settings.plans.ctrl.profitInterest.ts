namespace settings.plans.types.profitInterest {
    (function() {

        angular.module("settings.plans")
            .controller("settingsPlansProfitInterestController", [
                "$scope",
                "$window",
                "$q",
                "planSvc",
                ($scope, $window, $q, planSvc) => new ProfitInterestController($scope, $window, $q, planSvc)]);

        class ProfitInterestController implements ng.IController {

            enableControls: boolean;

            constructor(
                private $scope: ng.IScope,
                $window: ng.IWindowService,
                $q: ng.IQService,
                private planSvc: IPlanService) {

                let pathArray = $window.location.pathname.split('/');
                let planId = pathArray.pop();

                if (planId === "Detail") {
                    this.planSvc.loadDefaults();
                }
                else {
                    let planIdNum = parseInt(planId);

                    if (this.planSvc.planId !== planIdNum) {
                        $q.when(this.planSvc.initializeData(planIdNum))
                            .then(() => {
                                this.setControllerState();
                            });
                    } else {
                        this.setControllerState();
                    }
                }

                this.enableControls = false;
            }

            private setControllerState() {
                this.enableControls = true;

                // Find the security in the list of available securities
                let security = _.filter(this.planSvc.securityList, sec => sec.id === this.planSvc.planDetail.security.id);

                // Make sure it's a security type that allows profit interest functionality
                if (security.length === 1) {
                    let allowedSecurityTypes = [
                        "Common Stock",
                        "Preferred Stock - Convertible",
                        "Preferred Stock - Nonconvertible"
                    ];

                    this.enableControls = _.contains(allowedSecurityTypes, security[0].securityType);
                } else {
                    // This shouldn't happen
                    this.enableControls = false;
                }
            }
        }

    })();
}