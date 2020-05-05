namespace settings.company {
    export interface ICompanyContactService {
        getContacts: (pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: string[]) => ng.IPromise<ng.IHttpResponse<ICompanyContactDto[]>>;
        getJobTitles: () => ng.IPromise<ng.IHttpResponse<ILookupCategory>>;
        getDistributionGroups: () => ng.IPromise<ng.IHttpResponse<ILookupCategory>>;
        getEquityHolders: (filters: string) => ng.IPromise<IEquityHolderDto[]>;
        getEquityHolder: (id: number) => ng.IPromise<IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<ICompanyDto>;
        createContact: (contact: ICompanyContactDto) => ng.IPromise<ICompanyContactDto>;
    }

    (function () {
        angular.module("settings.company").service("contactService", [
            "$q",
            "companyContactGatewaySvc",
            ($q, companyContactGatewaySvc) => new CompanyContactService($q, companyContactGatewaySvc)]);

        class CompanyContactService implements ICompanyContactService {
            constructor(
                private $q: ng.IQService,
                private companyContactGatewaySvc: ICompanyContactGateway) { }

            public getContacts(pageSize: number, pageNum: number, filters: Map<string, string[]>, sort: string[]) {
                return this.companyContactGatewaySvc.getContacts(pageSize, pageNum, filters, sort);
            }

            public getJobTitles() {
                return this.companyContactGatewaySvc.getJobTitles();
            }

            public getDistributionGroups() {
                return this.companyContactGatewaySvc.getDistributionGroups();
            }

            public getEquityHolders(filter: string) {
                let eqHolderCodeFilter: Map<string, string[]> = new Map();
                eqHolderCodeFilter.set("equityHolderCode}", [filter]);
                let displayNameFilter: Map<string, string[]> = new Map();
                displayNameFilter.set("displayName}", [filter]);

                let eqhPromise = this.companyContactGatewaySvc.getEquityHolders(eqHolderCodeFilter, 50);
                let namePromise = this.companyContactGatewaySvc.getEquityHolders(displayNameFilter, 50);

                return this.$q.all([eqhPromise, namePromise])
                    .then(results => {
                        // Map the two queries together into a single collection
                        let map: Map<number, IEquityHolderDto> = new Map();
                        results[0].data.forEach(d => map.set(d.id, d));
                        results[1].data.forEach(d => map.set(d.id, d));

                        let ret: IEquityHolderDto[] = Array.from(map.values());
                        ret.forEach(eqh => eqh.displayNameAndEquityHolderCode = eqh.displayName + " (" + eqh.equityHolderCode + ")");

                        return ret;
                    });
            }

            public getEquityHolder(id: number) {
                return this.companyContactGatewaySvc.getEquityHolder(id);
            }

            public getCompany(id: number) {
                return this.companyContactGatewaySvc.getCompany(id);
            }

            public createContact(contact: ICompanyContactDto) {
                return this.companyContactGatewaySvc.createContact(contact);
            }
        }
    })();
}