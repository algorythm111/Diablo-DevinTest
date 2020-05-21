namespace settings.company.contacts {

    (function () {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.companyContactGatewaySvc", ["gatewaySvc", (gatewaySvc) => new CompanyContactGateway(gatewaySvc)]);

        class CompanyContactGateway implements ICompanyContactGateway {
            constructor(private gatewaySvc: any) { }

            public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<dtos.ISaveResultOfT<dtos.ICompanyContactDto>> {
                return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                    .update(contactDto)
                    .$promise;
            }

            public getContacts(pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) {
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

            public getEquityHolders(filters: settings.company.dtos.IEquityHolderFilter, pageSize: number) {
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

            public createContact(contact: settings.company.dtos.ICompanyContactDto) {
                return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                    .set(contact)
                    .$promise;
            }

            public deleteContact(id: number) {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/companycontacts/contacts/" + id)
                    .delete()
                    .$promise;
            }

            public getContact(id: number) {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/companycontacts/contacts/" + id)
                    .query()
                    .$promise;
            }
        }
    })();
}