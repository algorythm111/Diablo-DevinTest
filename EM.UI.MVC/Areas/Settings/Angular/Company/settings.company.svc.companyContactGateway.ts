namespace settings.company {
    export interface ICompanyContactGateway {
        getContacts: (pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: string[]) => ng.IPromise<ng.IHttpResponse<ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<ILookupCategory>>;
        getEquityHolders: (filters: Map<string, string[]>, pageSize: number) => ng.IPromise<ng.IHttpResponse<IEquityHolderDto[]>>;
        getEquityHolder: (id: number) => ng.IPromise<IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<ICompanyDto>;
        createContact: (contact: ICompanyContactDto) => ng.IPromise<ICompanyContactDto>;
    }

    (function () {
        angular.module("settings.company")
            .service("companyContactGatewaySvc", ["gatewaySvc", (gatewaySvc) => new CompanyContactGateway(gatewaySvc)]);

        class CompanyContactGateway implements ICompanyContactGateway {
            constructor(private gatewaySvc: any) { }

            public getContacts(pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: string[]) {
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

            public createContact(contact: ICompanyContactDto) {
                return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                    .set(contact)
                    .$promise;
            }
        }
    })();
}