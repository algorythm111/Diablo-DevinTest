class ModalController {
    private parser = new DOMParser();
    private serializer = new XMLSerializer();

    static readonly $inject = [
        "item",
        "$uibModalInstance",
        "DevOpsService",
        "$scope",
    ];

    constructor(
        private readonly item: INotificationEmailSandbox,
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        private readonly devOpsService: DevOpsService,
        private readonly $scope,
    ) {
        $scope.model = item;
        $scope.loading = true;
        this.devOpsService.getNotificationEmailSandbox(item.emailId)
            .then(x => {
                x.emailBody = this.sanitize(x.emailBody)
                $scope.model = x;
            })
            .finally(() => $scope.loading = false);
    }

    public close() {
        this.$uibModalInstance.dismiss();
    }

    /**
     * Sanitizes an HTML string by stripping scripts and forces all links to open in a new window.
     * @param str An HTML string to process.
     */
    private sanitize(str: string) {
        var document = this.parser.parseFromString(str, "text/html");
        Array.from(document.querySelectorAll("a")).forEach(a => a.target = "_blank");
        Array.from(document.querySelectorAll("script")).forEach(x => x.remove());
        Array.from(document.querySelectorAll("*")).forEach(x => {
            for (let i = 0, len = x.attributes.length; i < len; i++) {
                let attr = x.attributes[i];
                if (attr.name.startsWith("on") || attr.value.trim().toLowerCase().startsWith("javascript:")) {
                    attr.value = "";
                }
            }
        });
        var result = this.serializer.serializeToString(document);
        return result;
    }
}

angular.module('devops.tools').controller('ModalController', ModalController);
