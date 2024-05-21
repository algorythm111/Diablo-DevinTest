namespace settings.plans {
    class PlanREParticpantAttributeController implements ng.IController {

        isLoading: boolean = false;
        public static readonly $inject = [
            "$uibModalInstance", "planSvc"
        ];
        get planService() {
            return this.planSvc;
        }
        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private planSvc: PlanService
        ) {
            this.isLoading = false;
        }

        private cancel() {
            this.$uibModalInstance.dismiss('cancel');
        }

    }

    (function () {
        angular.module("settings.plans")
            .controller("settingsplanREParticipantAttributeController", PlanREParticpantAttributeController);

    })();
}

