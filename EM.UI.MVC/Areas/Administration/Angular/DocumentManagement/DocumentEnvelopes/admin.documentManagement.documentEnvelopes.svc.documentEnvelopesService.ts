namespace admin.documentManagement.documentEnvelopes {
    (function () {
        angular.module("admin.documentManagement.documentEnvelopes")
            .service("admin.documentManagement.documentEnvelopes.documentEnvelopeService", [
                "admin.documentManagement.documentEnvelopes.documentEnvelopeGateway",
                "admin.part.services.enumProvider",
                "admin.documentManagement.documentEnvelopes.enumProvider",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                (gateway, equityHolderEnumProvider, documentEnvelopeEnumProvider, recipientEnumDetailLookup) =>
                    new documentEnvelopeService(gateway, equityHolderEnumProvider, documentEnvelopeEnumProvider, recipientEnumDetailLookup)]);

        class documentEnvelopeService implements IDocumentEnvelopeService {
            constructor(private gateway: IDocumentEnvelopeGateway,
                private equityHolderEnumProvider: admin.part.services.IEnumProvider,
                private documentEnvelopeEnumProvider: documentEnvelopes.IEnumProvider,
                private recipientEnumDetailLookup: recipients.IEnumDetailsProvider) { }

            getEnvelopeDetails(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeDetailDto> {
                return this.gateway.getEnvelopeDetails(packageId, entityId, this.recipientEnumDetailLookup.RecipientLinkTypeNumericValue[linkType]);
            }

            getEnvelopeDocuments(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeDocumentDto[]> {
                return this.gateway.getEnvelopeDocuments(packageId, entityId, this.recipientEnumDetailLookup.RecipientLinkTypeNumericValue[linkType]);
            }

            getEnvelopeRecipients(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeRecipientDto[]> {
                return this.gateway.getEnvelopeRecipients(packageId, entityId, this.recipientEnumDetailLookup.RecipientLinkTypeNumericValue[linkType]);
            }

            getEnvelopeEvents(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeEventDto[]> {
                return this.gateway.getEnvelopeEvents(packageId, entityId, this.recipientEnumDetailLookup.RecipientLinkTypeNumericValue[linkType]);
            }


            getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]> {
                let promise = this.gateway.getLinkedEquityHolderSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.equityHolderStatusEnumDetail = this.equityHolderEnumProvider.equityHolderStatus[d.equityHolderStatus];
                    d.relationshipToCompanyEnumDetail = this.equityHolderEnumProvider.equityHolderRelationship[d.relationshipToCompany];
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                }));
                return promise;
            }

            getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]> {
                let promise = this.gateway.getLinkedGrantSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                }));
                return promise;
            }

            getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]> {
                let promise = this.gateway.getLinkedPlanSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                }));
                return promise;
            }

            getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]> {
                let promise = this.gateway.getLinkedGrantPackageCodeSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                }));
                return promise;
            }

            releaseEquityHolderEnvelopes(packageId: number, equityHolders: ILinkedEquityHolderSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releaseEquityHolderEnvelopes(packageId, equityHolders);
            }

            releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releaseGrantEnvelopes(packageId, grants);
            }

            releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releasePlanEnvelopes(packageId, grants);
            }

            releaseGrantPackageCodeEnvelopes(packageId: number, grants: ILinkedGrantPackageCodeSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gateway.releaseGrantPackageCodeEnvelopes(packageId, grants);
            }
        }
    })();
}
