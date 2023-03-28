namespace admin.documentManagement.documentEnvelopes {
    export class DocumentEnvelopeGateway {

        static readonly $inject = ["gatewaySvc"];

        constructor(private gatewaySvc: GatewayService) { }

        getEnvelopeDetails(envelopeId: number): angular.IHttpPromise<IEnvelopeDetailDto> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/envelopes/:envelopeId/details", {
                    envelopeId: envelopeId,
                })
                .query()
                .$promise;
        }

        getEnvelopeDocuments(envelopeId: number): angular.IHttpPromise<IEnvelopeDocumentDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/envelopes/:envelopeId/documents", {
                    envelopeId: envelopeId,
                })
                .query()
                .$promise;
        }

        getEnvelopeRecipients(envelopeId: number): angular.IHttpPromise<IEnvelopeRecipientDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/envelopes/:envelopeId/recipients", {
                    envelopeId: envelopeId,
                })
                .query()
                .$promise;
        }

        getEnvelopeEvents(envelopeId: number): angular.IHttpPromise<IEnvelopeEventDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/envelopes/:envelopeId/events", {
                    envelopeId: envelopeId,
                })
                .query()
                .$promise;
        }

        getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedPlans", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedAwards", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedGrantPackageCodes", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedEquityHolders", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getLinkedDistributionGroupSummaries(id: number, pageSize: number, page: number, filter: ILinkedDistributionGroupSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedDistributionGroupSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedDistributionGroups", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getLinkedTransactionSummaries(id: number, pageSize: number, page: number, filter: ILinkedTransactionSummaryFilterDto, sort: uic.types.ISort): angular.IHttpPromise<ILinkedTransactionSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedTransactions", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getSeedCapitalAcceptanceLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryFilterDto, sort: uic.types.ISort): angular.IHttpPromise<ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedSeedCapitalAcceptanceGrantPackageCode", {
                    id: id,
                    pageSize: pageSize,
                    page: page,
                    filters: filter,
                    sort: sort
                })
                .query()
                .$promise;
        }

        getLinkedNoneSummaries(packageId: number): angular.IHttpPromise<ILinkedRecipientSummaryDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedNone", {
                    packageId: packageId
                })
                .query()
                .$promise;
        }

        releaseEquityHolderEnvelopes(packageId: number, equityHolders: ILinkedEquityHolderSummaryDto[]): angular.IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseequityholders")
                .set(equityHolders)
                .$promise;
        }

        releaseGrantEnvelopes(packageId: number, linkedAwards: ILinkedGrantSummaryDto[]): angular.IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releasegrants")
                .set(linkedAwards)
                .$promise;
        }

        releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): angular.IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseplans")
                .set(grants)
                .$promise;
        }

        releaseGrantPackageCodeEnvelopes(packageId: number, linkedAwards: ILinkedGrantPackageCodeSummaryDto[]): angular.IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releasegrantPackageCodes")
                .set(linkedAwards)
                .$promise;
        }

        releaseDistributionGroupEnvelopes(packageId: number, linkedDistributionGroupSummaries: ILinkedDistributionGroupSummaryDto[]): angular.IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseDistributionGroups")
                .set(linkedDistributionGroupSummaries)
                .$promise;
        }

        releaseTransactionEnvelopes(packageId: number, transactions: ILinkedTransactionSummaryDto[]): IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseTransactions")
                .set(transactions)
                .$promise;
        }

        releaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(packageId: number, linkedEnvelopes: ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto[]): IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseSeedCapitalAcceptanceGrantPackageCode")
                .set(linkedEnvelopes)
                .$promise;
        }

        releaseLinkedNoneEnvelopes(packageId: number): ng.IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseLinkedNone")
                .set()
                .$promise;
        }

        getLinkedEquityHolderEnvelopeValidations(packageId: number, equityHolderId: number): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedEquityHolders/:equityHolderId/validation", {
                    packageId: packageId,
                    equityHolderId: equityHolderId
                })
                .query()
                .$promise;
        }

        getLinkedGrantEnvelopeValidations(packageId: number, grantId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedAwards/:grantId/validation", {
                    packageId: packageId,
                    grantId: grantId,
                    linkType: linkType
                })
                .query()
                .$promise;
        }

        getLinkedPlanEnvelopeValidations(packageId: number, grantId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedPlans/:grantId/validation", {
                    packageId: packageId,
                    grantId: grantId,
                    linkType: linkType
                })
                .query()
                .$promise;
        }

        getLinkedGrantPackageCodeEnvelopeValidations(packageId: number, grantId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedGrantPackageCodes/:grantId/validation", {
                    packageId: packageId,
                    grantId: grantId,
                    linkType: linkType
                })
                .query()
                .$promise;
        }

        getLinkedDistributionGroupEnvelopeValidations(packageId: number, companyContactId: number): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedDistributionGroups/:companyContactId/validation", {
                    packageId: packageId,
                    companyContactId: companyContactId
                })
                .query()
                .$promise;
        }

        getLinkedTransactionEnvelopeValidations(packageId: number, transactionId: number, linkType: recipients.RecipientLinkType): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedTransactions/:transactionId/validation", {
                    packageId: packageId,
                    transactionId: transactionId,
                    linkType: linkType
                })
                .query()
                .$promise;
        }

        getLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(packageId: number, securityIssuanceId: number): angular.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedSeedCapitalAcceptanceGrantPackageCode/:securityIssuanceId/validation", {
                    packageId: packageId,
                    securityIssuanceId: securityIssuanceId,
                })
                .query()
                .$promise;
        }

        getLinkedNoneEnvelopeValidations(packageId: number): ng.IHttpPromise<IEnvelopeValidationDto[]> {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/linkedNone/validation", {
                    packageId: packageId,
                })
                .query()
                .$promise;
        }

        getDocumentsContent(documentIds: number[]): angular.IHttpPromise<string> {
            var contentPromise = this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/documents/file", {}, false, false, true)
                .set(documentIds);
            return contentPromise.$promise;
        }

        releaseEnvelopes(packageId: number, recipientDynamicType: recipients.RecipientDynamicType, entities: ILinkedRecipientSummaryDto[]): IPromise<ISaveResult> {
            const url = "/em/api/documentmanagement/package/" + packageId + "/release";
            const p = entities.map(x => ({ linkType: x.linkType, entityId: x.entityId }));
            return this.gatewaySvc.createResourceWithParams(url, { recipientDynamicType: recipientDynamicType }).set(p).$promise;
        }

        voidEnvelopes(packageId: number, userMessage: string, envelopeIds: number[]): angular.IHttpPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/:packageId/envelopes/void", { packageId: packageId })
                .set({ envelopeIds: envelopeIds, userMessage: userMessage })
                .$promise;
        }

        resendNotifications(packageId: number, envelopeIds: number[]): angular.IHttpPromise<ISaveResult> {
            const url = "/em/api/documentmanagement/packages/:packageId/envelopes/resendNotifications";
            const resource = this.gatewaySvc.createResourceWithParams(url, { packageId: packageId });
            return resource.set({ envelopeIds: envelopeIds }).$promise;
        }
    }
    (function () {
        angular.module("admin.documentManagement.documentEnvelopes")
            .service("admin.documentManagement.documentEnvelopes.documentEnvelopeGateway", DocumentEnvelopeGateway);
    })();
}
