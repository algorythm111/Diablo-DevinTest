namespace admin.documentManagement.documentEnvelopes {
    (function () {
        angular.module("admin.documentManagement.documentEnvelopes")
            .service("admin.documentManagement.documentEnvelopes.documentEnvelopeService", [
                "admin.documentManagement.documentEnvelopes.documentEnvelopeGateway",
                "admin.part.services.enumProvider",
                "admin.documentManagement.documentEnvelopes.enumProvider",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                "admin.transactions.services.enumProvider",
                "admin.grants.services.enumDetailLookup",
                (gateway, equityHolderEnumProvider, documentEnvelopeEnumProvider, recipientEnumDetailLookup, transactionEnumDetailLookup, grantEnumDetailLookup) =>
                    new documentEnvelopeService(gateway, equityHolderEnumProvider, documentEnvelopeEnumProvider, recipientEnumDetailLookup, transactionEnumDetailLookup, grantEnumDetailLookup)]);

        class documentEnvelopeService implements IDocumentEnvelopeService {
            constructor(private gateway: IDocumentEnvelopeGateway,
                private equityHolderEnumProvider: admin.part.services.IEnumProvider,
                private documentEnvelopeEnumProvider: documentEnvelopes.IEnumProvider,
                private recipientEnumDetailLookup: recipients.IEnumDetailsProvider,
                private transactionEnumDetailLookup: admin.transactions.services.IEnumProvider,
                private grantEnumDetailLookup: admin.grants.services.IEnumDetailProvider) { }

            getEnvelopeDetails(envelopeId: number): angular.IHttpPromise<IEnvelopeDetailDto> {
                let p = this.gateway.getEnvelopeDetails(envelopeId);
                p.then(r => {
                    r.data.envelopeStatusDetail = this.documentEnvelopeEnumProvider.envelopeStatus[r.data.envelopeStatus];
                    r.data.linkTypeDetail = this.recipientEnumDetailLookup.RecipientLinkType[r.data.linkType];
                });
                return p;
            }

            getEnvelopeDocuments(envelopeId: number): angular.IHttpPromise<IEnvelopeDocumentDto[]> {
                let p = this.gateway.getEnvelopeDocuments(envelopeId);

                return p;
            }

            getEnvelopeRecipients(envelopeId: number): angular.IHttpPromise<IEnvelopeRecipientDto[]> {
                let p = this.gateway.getEnvelopeRecipients(envelopeId);
                p.then(r => {
                    r.data.forEach(d => {
                        d.signerRoleDetail = this.recipientEnumDetailLookup.SignerRoleLookup[d.signerRole];
                        d.statusDetail = this.documentEnvelopeEnumProvider.envelopeRecipientStatus[d.status];
                    });
                });
                return p;
            }

            getEnvelopeEvents(envelopeId: number): angular.IHttpPromise<IEnvelopeEventDto[]> {
                let p = this.gateway.getEnvelopeEvents(envelopeId);
                p.then(r => {
                    r.data.forEach(d => {
                        d.eventTypeDetail = this.documentEnvelopeEnumProvider.eventType[d.eventType];
                    });
                })
                return p;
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

            getLinkedDistributionGroupSummaries(id: number, pageSize: number, page: number, filter: ILinkedDistributionGroupSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedDistributionGroupSummaryDto[]> {
                let p = this.gateway.getLinkedDistributionGroupSummaries(id, pageSize, page, filter, sort);
                p.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                }));
                return p;
            }

            getLinkedTransactionSummaries(id: number, pageSize: number, page: number, filter: ILinkedTransactionSummaryFilterDto, sort: uic.types.ISort): angular.IHttpPromise<ILinkedTransactionSummaryDto[]> {
                let p = this.gateway.getLinkedTransactionSummaries(id, pageSize, page, filter, sort);
                p.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                    d.transactionStatusDetail = this.transactionEnumDetailLookup.transactionStatuses[d.transactionStatus];
                    d.transactionTypeDetail = this.transactionEnumDetailLookup.transactionTypes[d.transactionType];
                }));
                return p;
            }

            getLinkedSeedCapitalAcceptanceGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryFilterDto, sort: uic.types.ISort): angular.IHttpPromise<ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto[]> {
                let promise = this.gateway.getSeedCapitalAcceptanceLinkedGrantPackageCodeSummaries(id, pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
                    d.linkTypeEnumDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.linkType];
                    d.grantActionSetupDetail = this.grantEnumDetailLookup.grantActionSetup[d.grantActionSetup];
                }));
                return promise;
            }

            getLinkedNoneSummaries(packageId: number): angular.IHttpPromise<ILinkedRecipientSummaryDto[]> {
                let promise = this.gateway.getLinkedNoneSummaries(packageId); promise.then(r => r.data.forEach(d => {
                    d.statusEnumDetail = this.documentEnvelopeEnumProvider.envelopeStatus[d.status];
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

            releaseDistributionGroupEnvelopes(packageId: number, grants: ILinkedDistributionGroupSummaryDto[]): IPromise<ISaveResult> {
                return this.gateway.releaseDistributionGroupEnvelopes(packageId, grants);
            }

            releaseTransactionEnvelopes(packageId: number, transactions: ILinkedTransactionSummaryDto[]): IPromise<ISaveResult> {
                return this.gateway.releaseTransactionEnvelopes(packageId, transactions);
            }

            releaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(packageId: number, seedCapitalIssuance: ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto[]): IPromise<ISaveResult> {
                let promise = this.gateway.releaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(packageId, seedCapitalIssuance);
                return promise;
            }

            releaseLinkedNoneEnvelopes(packageId: number): ng.IPromise<ISaveResult> {
                return this.gateway.releaseLinkedNoneEnvelopes(packageId);
            }

            getLinkedEquityHolderEnvelopeValidations(packageId: number, equityHolderId: number): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedEquityHolderEnvelopeValidations(packageId, equityHolderId);
            }

            getLinkedGrantEnvelopeValidations(packageId: number, grantId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedGrantEnvelopeValidations(packageId, grantId, linkType);
            }

            getLinkedPlanEnvelopeValidations(packageId: number, grantId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedPlanEnvelopeValidations(packageId, grantId, linkType);
            }

            getLinkedGrantPackageCodeEnvelopeValidations(packageId: number, grantId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedGrantPackageCodeEnvelopeValidations(packageId, grantId, linkType);
            }

            getLinkedDistributionGroupEnvelopeValidations(packageId: number, companyContactId: number): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedDistributionGroupEnvelopeValidations(packageId, companyContactId);
            }

            getLinkedTransactionEnvelopeValidations(packageId: number, transactionId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedTransactionEnvelopeValidations(packageId, transactionId, linkType);
            }

            getLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(packageId: number, seedCapitalIssuanceId: number): angular.IHttpPromise<IEnvelopeValidationDto[]> {
                let promise = this.gateway.getLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(packageId, seedCapitalIssuanceId);
                return promise;
            }

            getLinkedNoneEnvelopeValidations(packageId: number): ng.IHttpPromise<IEnvelopeValidationDto[]> {
                return this.gateway.getLinkedNoneEnvelopeValidations(packageId);
            }

            getDocumentsContent(documentIds: number[]): angular.IHttpPromise<string> {
                return this.gateway.getDocumentsContent(documentIds);
            }

            voidEnvelopes(packageId: number, userMessage: string, envelopeIds: number[]): angular.IHttpPromise<ISaveResult> {
                return this.gateway.voidEnvelopes(packageId, userMessage, envelopeIds);
            }
        }
    })();
}
