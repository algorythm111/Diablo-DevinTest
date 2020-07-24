namespace admin.documentManagement.documentEnvelopes {
    (function () {
        angular.module("admin.documentManagement.documentEnvelopes")
            .service("admin.documentManagement.documentEnvelopes.documentEnvelopeGateway", [
                "gatewaySvc",
                (gatewaySvc) => new documentEnvelopeGateway(gatewaySvc)]);

        class documentEnvelopeGateway implements IDocumentEnvelopeGateway {
            constructor(private gatewaySvc: any) { }

            getEnvelopeDetails(packageId: number, entityId: number, linkType: number): angular.IHttpPromise<IEnvelopeDetailDto> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/envelopes/:entityId/:linkType/details", {
                        packageId: packageId,
                        entityId: entityId,
                        linkType: linkType,
                    })
                    .query()
                    .$promise;
            }

            getEnvelopeDocuments(packageId: number, entityId: number, linkType: number): angular.IHttpPromise<IEnvelopeDocumentDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/envelopes/:entityId/:linkType/documents", {
                        packageId: packageId,
                        entityId: entityId,
                        linkType: linkType,
                    })
                    .query()
                    .$promise;
            }

            getEnvelopeRecipients(packageId: number, entityId: number, linkType: number): angular.IHttpPromise<IEnvelopeRecipientDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/envelopes/:entityId/:linkType/recipients", {
                        packageId: packageId,
                        entityId: entityId,
                        linkType: linkType,
                    })
                    .query()
                    .$promise;
            }

            getEnvelopeEvents(packageId: number, entityId: number, linkType: number): angular.IHttpPromise<IEnvelopeEventDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:packageId/envelopes/:entityId/:linkType/events", {
                        packageId: packageId,
                        entityId: entityId,
                        linkType: linkType,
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
        }
    })();
}
