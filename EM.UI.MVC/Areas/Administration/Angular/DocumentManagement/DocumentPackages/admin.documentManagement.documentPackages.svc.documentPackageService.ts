namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageService", [
                "admin.documentManagement.documentPackages.documentPackageGateway",
                "admin.documentmanagement.documentPackages.enumDetailLookup",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                "$q",
                "admin.part.services.enumProvider",
                "admin.documentManagement.documentEnvelopes.enumProvider",
                (gateway, enumDetailLookup, recepientEnumDetailLookup, $q, equityHolderEnumProvider, documentEnvelopeEnumProvider) =>
                    new documentPackageService(gateway, enumDetailLookup, recepientEnumDetailLookup, $q, equityHolderEnumProvider, documentEnvelopeEnumProvider)]);

        class documentPackageService implements IDocumentPackageService {
            constructor(private gateway: IDocumentPackageGateway,
                private enumDetailLookup: IEnumDetailsProvider,
                private recipientEnumDetailLookup: recipients.IEnumDetailsProvider,
                private $q: ng.IQService,
                private equityHolderEnumProvider: admin.part.services.IEnumProvider,
                private documentEnvelopeEnumProvider: documentEnvelopes.IEnumProvider) { }

            getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]> {
                let promise = this.gateway.getLinkedPlanSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                }));
                return promise;
            }

            releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releasePlanEnvelopes(packageId, grants);
            }

            getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]> {
                let promise = this.gateway.getLinkedGrantSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                }));
                return promise;
            }

            getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]> {
                let promise = this.gateway.getLinkedGrantPackageCodeSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                }));
                return promise;
            }

            getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]> {
                let promise = this.gateway.getLinkedEquityHolderSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.equityHolderStatusEnumDetail = this.equityHolderEnumProvider.equityHolderStatus[d.equityHolderStatus];
                    d.relationshipToCompanyEnumDetail = this.equityHolderEnumProvider.equityHolderRelationship[d.relationshipToCompany];
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                }));
                return promise;
            }

            getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto> {
                let defer = this.$q.defer<ng.IHttpResponse<IPackageDto>>();
                let promise = this.gateway.getPackageSummary(packageId);
                promise.then(response => {
                    this.setAdditionalFields(response.data);
                    defer.resolve(response);
                })
                return defer.promise;
            }

            deletePackage(id: number): angular.IPromise<util.interfaces.ISaveResult> {
                return this.gateway.deletePackage(id);
            }

            getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): angular.IHttpPromise<IPackageDto[]> {
                let defer = this.$q.defer<ng.IHttpResponse<IPackageDto[]>>();
                let promise = this.gateway.getPackages(pageSize, page, filter, sort);
                promise.then(r => {
                    r.data.forEach(d => this.setAdditionalFields(d));
                    defer.resolve(r);
                }).catch(e => defer.reject(e));
                return defer.promise;
            }

            releaseEquityHolderEnvelopes(packageId: number, equityHolders: ILinkedEquityHolderSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releaseEquityHolderEnvelopes(packageId, equityHolders);
            }

            releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releaseGrantEnvelopes(packageId, grants);
            }

            releaseGrantPackageCodeEnvelopes(packageId: number, grants: ILinkedGrantPackageCodeSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releaseGrantPackageCodeEnvelopes(packageId, grants);
            }

            private setAdditionalFields(packageDto: IPackageDto) {
                packageDto.lastModDateTime = new Date(packageDto.lastModDateTime);
                packageDto.linkedTypeDetails = packageDto.linkedType == null ? null : this.recipientEnumDetailLookup.RecepientDynamicTypeLookup[packageDto.linkedType];
                packageDto.packageTypeDetails = packageDto.packageType == null ? null : this.enumDetailLookup.PackageTypeLookup[packageDto.packageType];
                packageDto.statusDetails = packageDto.status == null ? null : this.enumDetailLookup.PackageStatusLookup[packageDto.status];
            }
        }
    })();
}
