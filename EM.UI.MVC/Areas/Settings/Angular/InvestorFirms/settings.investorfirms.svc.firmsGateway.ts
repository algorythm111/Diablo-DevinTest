namespace Settings.InvestorFirms {
    class InvestorFirmsGateway {
        public static readonly $inject = ["gatewaySvc", "$resource"];

        constructor(private readonly gatewaySvc: GatewayService,
            private readonly $resource: ng.resource.IResourceService) { }

        public getInvestorFirmLinksPromise(companyId: number): ng.IPromise<DataResponse<InvestorFirmLinksDto[]>> {
            return this.gatewaySvc.createResourceWithParams("/em/api/investorfirms/links/:companyId",
                { companyId }).query().$promise;
        }
    }

    InvestorFirms.Module.service("investorFirmsGateway", InvestorFirmsGateway);
}
