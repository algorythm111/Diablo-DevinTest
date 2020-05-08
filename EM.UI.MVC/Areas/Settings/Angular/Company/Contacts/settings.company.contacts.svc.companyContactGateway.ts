namespace settings.company.contacts {

    (function () {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.companyContactGatewaySvc", ["gatewaySvc", (gatewaySvc) => new CompanyContactGateway(gatewaySvc)]);

        class CompanyContactGateway implements ICompanyContactGateway {
            constructor(private gatewaySvc: any) { }

            public getContacts(pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: setttingscompanydtos.ISort) {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/companycontacts/contacts", {
                        pageSize: pageSize,
                        page: pageNum,
                        filters: filters,
                        sort: sort
                    })
                    .query()
                    .$promise;
            }

            public getJobTitles() {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/lookup/category/7")
                    .query()
                    .$promise;
            }

            public getDistributionGroups() {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/lookup/category/36")
                    .query()
                    .$promise;

            }

            public getEquityHolders(filters: Map<string, string[]>, pageSize: number) {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/companycontacts/participants", { filters: filters, pageSize: pageSize })
                    .query()
                    .$promise;

            }

            public getEquityHolder(id: number) {
                return this.gatewaySvc.createResourceWithParams("/em/api/equityHolder/" + id, { asOfDate: new Date() })
                    .query()
                    .$promise;
            }

            public getCompany(id: number) {
                return this.gatewaySvc.createResourceWithParams("/em/api/company/" + id)
                    .query()
                    .$promise;
            }

            public createContact(contact: setttingscompanydtos.ICompanyContactDto) {
                return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                    .set(contact)
                    .$promise;
            }
        }
    })();
}