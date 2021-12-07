class UserProfileGateway {
    static readonly $inject = [
        "gatewaySvc",
    ];

    constructor(
        private readonly gatewaySvc: GatewayService
    ) {
    }

    /** EM.Services.Controllers.AccountController.GetCurrentProfile() */
    public getCurrentProfile(): Promise<UserProfileDTO> {
        return this.gatewaySvc.createResource("/EM/api/account/profile").query().$promise;
    }
}

angular.module('userprofile').service('userProfileGateway', UserProfileGateway);
