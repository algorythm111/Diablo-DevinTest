class DevOpsService {

    static readonly $inject = [
        "gatewaySvc",
    ];

    constructor(
        private readonly gatewaySvc: GatewayService,
    ) { }

    public getNotificationEmailSandboxList(pageSize: number, page: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
        const url = "/em/api/devops/notificationEmailSandbox";
        const params = { page, pageSize, filters, sort };
        var resource = this.gatewaySvc.createResourceWithParams(url, params);
        return resource.query().$promise;
    }

    public getNotificationEmailSandbox(id: number): Promise<INotificationEmailSandbox> {
        const url = '/em/api/devops/notificationEmailSandbox/:id';
        const params = { id };
        var resource = this.gatewaySvc.createResourceWithParams(url, params);
        return resource.query().$promise;;
    }

    public getActiveReleases(): Promise<IReleaseQueueItem[]> {
        const url = "/em/api/devops/envelopereleases"
        var resourse = this.gatewaySvc.createResource(url);
        return resourse.query().$promise;
    }
}

angular.module('devops.tools').service('DevOpsService', DevOpsService);

