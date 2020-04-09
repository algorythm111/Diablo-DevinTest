(function() {
    angular.module("settings.plans")
        .controller("settingsPlansProfitInterestController", [
            "$scope",
            "$window",
            "$q",
            "planSvc",
            ($scope, $window, $q, planSvc) => new ProfitInterestController($scope, $window, $q, planSvc)]);

    // DEBT: The plan service needs to converted to TypeScript and expose an interface for other TS files to consume.
    //       Adding this local type definition for now.
    interface IPlanService {
        /// Properties
        planId: number;
        planDetail: any; // DEBT: need a type for this

        // Functions
        loadDefaults: () => void;
        initializeData: (planId: number) => ng.IPromise<never> | boolean;
    }

    class ProfitInterestController implements ng.IController {

        enableControls: boolean;
        data: any;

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
            this.data = null;
        }

        private setControllerState() {
            this.data = this.planSvc.planDetail;
            this.enableControls = true;
        }
    }
})();