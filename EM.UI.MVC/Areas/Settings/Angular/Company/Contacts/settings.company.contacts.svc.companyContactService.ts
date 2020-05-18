namespace settings.company.contacts {
    (function () {
        angular.module("settings.company.contacts").service("settings.company.contacts.contactService", [
            "$q",
            "settings.company.contacts.companyContactGatewaySvc",
            ($q, companyContactGatewaySvc) => new CompanyContactService($q, companyContactGatewaySvc)]);

        class CompanyContactService implements ICompanyContactService {
            constructor(
                private $q: ng.IQService,
                private companyContactGatewaySvc: ICompanyContactGateway) { }

            public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<dtos.ICompanyContactDto> {
                return this.companyContactGatewaySvc.updateContact(contactDto)
                    .then(dto => dto.value);
            }

            public getContacts(pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: settings.company.dtos.ISort) {
                return this.companyContactGatewaySvc.getContacts(pageSize, pageNum, filters, sort);
            }

            public getJobTitles() {
                return this.companyContactGatewaySvc.getJobTitles();
            }

            public getDistributionGroups() {
                return this.companyContactGatewaySvc.getDistributionGroups();
            }

            public getEquityHolders(filter: string) {
                let displayNameFilter: settings.company.dtos.IEquityHolderFilter = {
                    displayName: [filter]
                };
                let eqHolderCodeFilter: settings.company.dtos.IEquityHolderFilter = {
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

                        let ret: settings.company.dtos.IEquityHolderDto[] = [];
                        Object.keys(map).forEach(k => {
                            ret.push(map[k]);
                        });
                        ret.forEach(eqh => eqh.displayNameAndEquityHolderCode = eqh.displayName + " (" + eqh.equityHolderCode + ")");
                        ret = ret.sort((e1, e2) => {
                            if (e1.displayNameAndEquityHolderCode < e2.displayNameAndEquityHolderCode) {
                                return -1;
                            }
                            if (e2.displayNameAndEquityHolderCode > e1.displayNameAndEquityHolderCode) {
                                return 1;
                            }

                            return 0;
                        });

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

            public createContact(contact: settings.company.dtos.ICompanyContactDto) {
                return this.companyContactGatewaySvc.createContact(contact)
                    .then(c => c.value);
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