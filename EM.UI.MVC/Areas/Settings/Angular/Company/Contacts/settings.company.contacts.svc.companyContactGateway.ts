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

        public getCompanyContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
            const url = "/em/api/companycontacts";
            const params = {
                pageSize: pageSize,
                page: pageNum,
                filters: filters,
                sort: sort
            };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            return resource.query().$promise;
        }

        public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<ISaveResultOfT<dtos.ICompanyContactDto>> {
            return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                .update(contactDto)
                .$promise;
        }

        /**
         * @deprecated Use CompanyContactGateway.getCompanyContacts
         * @param pageSize
         * @param pageNum
         * @param filters
         * @param sort
         */
        public getContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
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

        public getEquityHolders() {
            const url = '/em/api/companycontacts/participants';
            var action = this.gatewaySvc.defaultAction();
            action.cancellable = true;
            action.isArray = true;
            return this.$resource(url, {}, { query: action });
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

        public deleteContact(id: number): ng.IPromise<ISaveResult> {
            const url = "/em/api/companycontacts/:id";
            const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resource.delete().$promise;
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