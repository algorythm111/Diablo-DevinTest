namespace Settings.InvestorFirms {
    class InvestorFirmsGateway {
        public static readonly $inject = ["gatewaySvc", "$resource", "$q"];

        constructor(private readonly gatewaySvc: GatewayService,
            private readonly $resource: ng.resource.IResourceService,
            private readonly $q: IQService) { }

        public getInvestorFirmLinksPromise(companyId: number): Promise<InvestorFirmLinksDto[]> {
            return this.gatewaySvc.createResourceWithParams("/em/api/investorfirms/links/:companyId",
                { companyId }).query().$promise as Promise<InvestorFirmLinksDto[]>;
        }
    }

    InvestorFirms.Module.service("investorFirmsGateway", InvestorFirmsGateway);
}
