namespace settings.company {
    export interface ICompanyContactGateway {
        updateContact(contactDto: ICompanyContactDto): angular.IHttpPromise<ICompanyContactDto>;
        getContacts: (pageSize: number, pageNum: number, filters: ICompanyContactFilter, sort: ISort) => ng.IPromise<ng.IHttpResponse<ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<ILookupCategory>>;
        getEquityHolders: (filters: IEquityHolderFilter, pageSize: number) => ng.IPromise<ng.IHttpResponse<IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<ICompanyDto>;
        createContact: (contact: ICompanyContactDto) => ng.IHttpPromise<ICompanyContactDto>;
        deleteContact: (id: number) => ng.IPromise<ng.IHttpResponse<void>>;
        getContact: (id: number) => ng.IHttpPromise<ICompanyContactDto>;
    }

    (function () {
        angular.module("settings.company")
            .service("companyContactGatewaySvc", ["gatewaySvc", (gatewaySvc) => new CompanyContactGateway(gatewaySvc)]);

        class CompanyContactGateway implements ICompanyContactGateway {
            constructor(private gatewaySvc: any) { }

            public updateContact(contactDto: ICompanyContactDto): angular.IHttpPromise<ICompanyContactDto> {
                return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                    .update(contactDto)
                    .$promise;
            }

            public getContacts(pageSize: number, pageNum: number, filters: ICompanyContactFilter, sort: ISort) {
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

            public getEquityHolders(filters: IEquityHolderFilter, pageSize: number) {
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

            public createContact(contact: ICompanyContactDto) {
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