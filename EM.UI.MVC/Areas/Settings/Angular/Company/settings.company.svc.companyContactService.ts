namespace settings.company {
    export interface ICompanyContactService {
        updateContact(contactDto: ICompanyContactDto): angular.IHttpPromise<ICompanyContactDto>;
        getContacts: (pageSize: number, pageNum: number, filters: ICompanyContactFilter, sort: ISort) => ng.IHttpPromise<ICompanyContactDto[]>;
        getJobTitles: () => ng.IHttpPromise<ILookupCategory>;
        getDistributionGroups: () => ng.IHttpPromise<ILookupCategory>;
        getEquityHolders: (filters: string) => ng.IPromise<IEquityHolderDto[]>;
        getEquityHolder: (id: number) => ng.IPromise<IEquityHolderDto>;
        getCompany: (id: number) => ng.IPromise<ICompanyDto>;
        createContact: (contact: ICompanyContactDto) => ng.IHttpPromise<ICompanyContactDto>;
        deleteContact: (id: number) => ng.IHttpPromise<void>;
        getContact: (id: number) => ng.IHttpPromise<ICompanyContactDto>;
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

            public updateContact(contactDto: ICompanyContactDto): angular.IHttpPromise<ICompanyContactDto> {
                return this.companyContactGatewaySvc.updateContact(contactDto);
            }

            public getContacts(pageSize: number, pageNum: number, filters: ICompanyContactFilter, sort: ISort) {
                return this.companyContactGatewaySvc.getContacts(pageSize, pageNum, filters, sort);
            }

            public getJobTitles() {
                return this.companyContactGatewaySvc.getJobTitles();
            }

            public getDistributionGroups() {
                return this.companyContactGatewaySvc.getDistributionGroups();
            }

            public getEquityHolders(filter: string) {
                let displayNameFilter: IEquityHolderFilter = {
                    displayName: [filter]
                };
                let eqHolderCodeFilter: IEquityHolderFilter = {
                    equityHolderCode: [filter]
                };

                let eqhPromise = this.companyContactGatewaySvc.getEquityHolders(eqHolderCodeFilter, 50);
                let namePromise = this.companyContactGatewaySvc.getEquityHolders(displayNameFilter, 50);

                return this.$q.all([eqhPromise, namePromise])
                    .then(results => {
                        // Map the two queries together into a single collection
                        let map = {};
                        results[0].data.forEach(d => map[d.id] = d);
                        results[1].data.forEach(d => map[d.id] = d);

                        let ret: IEquityHolderDto[] = [];
                        Object.keys(map).forEach(k => {
                            ret.push(map[k]);
                        });
                        ret.forEach(eqh => eqh.displayNameAndEquityHolderCode = eqh.displayName + " (" + eqh.equityHolderCode + ")");

                        return ret;
                    });
            }

            public getEquityHolder(id: number) {
                return this.companyContactGatewaySvc.getEquityHolder(id)
                    .then(eqh => {
                        eqh.displayNameAndEquityHolderCode = eqh.displayName + " (" + eqh.equityHolderCode + ")";
                        return eqh;
                    });
            }

            public getCompany(id: number) {
                return this.companyContactGatewaySvc.getCompany(id);
            }

            public createContact(contact: ICompanyContactDto) {
                return this.companyContactGatewaySvc.createContact(contact);
            }

            public deleteContact(id: number) {
                return this.companyContactGatewaySvc.deleteContact(id);
            }

            public getContact(id: number) {
                return this.companyContactGatewaySvc.getContact(id);
            }
        }
    })();
}