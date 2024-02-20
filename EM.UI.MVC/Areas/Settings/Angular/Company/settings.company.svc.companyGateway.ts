class CompanyGatewaySvc {
    static readonly $inject = ["gatewaySvc"];

    constructor(private readonly gatewaySvc: GatewayService) {

    }

    public getCompanyDetail(companyId: number) {
        const resource = this.gatewaySvc.createResourceWithParams("/EM/api/company/:companyId", { companyId: companyId });
        return resource.query().$promise;
    }

    public getOptions(companyId: number) {
        const resource = this.gatewaySvc.createResourceWithParams("/em/api/company/:companyId/options", { companyId: companyId });
        return resource.query().$promise;
    }

    public getSecurities() {
        const resource = this.gatewaySvc.createResource("/em/api/securities");
        return resource.query().$promise;
    }

    public updateCompany(company) {
        const resource = this.gatewaySvc.createResourceWithParams("/em/api/company/:companyId", { companyId: company.Id });
        return resource.update(company).$promise;
    }

    public createCompany(company) {
        const resource = this.gatewaySvc.createResourceWithParams("/em/api/company");
        return resource.set(company).$promise;
    }

    public getBrokerDetails(brokerId: number) {
        const resource = this.gatewaySvc.createResourceWithParams("/em/api/broker/companybroker/:brokerId", { brokerId: brokerId });
        return resource.query().$promise;
    }

    public testFtpConnection(ftpProfile) {
        const resource = this.gatewaySvc.createResourceWithParams("/em/api/company/ftptest");
        return resource.set(ftpProfile).$promise;
    }

    public uploadLogo(image, companyId: number) {
        const resource = this.gatewaySvc.basicFilePostResource("/em/api/company/:companyId/upload", { companyId: companyId });
        return resource.set(image).$promise;
    }

    public deleteLogo(companyId: number) {
        const resource = this.gatewaySvc.createResourceWithParams("/em/api/company/:companyId/logo", { companyId: companyId });
        return resource.delete().$promise;
    }
}

(() => {
    angular.module("settings.company").service("companyGatewaySvc", CompanyGatewaySvc);
})();
