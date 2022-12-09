class DevopsToolsEmailModalController {
    static readonly $inject = [
        "$scope",
        "$uibModalInstance",
        "DevOpsService",
        "item",
    ];

    constructor(
        private readonly $scope,
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        private readonly devOpsService: DevOpsService,
        private readonly item: INotificationEmailSandbox,
    ) {
        this.$scope.model = this.item;
        this.$scope.loading = true;
        this.devOpsService.getNotificationEmailSandbox(this.item.emailId)
            .then(x => {
                this.$scope.model = x;
            })
            .finally(() => this.$scope.loading = false);
    }

    public close() {
        this.$uibModalInstance.dismiss();
    }
}

angular.module('devops.tools').controller('devopsToolsEmailModalController', DevopsToolsEmailModalController);
