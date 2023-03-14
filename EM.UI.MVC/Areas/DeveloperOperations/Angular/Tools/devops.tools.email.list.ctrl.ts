class NotificationSandboxController {
    static readonly $inject = [
        "DevOpsService",
        "$uibModal",
        "$scope",
    ];

    constructor(
        private readonly devOpsService: DevOpsService,
        private readonly $uibModal: ng.ui.bootstrap.IModalService,
        private readonly $scope: any,
    ) {
        this.$scope.datapager = this.dataPager.bind(this);
        this.$scope.onclickfunc = this.openDetails.bind(this);
    }

    private dataPager(pageSize: number, pageNum: number, asOfDate: Date, filters: uic.types.IFilters, sort: uic.types.ISort) {
        return this.devOpsService.getNotificationEmailSandboxList(pageSize, pageNum, filters, sort);
    }

    private openDetails(item: INotificationEmailSandbox) {
        this.$uibModal.open(
            {
                templateUrl: '/em/Areas/DeveloperOperations/Angular/Tools/devops.tools.email.modal.html',
                controller: 'devopsToolsEmailModalController',
                controllerAs: 'modalCtrl',
                size: 'xl-auto',
                resolve: {
                    item: item
                }
            }
        );
    }

    public columnDefs = [
        {
            displayName: "Id",
            field: "emailId",
            type: "number",
            visible: false,
        },
        {
            displayName: "Sent At",
            field: "sentAt",
            type: "date",
            filter: "short",
            visible: true,
            width: 180,
        },
        {
            displayName: "From",
            field: "sentFrom",
            type: "string",
            visible: true,
        },
        {
            displayName: "To",
            field: "sentTo",
            type: "string",
            visible: true,
        },
        {
            displayName: "BCC",
            field: "emailBcc",
            type: "string",
            visible: false,
        },
        {
            displayName: "Subject",
            field: "emailSubject",
            type: "string",
            visible: true,
        }
    ] as uiGrid.IColumnDef[];
}

angular.module("devops.tools")
    .controller("NotificationSandboxController", NotificationSandboxController);