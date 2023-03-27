namespace settings.company.contacts {
    export class CompanyContactGateway {

        static readonly $inject = [
            "gatewaySvc",
            '$resource',
        ];

        constructor(
            private gatewaySvc: GatewayService,
            private $resource: ng.resource.IResourceService,
        ) { }

        public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<ISaveResultOfT<dtos.ICompanyContactDto>> {
            return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                .update(contactDto)
                .$promise;
        }

        public getContacts(pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: uic.types.ISort) {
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

        public getEquityHolders(term: string, pageSize: number) {
            var action = this.gatewaySvc.defaultAction();
            action.cancellable = true;
            action.isArray = true;
            return this.$resource('/em/api/companycontacts/participants', { term, pageSize }, { query: action });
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

    export class CompanyContactGateway {

        static readonly $inject = ["gatewaySvc"];

        constructor(private gatewaySvc: any) { }

        public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<ISaveResultOfT<dtos.ICompanyContactDto>> {
            return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                .update(contactDto)
                .$promise;
        }

        public getContacts(pageSize: number, pageNum: number, filters: settings.company.dtos.ICompanyContactFilter, sort: uic.types.ISort) {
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

    (function () {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.companyContactGatewaySvc", CompanyContactGateway);
    })();
}